using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

// One web request type for the whole game, standing in for both WWW and
// UnityWebRequest (same member names, so call sites barely change).
//
// PC/editor: runs a real UnityWebRequest, unchanged behaviour.
// PS Vita: Unity's native HTTP (sceHttp) fails on the console ("Unknown Error",
// real hardware 2026-12-08), so plain http:// requests go over a small HTTP/1.1
// client on System.Net.Sockets via VitaSockets (which handles the Vita Mono
// "non-blocking socket would block" behaviour). https:// still tries the native path.
public class WebReq : CustomYieldInstruction, IDisposable
{
	public class Download
	{
		public string text;

		public byte[] data;

		public static implicit operator Download(DownloadHandler d)
		{
			return new Download();
		}
	}

	public class Upload
	{
		public byte[] data;

		public static implicit operator Upload(UploadHandler u)
		{
			return new Upload { data = (u != null) ? u.data : null };
		}
	}

	// Editor tests only: use the Vita socket path on PC.
	public static bool ForceSocketPath;

	private readonly string method;

	private readonly Dictionary<string, string> headers = new Dictionary<string, string>();

	private readonly bool wwwStyle;

	private UnityWebRequest native;

	private volatile bool done;

	private bool started;

	private Download dl = new Download();

	public string url { get; private set; }

	public int timeout { get; set; }

	public Upload uploadHandler { get; set; }

	public Download downloadHandler
	{
		get { Poll(); return dl; }
		set { }
	}

	public long responseCode { get; private set; }

	private string err;

	public string error
	{
		get { Poll(); return err; }
	}

	public string text
	{
		get { Poll(); return dl.text ?? string.Empty; }
	}

	public byte[] bytes
	{
		get { Poll(); return dl.data ?? new byte[0]; }
	}

	public bool isDone
	{
		get { Poll(); return done; }
	}

	public override bool keepWaiting
	{
		get { return !isDone; }
	}

	public WebReq(string url, string method)
	{
		this.url = url;
		this.method = method;
	}

	private WebReq(string url, string method, bool wwwStyle) : this(url, method)
	{
		this.wwwStyle = wwwStyle;
	}

	// UnityWebRequest-style
	public static WebReq Get(string url)
	{
		return new WebReq(url, "GET");
	}

	public void SetRequestHeader(string name, string value)
	{
		headers[name] = value;
	}

	public WebReq SendWebRequest()
	{
		Start();
		return this;
	}

	// WWW-style: starts immediately; HTTP status >= 400 sets error, like WWW.
	public static WebReq WWW(string url)
	{
		WebReq r = new WebReq(url, "GET", true);
		r.Start();
		return r;
	}

	public static WebReq WWW(string url, byte[] postData, Dictionary<string, string> headers)
	{
		WebReq r = new WebReq(url, (postData != null) ? "POST" : "GET", true);
		r.uploadHandler = new Upload { data = postData };
		if (headers != null)
		{
			foreach (KeyValuePair<string, string> h in headers) r.headers[h.Key] = h.Value;
		}
		r.Start();
		return r;
	}

	public static WebReq WWW(string url, WWWForm form)
	{
		return WWW(url, form.data, form.headers);
	}

	public void Dispose()
	{
		if (native != null)
		{
			native.Dispose();
			native = null;
		}
	}

	private void Start()
	{
		if (started) return;
		started = true;
		byte[] body = (uploadHandler != null) ? uploadHandler.data : null;
		if ((VitaNet.Active || ForceSocketPath) && url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
		{
			Thread t = new Thread(() => RunSocket(body));
			t.IsBackground = true;
			t.Start();
			return;
		}
		native = new UnityWebRequest(url, method);
		native.downloadHandler = new DownloadHandlerBuffer();
		if (body != null)
		{
			native.uploadHandler = new UploadHandlerRaw(body);
		}
		foreach (KeyValuePair<string, string> h in headers)
		{
			native.SetRequestHeader(h.Key, h.Value);
		}
		if (timeout > 0) native.timeout = timeout;
		native.SendWebRequest();
	}

	private void Poll()
	{
		if (done || native == null || !native.isDone) return;
		responseCode = native.responseCode;
		dl.data = native.downloadHandler.data;
		dl.text = native.downloadHandler.text;
		err = native.error;
		if (string.IsNullOrEmpty(err) && wwwStyle && responseCode >= 400)
		{
			err = responseCode + " HTTP error";
		}
		done = true;
	}

	// ---- Vita: HTTP/1.1 over a plain socket ----

	private void RunSocket(byte[] body)
	{
		string target = url;
		try
		{
			for (int hop = 0; hop < 4; hop++)
			{
				string location;
				Fetch(target, body, out location);
				if (location == null) break;
				Uri next = new Uri(new Uri(target), location);
				if (next.Scheme != "http")
				{
					throw new Exception("redirect to " + next.Scheme + " not supported on Vita");
				}
				target = next.ToString();
			}
			if (wwwStyle && responseCode >= 400) err = responseCode + " HTTP error";
		}
		catch (Exception ex)
		{
			err = ex.GetType().Name + ": " + ex.Message;
			VitaNetLog.Write("http " + method + " " + url + " FAILED: " + err);
		}
		done = true;
	}

	private void Fetch(string target, byte[] body, out string location)
	{
		location = null;
		Uri uri = new Uri(target);
		IPAddress ip = Resolve(uri.Host);
		int ms = (timeout > 0) ? timeout * 1000 : 20000;
		long deadline = VitaSockets.NowMs + ms; // Stopwatch: DateTime does not advance on the Vita
		using (Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp))
		{
			VitaSockets.Connect(s, ip, uri.Port);
			StringBuilder sb = new StringBuilder();
			sb.Append(method).Append(' ').Append(uri.PathAndQuery).Append(" HTTP/1.1\r\n");
			sb.Append("Host: ").Append(uri.IsDefaultPort ? uri.Host : (uri.Host + ":" + uri.Port)).Append("\r\n");
			sb.Append("Connection: close\r\nAccept-Encoding: identity\r\nUser-Agent: TrackRacingVita/1.0\r\n");
			foreach (KeyValuePair<string, string> h in headers)
			{
				sb.Append(h.Key).Append(": ").Append(h.Value).Append("\r\n");
			}
			if (body != null || method == "POST")
			{
				sb.Append("Content-Length: ").Append((body != null) ? body.Length : 0).Append("\r\n");
			}
			sb.Append("\r\n");
			byte[] head = Encoding.ASCII.GetBytes(sb.ToString());
			VitaSockets.Send(s, head, 0, head.Length, SocketFlags.None);
			if (body != null && body.Length > 0)
			{
				VitaSockets.Send(s, body, 0, body.Length, SocketFlags.None);
			}
			byte[] raw = ReadAll(s, deadline);
			Parse(raw, out location);
		}
	}

	private static IPAddress Resolve(string host)
	{
		IPAddress ip;
		if (IPAddress.TryParse(host, out ip)) return ip;
		foreach (IPAddress a in Dns.GetHostAddresses(host))
		{
			if (a.AddressFamily == AddressFamily.InterNetwork) return a;
		}
		throw new Exception("no IPv4 address for " + host);
	}

	private static byte[] ReadAll(Socket s, long deadline)
	{
		MemoryStream ms = new MemoryStream();
		byte[] buf = new byte[16384];
		while (true)
		{
			if (VitaSockets.NowMs > deadline) throw new TimeoutException("HTTP response timed out");
			bool ready;
			try { ready = s.Poll(200000, SelectMode.SelectRead); }
			catch (SocketException) { ready = false; Thread.Sleep(10); }
			if (!ready) continue;
			int n;
			try
			{
				n = s.Receive(buf, 0, buf.Length, SocketFlags.None);
			}
			catch (SocketException e)
			{
				if (e.SocketErrorCode == SocketError.WouldBlock || e.ErrorCode == 10035 || e.Message.IndexOf("would block", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					Thread.Sleep(10);
					continue;
				}
				if (ms.Length > 0 && (e.SocketErrorCode == SocketError.ConnectionReset || e.SocketErrorCode == SocketError.ConnectionAborted)) break;
				throw;
			}
			if (n <= 0) break;
			ms.Write(buf, 0, n);
		}
		return ms.ToArray();
	}

	private void Parse(byte[] raw, out string location)
	{
		location = null;
		int split = -1;
		for (int i = 0; i + 3 < raw.Length; i++)
		{
			if (raw[i] == 13 && raw[i + 1] == 10 && raw[i + 2] == 13 && raw[i + 3] == 10) { split = i; break; }
		}
		if (split < 0) throw new Exception("bad HTTP response (" + raw.Length + " bytes)");
		string[] lines = Encoding.ASCII.GetString(raw, 0, split).Split(new[] { "\r\n" }, StringSplitOptions.None);
		string[] status = lines[0].Split(' ');
		responseCode = (status.Length > 1) ? long.Parse(status[1]) : 0;
		bool chunked = false;
		int contentLength = -1;
		for (int i = 1; i < lines.Length; i++)
		{
			int c = lines[i].IndexOf(':');
			if (c <= 0) continue;
			string k = lines[i].Substring(0, c).Trim().ToLowerInvariant();
			string v = lines[i].Substring(c + 1).Trim();
			if (k == "transfer-encoding" && v.ToLowerInvariant().Contains("chunked")) chunked = true;
			else if (k == "content-length") int.TryParse(v, out contentLength);
			else if (k == "location") location = v;
		}
		if (responseCode < 300 || responseCode >= 400 || responseCode == 304) location = null;
		int start = split + 4;
		byte[] data;
		if (chunked)
		{
			data = Dechunk(raw, start);
		}
		else
		{
			int len = raw.Length - start;
			if (contentLength >= 0 && contentLength < len) len = contentLength;
			data = new byte[len];
			Buffer.BlockCopy(raw, start, data, 0, len);
		}
		dl.data = data;
		string t = Encoding.UTF8.GetString(data);
		if (t.Length > 0 && t[0] == '﻿') t = t.Substring(1);
		dl.text = t;
	}

	private static byte[] Dechunk(byte[] raw, int pos)
	{
		MemoryStream ms = new MemoryStream();
		while (pos < raw.Length)
		{
			int eol = pos;
			while (eol + 1 < raw.Length && !(raw[eol] == 13 && raw[eol + 1] == 10)) eol++;
			string sizeLine = Encoding.ASCII.GetString(raw, pos, eol - pos);
			int semi = sizeLine.IndexOf(';');
			if (semi >= 0) sizeLine = sizeLine.Substring(0, semi);
			int size = Convert.ToInt32(sizeLine.Trim(), 16);
			pos = eol + 2;
			if (size == 0) break;
			int n = Math.Min(size, raw.Length - pos);
			ms.Write(raw, pos, n);
			pos += size + 2;
		}
		return ms.ToArray();
	}
}
