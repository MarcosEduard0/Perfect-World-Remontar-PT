// IL code: Bot onmyown
.method public hidebysig 
	instance class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT> ArrayPT (
		class Read_Write_ProcessMemory.Memoria64 mam
	) cil managed 
{
	// Method begins at RVA 0x1840c
	// Header size: 12
	// Code size: 133 (0x85)
	.maxstack 7
	.locals init (
		[0] int32,
		[1] int32,
		[2] class Flay_Haker.ArrayPT
	)

	IL_0000: ldarg.0
	IL_0001: ldfld class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT> Flay_Haker.ArrayInventory::ListPT
	IL_0006: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT>::Clear()
	IL_000b: ldarg.1
	IL_000c: ldsfld int64 Auto_Target.att::BaseAdr
	IL_0011: ldsfld int32[] Auto_Target.att::countPT
	IL_0016: callvirt instance int32 Read_Write_ProcessMemory.Memoria64::ReadMultPointerInt(int64, int32[])
	IL_001b: stloc.0
	IL_001c: ldc.i4.0
	IL_001d: stloc.1
	IL_001e: br.s IL_007a
	// loop start (head: IL_007a)
		IL_0020: newobj instance void Flay_Haker.ArrayPT::.ctor()
		IL_0025: stloc.2
		IL_0026: ldloc.2
		IL_0027: ldarg.1
		IL_0028: ldsfld int64 Auto_Target.att::BaseAdr
		IL_002d: ldc.i4.5
		IL_002e: newarr [mscorlib]System.Int32
		IL_0033: dup
		IL_0034: ldtoken field valuetype '<PrivateImplementationDetails>'/'__StaticArrayInitTypeSize=20' '<PrivateImplementationDetails>'::'3517AC8AB1B77905A0FD71117DF654A7C7CAE7E0EDE65E0CAD04AD85CBBF2C03'
		IL_0039: call void [mscorlib]System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(class [mscorlib]System.Array, valuetype [mscorlib]System.RuntimeFieldHandle)
		IL_003e: callvirt instance int64 Read_Write_ProcessMemory.Memoria64::ReadMultPointAddres(int64, int32[])
		IL_0043: ldloc.1
		IL_0044: ldc.i4.8
		IL_0045: mul
		IL_0046: conv.i8
		IL_0047: add
		IL_0048: stfld int64 Flay_Haker.ArrayPT::ba
		IL_004d: ldloc.2
		IL_004e: ldarg.1
		IL_004f: ldloc.2
		IL_0050: ldfld int64 Flay_Haker.ArrayPT::ba
		IL_0055: ldc.i4.1
		IL_0056: newarr [mscorlib]System.Int32
		IL_005b: dup
		IL_005c: ldc.i4.0
		IL_005d: ldc.i4.s 24
		IL_005f: stelem.i4
		IL_0060: callvirt instance int32 Read_Write_ProcessMemory.Memoria64::ReadMultPointerInt(int64, int32[])
		IL_0065: stfld int32 Flay_Haker.ArrayPT::id
		IL_006a: ldarg.0
		IL_006b: ldfld class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT> Flay_Haker.ArrayInventory::ListPT
		IL_0070: ldloc.2
		IL_0071: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT>::Add(!0)
		IL_0076: ldloc.1
		IL_0077: ldc.i4.1
		IL_0078: add
		IL_0079: stloc.1

		IL_007a: ldloc.1
		IL_007b: ldloc.0
		IL_007c: blt.s IL_0020
	// end loop

	IL_007e: ldarg.0
	IL_007f: ldfld class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT> Flay_Haker.ArrayInventory::ListPT
	IL_0084: ret
} // end of method ArrayInventory::ArrayPT
