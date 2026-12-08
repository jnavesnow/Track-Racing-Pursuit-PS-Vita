// Retargets the socket calls inside Photon3Unity3D.dll (SocketTcp / SocketUdp)
// to VitaSockets.dll, so Photon can connect on the PS Vita.
// usage: mono PatchPhoton.exe <Photon3Unity3D.original.dll> <VitaSockets.dll> <out Photon3Unity3D.dll>
//        mono PatchPhoton.exe --inspect <System.dll>   (prints Socket fields + what Poll touches)
using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;

static class PatchPhoton
{
	static int Main(string[] args)
	{
		if (args[0] == "--inspect")
		{
			var sys = AssemblyDefinition.ReadAssembly(args[1]);
			var sock = sys.MainModule.GetType("System.Net.Sockets.Socket");
			Console.WriteLine("fields: " + string.Join(", ", sock.Fields.Select(f => f.FieldType.Name + " " + f.Name)));
			foreach (var m in sock.Methods.Where(m => m.Name == "Poll" || m.Name == "Connect" || m.Name == "Connect_internal" || m.Name == "set_Blocking"))
			{
				if (!m.HasBody) { Console.WriteLine(m.FullName + " (no body)"); continue; }
				var refs = m.Body.Instructions.Where(i => i.Operand is FieldReference || i.Operand is MethodReference).Select(i => i.OpCode + " " + (i.Operand is FieldReference ? ((FieldReference)i.Operand).Name : ((MethodReference)i.Operand).Name));
				Console.WriteLine(m.FullName + ": " + string.Join(" | ", refs));
			}
			return 0;
		}

		var rp = new ReaderParameters { AssemblyResolver = new DefaultAssemblyResolver() };
		((DefaultAssemblyResolver)rp.AssemblyResolver).AddSearchDirectory(System.IO.Path.GetDirectoryName(System.IO.Path.GetFullPath(args[1])));
		var photon = AssemblyDefinition.ReadAssembly(args[0], rp);
		var helperAsm = AssemblyDefinition.ReadAssembly(args[1]);
		var helper = helperAsm.MainModule.GetType("VitaSockets");
		var module = photon.MainModule;

		Func<string, int, MethodReference> H = (name, argc) =>
		{
			var md = helper.Methods.Single(m => m.Name == name && m.Parameters.Count == argc);
			return module.ImportReference(md);
		};
		// Socket method (name + param count) -> helper (static, Socket first)
		var map = new Dictionary<string, MethodReference>
		{
			{ "Connect/2", H("Connect", 3) },
			{ "Connect/1", H("Connect", 2) },
			{ "Receive/4", H("Receive", 5) },
			{ "Receive/1", H("Receive", 2) },
			{ "Send/4", H("Send", 5) },
			{ "Send/1", H("Send", 2) },
			{ "set_NoDelay/1", H("SetNoDelay", 2) },
			{ "set_ReceiveTimeout/1", H("SetReceiveTimeout", 2) },
			{ "set_SendTimeout/1", H("SetSendTimeout", 2) },
		};

		int patched = 0;
		foreach (var typeName in new[] { "ExitGames.Client.Photon.SocketTcp", "ExitGames.Client.Photon.SocketUdp" })
		{
			var t = module.GetType(typeName);
			if (t == null) { Console.WriteLine("missing type " + typeName); return 2; }
			foreach (var m in t.Methods.Where(m => m.HasBody))
			{
				foreach (var ins in m.Body.Instructions)
				{
					var mr = ins.Operand as MethodReference;
					if (mr == null || (ins.OpCode != OpCodes.Callvirt && ins.OpCode != OpCodes.Call)) continue;
					if (mr.DeclaringType.FullName != "System.Net.Sockets.Socket") continue;
					string key = mr.Name + "/" + mr.Parameters.Count;
					MethodReference target;
					if (!map.TryGetValue(key, out target)) continue;
					// Connect(IPAddress,int) vs Connect(EndPoint): pick by first param type
					if (mr.Name == "Connect" && mr.Parameters.Count == 2 && mr.Parameters[0].ParameterType.Name != "IPAddress") continue;
					// Send/Receive return int: same for helper. Setters return void: same.
					ins.OpCode = OpCodes.Call;
					ins.Operand = target;
					patched++;
					Console.WriteLine("patched " + t.Name + "." + m.Name + ": Socket::" + key + " -> VitaSockets::" + target.Name);
				}
			}
		}
		photon.Write(args[2]);
		Console.WriteLine("total patched=" + patched);
		return patched > 0 ? 0 : 3;
	}
}
