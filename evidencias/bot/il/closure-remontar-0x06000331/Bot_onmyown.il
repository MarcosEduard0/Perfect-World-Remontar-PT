// IL code: Bot onmyown
.method assembly hidebysig 
	instance bool '<remontarPT>b__3' (
		int32 id
	) cil managed 
{
	// Method begins at RVA 0x1920f
	// Header size: 1
	// Code size: 13 (0xd)
	.maxstack 8

	IL_0000: ldarg.1
	IL_0001: ldarg.0
	IL_0002: ldfld int32 Auto_Target.Form1/'<>c__DisplayClass301_0'::meuid
	IL_0007: ceq
	IL_0009: ldc.i4.0
	IL_000a: ceq
	IL_000c: ret
} // end of method '<>c__DisplayClass301_0'::'<remontarPT>b__3'
