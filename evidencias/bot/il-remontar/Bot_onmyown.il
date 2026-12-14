// IL code: Bot onmyown
.method public hidebysig 
	instance void remontarPT (
		class Read_Write_ProcessMemory.Memoria64 m,
		class PerfectWorld.PacketSender packet,
		class Flay_Haker.ArrayInventory lv
	) cil managed 
{
	// Method begins at RVA 0xb968
	// Header size: 12
	// Code size: 299 (0x12b)
	.maxstack 4
	.locals init (
		[0] class Auto_Target.Form1/'<>c__DisplayClass301_0',
		[1] class [mscorlib]System.Collections.Generic.List`1<int32>,
		[2] class Auto_Target.Form1/'<>c__DisplayClass301_1',
		[3] int32
	)

	IL_0000: newobj instance void Auto_Target.Form1/'<>c__DisplayClass301_0'::.ctor()
	IL_0005: stloc.0
	IL_0006: ldloc.0
	IL_0007: ldarg.2
	IL_0008: stfld class PerfectWorld.PacketSender Auto_Target.Form1/'<>c__DisplayClass301_0'::packet
	IL_000d: ldloc.0
	IL_000e: ldarg.1
	IL_000f: ldsfld int64 Auto_Target.att::BaseAdr
	IL_0014: ldsfld int32[] Auto_Target.att::meuid
	IL_0019: callvirt instance int32 Read_Write_ProcessMemory.Memoria64::ReadMultPointerInt(int64, int32[])
	IL_001e: stfld int32 Auto_Target.Form1/'<>c__DisplayClass301_0'::meuid
	IL_0023: ldarg.1
	IL_0024: ldsfld int64 Auto_Target.att::BaseAdr
	IL_0029: ldsfld int32[] Auto_Target.att::idlider
	IL_002e: callvirt instance int32 Read_Write_ProcessMemory.Memoria64::ReadMultPointerInt(int64, int32[])
	IL_0033: ldarg.3
	IL_0034: ldarg.1
	IL_0035: callvirt instance class [mscorlib]System.Collections.Generic.List`1<class Flay_Haker.ArrayPT> Flay_Haker.ArrayInventory::ArrayPT(class Read_Write_ProcessMemory.Memoria64)
	IL_003a: ldsfld class [mscorlib]System.Func`2<class Flay_Haker.ArrayPT, int32> Auto_Target.Form1/'<>c'::'<>9__301_0'
	IL_003f: dup
	IL_0040: brtrue.s IL_0059

	IL_0042: pop
	IL_0043: ldsfld class Auto_Target.Form1/'<>c' Auto_Target.Form1/'<>c'::'<>9'
	IL_0048: ldftn instance int32 Auto_Target.Form1/'<>c'::'<remontarPT>b__301_0'(class Flay_Haker.ArrayPT)
	IL_004e: newobj instance void class [mscorlib]System.Func`2<class Flay_Haker.ArrayPT, int32>::.ctor(object, native int)
	IL_0053: dup
	IL_0054: stsfld class [mscorlib]System.Func`2<class Flay_Haker.ArrayPT, int32> Auto_Target.Form1/'<>c'::'<>9__301_0'

	IL_0059: call class [mscorlib]System.Collections.Generic.IEnumerable`1<!!1> [System.Core]System.Linq.Enumerable::Select<class Flay_Haker.ArrayPT, int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>, class [mscorlib]System.Func`2<!!0, !!1>)
	IL_005e: call class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
	IL_0063: stloc.1
	IL_0064: ldloc.0
	IL_0065: ldfld int32 Auto_Target.Form1/'<>c__DisplayClass301_0'::meuid
	IL_006a: bne.un IL_012a

	IL_006f: ldloc.1
	IL_0070: callvirt instance int32 class [mscorlib]System.Collections.Generic.List`1<int32>::get_Count()
	IL_0075: ldc.i4.2
	IL_0076: blt IL_012a

	IL_007b: newobj instance void Auto_Target.Form1/'<>c__DisplayClass301_1'::.ctor()
	IL_0080: stloc.2
	IL_0081: ldloc.1
	IL_0082: call !!0 [System.Core]System.Linq.Enumerable::Last<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
	IL_0087: stloc.3
	IL_0088: ldloc.2
	IL_0089: newobj instance void class [mscorlib]System.Collections.Generic.List`1<int32>::.ctor()
	IL_008e: dup
	IL_008f: ldloc.0
	IL_0090: ldfld int32 Auto_Target.Form1/'<>c__DisplayClass301_0'::meuid
	IL_0095: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<int32>::Add(!0)
	IL_009a: dup
	IL_009b: ldloc.3
	IL_009c: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<int32>::Add(!0)
	IL_00a1: stfld class [mscorlib]System.Collections.Generic.List`1<int32> Auto_Target.Form1/'<>c__DisplayClass301_1'::manter
	IL_00a6: ldloc.1
	IL_00a7: ldloc.2
	IL_00a8: ldftn instance bool Auto_Target.Form1/'<>c__DisplayClass301_1'::'<remontarPT>b__1'(int32)
	IL_00ae: newobj instance void class [mscorlib]System.Func`2<int32, bool>::.ctor(object, native int)
	IL_00b3: call class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0> [System.Core]System.Linq.Enumerable::Where<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>, class [mscorlib]System.Func`2<!!0, bool>)
	IL_00b8: call class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
	IL_00bd: ldloc.0
	IL_00be: ldftn instance void Auto_Target.Form1/'<>c__DisplayClass301_0'::'<remontarPT>b__2'(int32)
	IL_00c4: newobj instance void class [mscorlib]System.Action`1<int32>::.ctor(object, native int)
	IL_00c9: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<int32>::ForEach(class [mscorlib]System.Action`1<!0>)
	IL_00ce: ldloc.3
	IL_00cf: ldloc.0
	IL_00d0: ldfld int32 Auto_Target.Form1/'<>c__DisplayClass301_0'::meuid
	IL_00d5: beq.s IL_012a

	IL_00d7: ldloc.0
	IL_00d8: ldfld class PerfectWorld.PacketSender Auto_Target.Form1/'<>c__DisplayClass301_0'::packet
	IL_00dd: ldloc.3
	IL_00de: callvirt instance void PerfectWorld.PacketSender::Entregarlider(int32)
	IL_00e3: ldc.i4 300
	IL_00e8: call void [mscorlib]System.Threading.Thread::Sleep(int32)
	IL_00ed: ldloc.0
	IL_00ee: ldfld class PerfectWorld.PacketSender Auto_Target.Form1/'<>c__DisplayClass301_0'::packet
	IL_00f3: callvirt instance void PerfectWorld.PacketSender::SairDoGrupo()
	IL_00f8: ldc.i4 300
	IL_00fd: call void [mscorlib]System.Threading.Thread::Sleep(int32)
	IL_0102: ldloc.1
	IL_0103: ldloc.0
	IL_0104: ldftn instance bool Auto_Target.Form1/'<>c__DisplayClass301_0'::'<remontarPT>b__3'(int32)
	IL_010a: newobj instance void class [mscorlib]System.Func`2<int32, bool>::.ctor(object, native int)
	IL_010f: call class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0> [System.Core]System.Linq.Enumerable::Where<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>, class [mscorlib]System.Func`2<!!0, bool>)
	IL_0114: call class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<int32>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
	IL_0119: ldloc.0
	IL_011a: ldftn instance void Auto_Target.Form1/'<>c__DisplayClass301_0'::'<remontarPT>b__4'(int32)
	IL_0120: newobj instance void class [mscorlib]System.Action`1<int32>::.ctor(object, native int)
	IL_0125: callvirt instance void class [mscorlib]System.Collections.Generic.List`1<int32>::ForEach(class [mscorlib]System.Action`1<!0>)

	IL_012a: ret
} // end of method Form1::remontarPT
