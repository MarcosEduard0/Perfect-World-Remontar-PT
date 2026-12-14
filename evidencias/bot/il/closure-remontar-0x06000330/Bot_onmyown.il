// IL code: Bot onmyown
.method assembly hidebysig 
	instance void '<remontarPT>b__2' (
		int32 id
	) cil managed 
{
	// Method begins at RVA 0x191fa
	// Header size: 1
	// Code size: 20 (0x14)
	.maxstack 8

	IL_0000: ldarg.0
	IL_0001: ldfld class PerfectWorld.PacketSender Auto_Target.Form1/'<>c__DisplayClass301_0'::packet
	IL_0006: ldarg.1
	IL_0007: callvirt instance void PerfectWorld.PacketSender::ExpulsarDoGrupo(int32)
	IL_000c: ldc.i4.s 100
	IL_000e: call void [mscorlib]System.Threading.Thread::Sleep(int32)
	IL_0013: ret
} // end of method '<>c__DisplayClass301_0'::'<remontarPT>b__2'
