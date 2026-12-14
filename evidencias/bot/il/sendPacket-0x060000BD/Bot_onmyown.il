// IL code: Bot onmyown
.method public hidebysig 
	instance void sendPacket (
		uint8[] packetLocation,
		int32 packetSize
	) cil managed 
{
	// Method begins at RVA 0x5bac
	// Header size: 12
	// Code size: 74 (0x4a)
	.maxstack 3

	IL_0000: ldarg.0
	IL_0001: ldfld int32 PerfectWorld.PacketSender::sendPacketOpcodeAddress
	IL_0006: brtrue.s IL_000e

	IL_0008: ldarg.0
	IL_0009: call instance void PerfectWorld.PacketSender::loadSendPacketOpcode()

	IL_000e: ldarg.0
	IL_000f: ldfld native int PerfectWorld.PacketSender::pr_processHandle
	IL_0014: ldarg.0
	IL_0015: ldfld int32 PerfectWorld.PacketSender::packetAddressLocation
	IL_001a: ldarg.1
	IL_001b: call void MemFunctions::MemWriteBytes(native int, int32, uint8[])
	IL_0020: ldarg.0
	IL_0021: ldfld native int PerfectWorld.PacketSender::pr_processHandle
	IL_0026: ldarg.0
	IL_0027: ldfld int32 PerfectWorld.PacketSender::packetSizeAddress
	IL_002c: ldarg.2
	IL_002d: conv.u1
	IL_002e: call void MemFunctions::MemWriteByte(native int, int32, uint8)
	IL_0033: ldarg.0
	IL_0034: ldfld native int PerfectWorld.PacketSender::pr_processHandle
	IL_0039: ldarg.0
	IL_003a: ldfld int32 PerfectWorld.PacketSender::sendPacketOpcodeAddress
	IL_003f: call native int MemFunctions::CreateRemoteThread(native int, int32)
	IL_0044: call void MemFunctions::WaitForSingleObject(native int)
	IL_0049: ret
} // end of method PacketSender::sendPacket
