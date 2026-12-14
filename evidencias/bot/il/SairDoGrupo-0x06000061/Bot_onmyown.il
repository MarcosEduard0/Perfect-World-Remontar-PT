// IL code: Bot onmyown
.method public hidebysig 
	instance void SairDoGrupo () cil managed 
{
	// Method begins at RVA 0x2fc9
	// Header size: 1
	// Code size: 53 (0x35)
	.maxstack 8

	IL_0000: ldarg.0
	IL_0001: ldfld int32 PerfectWorld.PacketSender::sairdapt
	IL_0006: brtrue.s IL_0020

	IL_0008: ldarg.0
	IL_0009: ldarg.0
	IL_000a: ldfld uint8[] PerfectWorld.PacketSender::sairdaptpkt
	IL_000f: ldarg.0
	IL_0010: ldflda int32 PerfectWorld.PacketSender::sairdapt
	IL_0015: ldarg.0
	IL_0016: ldflda uint8[] PerfectWorld.PacketSender::sairdaptrev
	IL_001b: call instance void PerfectWorld.PacketSender::loadPacket(uint8[], int32&, uint8[]&)

	IL_0020: ldarg.0
	IL_0021: ldarg.0
	IL_0022: ldfld uint8[] PerfectWorld.PacketSender::sairdaptrev
	IL_0027: ldarg.0
	IL_0028: ldfld uint8[] PerfectWorld.PacketSender::sairdaptpkt
	IL_002d: ldlen
	IL_002e: conv.i4
	IL_002f: call instance void PerfectWorld.PacketSender::sendPacket(uint8[], int32)
	IL_0034: ret
} // end of method PacketSender::SairDoGrupo
