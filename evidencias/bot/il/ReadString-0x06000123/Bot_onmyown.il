// IL code: Bot onmyown
.method public hidebysig 
	instance string ReadString (
		int64 adr,
		int32 stringize
	) cil managed 
{
	// Method begins at RVA 0x706c
	// Header size: 12
	// Code size: 25 (0x19)
	.maxstack 4
	.locals init (
		[0] uint8[]
	)

	IL_0000: ldarg.0
	IL_0001: ldarg.1
	IL_0002: ldarg.2
	IL_0003: ldloca.s 0
	IL_0005: call instance int32 Read_Write_ProcessMemory.Memoria64::ReadMam(int64, int32, uint8[]&)
	IL_000a: pop
	IL_000b: call class [mscorlib]System.Text.Encoding [mscorlib]System.Text.Encoding::get_Unicode()
	IL_0010: ldloc.0
	IL_0011: ldc.i4.0
	IL_0012: ldarg.2
	IL_0013: callvirt instance string [mscorlib]System.Text.Encoding::GetString(uint8[], int32, int32)
	IL_0018: ret
} // end of method Memoria64::ReadString
