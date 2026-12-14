// IL code: Bot onmyown
.method public hidebysig static 
	void WaitForSingleObject (
		native int threadHandle
	) cil managed 
{
	// Method begins at RVA 0x2637
	// Header size: 1
	// Code size: 9 (0x9)
	.maxstack 8

	IL_0000: ldarg.0
	IL_0001: ldc.i4.m1
	IL_0002: call uint32 MemFunctions::WaitForSingleObject(native int, uint32)
	IL_0007: pop
	IL_0008: ret
} // end of method MemFunctions::WaitForSingleObject
