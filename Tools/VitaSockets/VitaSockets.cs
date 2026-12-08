// Socket calls that survive the PS Vita's Mono port.
//
// On the Vita, Mono emulates blocking sockets on top of non-blocking sceNet
// sockets, but Connect() hands the "in progress" result back as
// SocketException "Operation on non-blocking socket would block", and
// Send/Receive can do the same. Real hardware log (2026-12-08):
//   Photon port: FAIL at Connect: SocketException: Operation on non-blocking socket would block
//
// Photon3Unity3D.dll's internal SocketTcp/SocketUdp are patched (Tools/VitaSockets/PatchPhoton)
// to call these instead of the Socket methods; the game's own code uses them too.
// When Enabled is false (PC/editor) every method is a plain pass-through.
using System;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Threading;

public static class VitaSockets
{
	public static volatile bool Enabled;

	public static int ConnectTimeoutMs = 12000;

	public static Action<string> Log;

	// Monotonic milliseconds. DateTime.Now/UtcNow do not advance on the Vita (2026-12-08 log:
	// every line stamped 00:00:00), so all deadlines use this instead.
	private static readonly System.Diagnostics.Stopwatch clock = System.Diagnostics.Stopwatch.StartNew();

	public static long NowMs { get { return clock.ElapsedMilliseconds; } }

	private static bool IsWouldBlock(SocketException e)
	{
		SocketError c = e.SocketErrorCode;
		return c == SocketError.WouldBlock || c == SocketError.InProgress || c == SocketError.AlreadyInProgress || c == SocketError.IOPending
			|| e.ErrorCode == 10035 || e.ErrorCode == 10036 || e.ErrorCode == 10037
			|| (e.Message != null && e.Message.IndexOf("would block", StringComparison.OrdinalIgnoreCase) >= 0);
	}

	// Soft errors while a blocking call waits: no data yet, not a broken connection.
	// Photon sets ReceiveTimeout = DisconnectTimeout (10000); the Vita appears to time
	// out far sooner (real log 2026-12-08: ExceptionOnReceive right after the first
	// replies), so on the Vita timeouts are not set and these are retried. Photon's
	// own DisconnectTimeout still catches a dead server.
	private static bool IsSoft(SocketException e)
	{
		if (IsWouldBlock(e)) return true;
		SocketError c = e.SocketErrorCode;
		return c == SocketError.TimedOut || c == SocketError.Interrupted || c == SocketError.TryAgain || c == SocketError.NoBufferSpaceAvailable
			|| e.ErrorCode == 10060 || e.ErrorCode == 10004;
	}

	private static int softLogged;

	private static void SoftNote(string op, SocketException e)
	{
		if (softLogged < 5)
		{
			softLogged++;
			Say(op + " soft error retried: " + e.SocketErrorCode + " (" + e.ErrorCode + ") " + e.Message);
		}
	}

	private static void Say(string s)
	{
		Action<string> l = Log;
		if (l != null)
		{
			try { l(s); } catch { }
		}
	}

	// Waits for the socket; if Poll itself is unsupported, just sleeps a little.
	private static bool Wait(Socket s, SelectMode mode, int ms)
	{
		try
		{
			return s.Poll(ms * 1000, mode);
		}
		catch (ObjectDisposedException)
		{
			throw;
		}
		catch (SocketException e)
		{
			if (IsWouldBlock(e)) { Thread.Sleep(Math.Min(ms, 10)); return false; }
			throw;
		}
		catch (NotSupportedException)
		{
			Thread.Sleep(Math.Min(ms, 10));
			return false;
		}
	}

	private static void MarkConnected(Socket s, EndPoint ep)
	{
		if (s.Connected) return;
		// Mono only sets its connected flag when Connect() returns normally.
		foreach (string name in new[] { "is_connected", "connected", "isConnected", "m_IsConnected" })
		{
			FieldInfo f = typeof(Socket).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			if (f != null && f.FieldType == typeof(bool))
			{
				f.SetValue(s, true);
				break;
			}
		}
		foreach (string name in new[] { "seed_endpoint", "remote_end", "m_RemoteEndPoint" })
		{
			FieldInfo f = typeof(Socket).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
			if (f != null && typeof(EndPoint).IsAssignableFrom(f.FieldType) && f.GetValue(s) == null)
			{
				f.SetValue(s, ep);
			}
		}
	}

	public static void Connect(Socket s, IPAddress address, int port)
	{
		Connect(s, new IPEndPoint(address, port));
	}

	public static void Connect(Socket s, EndPoint ep)
	{
		if (!Enabled)
		{
			s.Connect(ep);
			return;
		}
		if (s.SocketType == SocketType.Dgram)
		{
			// UDP connect only sets the default peer; still guard against the same error.
			try { s.Connect(ep); } catch (SocketException e) { if (!IsWouldBlock(e)) throw; MarkConnected(s, ep); }
			return;
		}
		try
		{
			s.Connect(ep);
			Say("connect " + ep + ": OK (blocking)");
			return;
		}
		catch (SocketException e)
		{
			if (!IsWouldBlock(e)) throw;
		}
		// Connection is in progress on a non-blocking socket: wait until writable.
		long deadline = NowMs + ConnectTimeoutMs;
		while (true)
		{
			bool writable = Wait(s, SelectMode.SelectWrite, 200);
			int err = 0;
			try { err = (int)s.GetSocketOption(SocketOptionLevel.Socket, SocketOptionName.Error); } catch { }
			if (err != 0)
			{
				throw new SocketException(err);
			}
			if (writable)
			{
				break;
			}
			if (NowMs > deadline)
			{
				throw new SocketException((int)SocketError.TimedOut);
			}
		}
		MarkConnected(s, ep);
		Say("connect " + ep + ": OK after wait, Connected=" + s.Connected);
	}

	public static int Receive(Socket s, byte[] buffer, int offset, int size, SocketFlags flags)
	{
		if (!Enabled) return s.Receive(buffer, offset, size, flags);
		// A blocking receive on the Vita stalls sends on the same socket until data
		// arrives (real log 2026-12-08: ~1 s per request, and alone in a room the
		// keep-alive pings never left, so the server dropped the client after ~20 s).
		// So the reading socket is made non-blocking and this loop sleeps briefly
		// instead of blocking; Send() handles would-block the same way.
		if (s.SocketType == SocketType.Stream && s.Blocking)
		{
			try
			{
				s.Blocking = false;
				Say("socket " + SafeRemote(s) + " switched to non-blocking for receive");
			}
			catch (Exception e)
			{
				Say("could not make socket non-blocking: " + e.GetType().Name + ": " + e.Message);
			}
		}
		while (true)
		{
			try
			{
				int n = s.Receive(buffer, offset, size, flags);
				if (n > 0 || size == 0 || s.Blocking)
				{
					return n;
				}
				// 0 bytes on a non-blocking socket: a real close shows as readable with
				// nothing available; otherwise it is just "no data yet".
				bool readable;
				try { readable = s.Poll(0, SelectMode.SelectRead); } catch { readable = true; }
				int avail = 0;
				try { avail = s.Available; } catch { }
				if (readable && avail == 0)
				{
					Say("receive: connection closed by " + SafeRemote(s));
					return 0;
				}
			}
			catch (SocketException e)
			{
				if (!IsSoft(e))
				{
					Say("receive failed: " + e.SocketErrorCode + " (" + e.ErrorCode + ") " + e.Message);
					throw;
				}
				if (!IsWouldBlock(e)) SoftNote("receive", e);
			}
			catch (ObjectDisposedException)
			{
				throw;
			}
			catch (Exception e)
			{
				Say("receive failed: " + e.GetType().Name + ": " + e.Message);
				throw;
			}
			if (s.Blocking)
			{
				try { Wait(s, SelectMode.SelectRead, 250); } catch (SocketException e) { if (!IsSoft(e)) throw; Thread.Sleep(10); }
			}
			else
			{
				Thread.Sleep(4);
			}
		}
	}

	private static string SafeRemote(Socket s)
	{
		try { return s.RemoteEndPoint != null ? s.RemoteEndPoint.ToString() : "?"; } catch { return "?"; }
	}

	public static int Receive(Socket s, byte[] buffer)
	{
		return Receive(s, buffer, 0, buffer.Length, SocketFlags.None);
	}

	public static int Send(Socket s, byte[] buffer, int offset, int size, SocketFlags flags)
	{
		if (!Enabled) return s.Send(buffer, offset, size, flags);
		int sent = 0;
		long deadline = NowMs + 10000;
		while (sent < size)
		{
			try
			{
				int k = s.Send(buffer, offset + sent, size - sent, flags);
				sent += k;
				if (k > 0) continue;
			}
			catch (SocketException e)
			{
				if (!IsSoft(e))
				{
					Say("send failed: " + e.SocketErrorCode + " (" + e.ErrorCode + ") " + e.Message);
					throw;
				}
				if (!IsWouldBlock(e)) SoftNote("send", e);
			}
			if (NowMs > deadline)
			{
				Say("send timed out after 10 s, " + sent + "/" + size + " bytes");
				throw new SocketException((int)SocketError.TimedOut);
			}
			if (s.Blocking) Wait(s, SelectMode.SelectWrite, 100); else Thread.Sleep(2);
		}
		return sent;
	}

	public static int Send(Socket s, byte[] buffer)
	{
		return Send(s, buffer, 0, buffer.Length, SocketFlags.None);
	}

	// Option setters: ignore what the console does not support.
	public static void SetNoDelay(Socket s, bool v)
	{
		if (!Enabled) { s.NoDelay = v; return; }
		try { s.NoDelay = v; } catch (Exception e) { Say("NoDelay ignored: " + e.Message); }
	}

	public static void SetReceiveTimeout(Socket s, int v)
	{
		if (!Enabled) { s.ReceiveTimeout = v; return; }
		// Not set on the Vita (see IsSoft); blocking calls wait, Photon times out itself.
	}

	public static void SetSendTimeout(Socket s, int v)
	{
		if (!Enabled) { s.SendTimeout = v; return; }
		// Not set on the Vita (see IsSoft); Send() has its own 10 s deadline.
	}
}
