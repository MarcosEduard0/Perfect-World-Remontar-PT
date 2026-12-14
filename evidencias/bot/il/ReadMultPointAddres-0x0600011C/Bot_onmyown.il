// IL code: Bot onmyown
.method public hidebysig 
	instance int64 ReadMultPointAddres (
		int64 adr,
		int32[] offsetList
	) cil managed 
{
	.param [2]
		.custom instance void [mscorlib]System.ParamArrayAttribute::.ctor() = (
			01 00 00 00
		)
	// Method begins at RVA 0x6f7c
	// Header size: 12
	// Code size: 42 (0x2a)
	.maxstack 4
	.locals init (
		[0] int64,
		[1] int32,
		[2] uint8[]
	)

	IL_0000: ldarg.1
	IL_0001: stloc.0
	IL_0002: ldc.i4.0
	IL_0003: stloc.1
	IL_0004: br.s IL_0022
	// loop start (head: IL_0022)
		IL_0006: ldarg.0
		IL_0007: ldloc.0
		IL_0008: ldc.i4.8
		IL_0009: ldloca.s 2
		IL_000b: call instance int32 Read_Write_ProcessMemory.Memoria64::ReadMam(int64, int32, uint8[]&)
		IL_0010: pop
		IL_0011: ldloc.2
		IL_0012: ldc.i4.0
		IL_0013: call int64 [mscorlib]System.BitConverter::ToInt64(uint8[], int32)
		IL_0018: ldarg.2
		IL_0019: ldloc.1
		IL_001a: ldelem.i4
		IL_001b: conv.i8
		IL_001c: add
		IL_001d: stloc.0
		IL_001e: ldloc.1
		IL_001f: ldc.i4.1
		IL_0020: add
		IL_0021: stloc.1

		IL_0022: ldloc.1
		IL_0023: ldarg.2
		IL_0024: ldlen
		IL_0025: conv.i4
		IL_0026: blt.s IL_0006
	// end loop

	IL_0028: ldloc.0
	IL_0029: ret
} // end of method Memoria64::ReadMultPointAddres
