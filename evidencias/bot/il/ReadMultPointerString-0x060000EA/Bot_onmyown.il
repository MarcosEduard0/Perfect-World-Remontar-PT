// IL code: Bot onmyown
.method public hidebysig 
	instance string ReadMultPointerString (
		int32 adr,
		int32 stringsize,
		int32[] offsetlist
	) cil managed 
{
	// Method begins at RVA 0x6a00
	// Header size: 12
	// Code size: 18 (0x12)
	.maxstack 3
	.locals init (
		[0] int32
	)

	IL_0000: ldarg.0
	IL_0001: ldarg.1
	IL_0002: ldarg.3
	IL_0003: call instance int32 Read_Write_ProcessMemory.Memoria::ReadMultPointAddres(int32, int32[])
	IL_0008: stloc.0
	IL_0009: ldarg.0
	IL_000a: ldloc.0
	IL_000b: ldarg.2
	IL_000c: call instance string Read_Write_ProcessMemory.Memoria::ReadString(int32, int32)
	IL_0011: ret
} // end of method Memoria::ReadMultPointerString
