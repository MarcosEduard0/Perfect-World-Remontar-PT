// IL code: Bot onmyown
.method public hidebysig 
	instance int32 ReadMultPointAddres (
		int32 adr,
		int32[] offsetList
	) cil managed 
{
	// Method begins at RVA 0x6864
	// Header size: 12
	// Code size: 41 (0x29)
	.maxstack 4
	.locals init (
		[0] int32,
		[1] int32,
		[2] uint8[]
	)

	IL_0000: ldarg.1
	IL_0001: stloc.0
	IL_0002: ldc.i4.0
	IL_0003: stloc.1
	IL_0004: br.s IL_0021
	// loop start (head: IL_0021)
		IL_0006: ldarg.0
		IL_0007: ldloc.0
		IL_0008: ldc.i4.4
		IL_0009: ldloca.s 2
		IL_000b: call instance int32 Read_Write_ProcessMemory.Memoria::ReadMam(int32, int32, uint8[]&)
		IL_0010: pop
		IL_0011: ldloc.2
		IL_0012: ldc.i4.0
		IL_0013: call int32 [mscorlib]System.BitConverter::ToInt32(uint8[], int32)
		IL_0018: ldarg.2
		IL_0019: ldloc.1
		IL_001a: ldelem.i4
		IL_001b: add
		IL_001c: stloc.0
		IL_001d: ldloc.1
		IL_001e: ldc.i4.1
		IL_001f: add
		IL_0020: stloc.1

		IL_0021: ldloc.1
		IL_0022: ldarg.2
		IL_0023: ldlen
		IL_0024: conv.i4
		IL_0025: blt.s IL_0006
	// end loop

	IL_0027: ldloc.0
	IL_0028: ret
} // end of method Memoria::ReadMultPointAddres
