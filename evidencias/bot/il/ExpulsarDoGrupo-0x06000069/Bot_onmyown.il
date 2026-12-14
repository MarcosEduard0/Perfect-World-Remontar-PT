// IL code: Bot onmyown
.method public hidebysig 
	instance void ExpulsarDoGrupo (
		int32 IDplayer
	) cil managed 
{
	// Method begins at RVA 0x3254
	// Header size: 12
	// Code size: 80 (0x50)
	.maxstack 4
	.locals init (
		[0] uint8[]
	)

	IL_0000: ldarg.0
	IL_0001: ldfld int32 PerfectWorld.PacketSender::kilarplayergroup
	IL_0006: brtrue.s IL_0020

	IL_0008: ldarg.0
	IL_0009: ldarg.0
	IL_000a: ldfld uint8[] PerfectWorld.PacketSender::kilarplayergrouppkt
	IL_000f: ldarg.0
	IL_0010: ldflda int32 PerfectWorld.PacketSender::kilarplayergroup
	IL_0015: ldarg.0
	IL_0016: ldflda uint8[] PerfectWorld.PacketSender::kilarplayergrouprev
	IL_001b: call instance void PerfectWorld.PacketSender::loadPacket(uint8[], int32&, uint8[]&)

	IL_0020: ldarg.1
	IL_0021: call uint8[] [mscorlib]System.BitConverter::GetBytes(int32)
	IL_0026: stloc.0
	IL_0027: ldarg.0
	IL_0028: ldfld native int PerfectWorld.PacketSender::pr_processHandle
	IL_002d: ldarg.0
	IL_002e: ldfld int32 PerfectWorld.PacketSender::kilarplayergroup
	IL_0033: ldc.i4.2
	IL_0034: add
	IL_0035: ldloc.0
	IL_0036: call void MemFunctions::MemWriteBytes(native int, int32, uint8[])
	IL_003b: ldarg.0
	IL_003c: ldarg.0
	IL_003d: ldfld uint8[] PerfectWorld.PacketSender::kilarplayergrouprev
	IL_0042: ldarg.0
	IL_0043: ldfld uint8[] PerfectWorld.PacketSender::kilarplayergrouppkt
	IL_0048: ldlen
	IL_0049: conv.i4
	IL_004a: call instance void PerfectWorld.PacketSender::sendPacket(uint8[], int32)
	IL_004f: ret
} // end of method PacketSender::ExpulsarDoGrupo
