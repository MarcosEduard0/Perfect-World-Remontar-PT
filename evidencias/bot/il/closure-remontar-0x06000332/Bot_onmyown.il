// IL code: Bot onmyown
.method assembly hidebysig 
	instance void '<remontarPT>b__4' (
		int32 id
	) cil managed 
{
	// Method begins at RVA 0x1921d
	// Header size: 1
	// Code size: 23 (0x17)
	.maxstack 8

	IL_0000: ldc.i4 1000
	IL_0005: call void [mscorlib]System.Threading.Thread::Sleep(int32)
	IL_000a: ldarg.0
	IL_000b: ldfld class PerfectWorld.PacketSender Auto_Target.Form1/'<>c__DisplayClass301_0'::packet
	IL_0010: ldarg.1
	IL_0011: callvirt instance void PerfectWorld.PacketSender::SendGroup(int32)
	IL_0016: ret
} // end of method '<>c__DisplayClass301_0'::'<remontarPT>b__4'
