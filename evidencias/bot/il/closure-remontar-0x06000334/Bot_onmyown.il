// IL code: Bot onmyown
.method assembly hidebysig 
	instance bool '<remontarPT>b__1' (
		int32 id
	) cil managed 
{
	// Method begins at RVA 0x1923d
	// Header size: 1
	// Code size: 16 (0x10)
	.maxstack 8

	IL_0000: ldarg.0
	IL_0001: ldfld class [mscorlib]System.Collections.Generic.List`1<int32> Auto_Target.Form1/'<>c__DisplayClass301_1'::manter
	IL_0006: ldarg.1
	IL_0007: callvirt instance bool class [mscorlib]System.Collections.Generic.List`1<int32>::Contains(!0)
	IL_000c: ldc.i4.0
	IL_000d: ceq
	IL_000f: ret
} // end of method '<>c__DisplayClass301_1'::'<remontarPT>b__1'
