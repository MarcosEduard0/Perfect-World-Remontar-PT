// IL code: Bot onmyown
.method public hidebysig 
	instance void Hotkey (
		int32 id
	) cil managed 
{
	// Method begins at RVA 0x8dfc
	// Header size: 12
	// Code size: 551 (0x227)
	.maxstack 4
	.locals init (
		[0] int32,
		[1] int32,
		[2] int32,
		[3] int32,
		[4] int32,
		[5] int32,
		[6] int32,
		[7] int32,
		[8] int32,
		[9] int32,
		[10] int32,
		[11] int32,
		[12] int32,
		[13] int32,
		[14] int32,
		[15] int32,
		[16] int32,
		[17] int32,
		[18] int32,
		[19] int32,
		[20] int32,
		[21] int32,
		[22] int32,
		[23] int32,
		[24] int32,
		[25] int32,
		[26] int32,
		[27] int32,
		[28] valuetype [System.Windows.Forms]System.Windows.Forms.Keys[],
		[29] int32,
		[30] int32,
		[31] valuetype [System.Windows.Forms]System.Windows.Forms.Keys,
		[32] int32,
		[33] int32
	)

	IL_0000: ldarg.1
	IL_0001: ldc.i4.1
	IL_0002: bne.un.s IL_001c

	IL_0004: ldc.i4.1
	IL_0005: stloc.0
	IL_0006: ldarg.0
	IL_0007: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::meditarr
	IL_000c: stloc.1
	IL_000d: ldarg.0
	IL_000e: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0013: ldloc.0
	IL_0014: ldc.i4.0
	IL_0015: ldloc.1
	IL_0016: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_001b: pop

	IL_001c: ldarg.1
	IL_001d: ldc.i4.2
	IL_001e: bne.un.s IL_0038

	IL_0020: ldc.i4.2
	IL_0021: stloc.2
	IL_0022: ldarg.0
	IL_0023: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::bufar
	IL_0028: stloc.3
	IL_0029: ldarg.0
	IL_002a: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_002f: ldloc.2
	IL_0030: ldc.i4.0
	IL_0031: ldloc.3
	IL_0032: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0037: pop

	IL_0038: ldarg.1
	IL_0039: ldc.i4.3
	IL_003a: bne.un.s IL_0058

	IL_003c: ldc.i4.3
	IL_003d: stloc.s 4
	IL_003f: ldarg.0
	IL_0040: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::atacar
	IL_0045: stloc.s 5
	IL_0047: ldarg.0
	IL_0048: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_004d: ldloc.s 4
	IL_004f: ldc.i4.0
	IL_0050: ldloc.s 5
	IL_0052: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0057: pop

	IL_0058: ldarg.1
	IL_0059: ldc.i4.4
	IL_005a: bne.un.s IL_0078

	IL_005c: ldc.i4.4
	IL_005d: stloc.s 6
	IL_005f: ldarg.0
	IL_0060: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::autof12
	IL_0065: stloc.s 7
	IL_0067: ldarg.0
	IL_0068: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_006d: ldloc.s 6
	IL_006f: ldc.i4.0
	IL_0070: ldloc.s 7
	IL_0072: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0077: pop

	IL_0078: ldarg.1
	IL_0079: ldc.i4.5
	IL_007a: bne.un.s IL_0098

	IL_007c: ldc.i4.5
	IL_007d: stloc.s 8
	IL_007f: ldarg.0
	IL_0080: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::pegaritems
	IL_0085: stloc.s 9
	IL_0087: ldarg.0
	IL_0088: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_008d: ldloc.s 8
	IL_008f: ldc.i4.0
	IL_0090: ldloc.s 9
	IL_0092: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0097: pop

	IL_0098: ldarg.1
	IL_0099: ldc.i4.6
	IL_009a: bne.un.s IL_00b8

	IL_009c: ldc.i4.6
	IL_009d: stloc.s 10
	IL_009f: ldarg.0
	IL_00a0: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::hotkeymontarpt
	IL_00a5: stloc.s 11
	IL_00a7: ldarg.0
	IL_00a8: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_00ad: ldloc.s 10
	IL_00af: ldc.i4.0
	IL_00b0: ldloc.s 11
	IL_00b2: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_00b7: pop

	IL_00b8: ldarg.1
	IL_00b9: ldc.i4.7
	IL_00ba: bne.un.s IL_00d8

	IL_00bc: ldc.i4.7
	IL_00bd: stloc.s 12
	IL_00bf: ldarg.0
	IL_00c0: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::skilldaimon
	IL_00c5: stloc.s 13
	IL_00c7: ldarg.0
	IL_00c8: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_00cd: ldloc.s 12
	IL_00cf: ldc.i4.0
	IL_00d0: ldloc.s 13
	IL_00d2: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_00d7: pop

	IL_00d8: ldarg.1
	IL_00d9: ldc.i4.8
	IL_00da: bne.un.s IL_00f4

	IL_00dc: ldc.i4.8
	IL_00dd: stloc.s 14
	IL_00df: ldc.i4.s 37
	IL_00e1: stloc.s 15
	IL_00e3: ldarg.0
	IL_00e4: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_00e9: ldloc.s 14
	IL_00eb: ldc.i4.0
	IL_00ec: ldloc.s 15
	IL_00ee: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_00f3: pop

	IL_00f4: ldarg.1
	IL_00f5: ldc.i4.s 9
	IL_00f7: bne.un.s IL_0112

	IL_00f9: ldc.i4.s 9
	IL_00fb: stloc.s 16
	IL_00fd: ldc.i4.s 97
	IL_00ff: stloc.s 17
	IL_0101: ldarg.0
	IL_0102: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0107: ldloc.s 16
	IL_0109: ldc.i4.0
	IL_010a: ldloc.s 17
	IL_010c: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0111: pop

	IL_0112: ldarg.1
	IL_0113: ldc.i4.s 10
	IL_0115: bne.un.s IL_0130

	IL_0117: ldc.i4.s 10
	IL_0119: stloc.s 18
	IL_011b: ldc.i4.s 38
	IL_011d: stloc.s 19
	IL_011f: ldarg.0
	IL_0120: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0125: ldloc.s 18
	IL_0127: ldc.i4.0
	IL_0128: ldloc.s 19
	IL_012a: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_012f: pop

	IL_0130: ldarg.1
	IL_0131: ldc.i4.s 11
	IL_0133: bne.un.s IL_014e

	IL_0135: ldc.i4.s 11
	IL_0137: stloc.s 20
	IL_0139: ldc.i4.s 99
	IL_013b: stloc.s 21
	IL_013d: ldarg.0
	IL_013e: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0143: ldloc.s 20
	IL_0145: ldc.i4.0
	IL_0146: ldloc.s 21
	IL_0148: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_014d: pop

	IL_014e: ldarg.1
	IL_014f: ldc.i4.s 12
	IL_0151: bne.un.s IL_0170

	IL_0153: ldc.i4.s 12
	IL_0155: stloc.s 22
	IL_0157: ldarg.0
	IL_0158: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::teleportar
	IL_015d: stloc.s 23
	IL_015f: ldarg.0
	IL_0160: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0165: ldloc.s 22
	IL_0167: ldc.i4.0
	IL_0168: ldloc.s 23
	IL_016a: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_016f: pop

	IL_0170: ldarg.1
	IL_0171: ldc.i4.s 13
	IL_0173: bne.un.s IL_0192

	IL_0175: ldc.i4.s 13
	IL_0177: stloc.s 24
	IL_0179: ldarg.0
	IL_017a: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::seguir
	IL_017f: stloc.s 25
	IL_0181: ldarg.0
	IL_0182: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_0187: ldloc.s 24
	IL_0189: ldc.i4.0
	IL_018a: ldloc.s 25
	IL_018c: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0191: pop

	IL_0192: ldarg.1
	IL_0193: ldc.i4.s 14
	IL_0195: bne.un.s IL_01b4

	IL_0197: ldc.i4.s 14
	IL_0199: stloc.s 26
	IL_019b: ldarg.0
	IL_019c: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::remontarpt
	IL_01a1: stloc.s 27
	IL_01a3: ldarg.0
	IL_01a4: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_01a9: ldloc.s 26
	IL_01ab: ldc.i4.0
	IL_01ac: ldloc.s 27
	IL_01ae: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_01b3: pop

	IL_01b4: ldarg.1
	IL_01b5: ldc.i4.s 15
	IL_01b7: bne.un.s IL_01fe

	IL_01b9: ldc.i4.6
	IL_01ba: newarr [System.Windows.Forms]System.Windows.Forms.Keys
	IL_01bf: dup
	IL_01c0: ldtoken field valuetype '<PrivateImplementationDetails>'/'__StaticArrayInitTypeSize=24' '<PrivateImplementationDetails>'::C97B4728A5C43CCD89F01EA3359382A4C043D1EA397AF94C1A048A23160E6AAD
	IL_01c5: call void [mscorlib]System.Runtime.CompilerServices.RuntimeHelpers::InitializeArray(class [mscorlib]System.Array, valuetype [mscorlib]System.RuntimeFieldHandle)
	IL_01ca: stloc.s 28
	IL_01cc: ldc.i4.0
	IL_01cd: stloc.s 29
	IL_01cf: br.s IL_01f6
	// loop start (head: IL_01f6)
		IL_01d1: ldc.i4.s 15
		IL_01d3: ldloc.s 29
		IL_01d5: add
		IL_01d6: stloc.s 30
		IL_01d8: ldloc.s 28
		IL_01da: ldloc.s 29
		IL_01dc: ldelem.i4
		IL_01dd: stloc.s 31
		IL_01df: ldarg.0
		IL_01e0: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
		IL_01e5: ldloc.s 30
		IL_01e7: ldc.i4.0
		IL_01e8: ldloc.s 31
		IL_01ea: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
		IL_01ef: pop
		IL_01f0: ldloc.s 29
		IL_01f2: ldc.i4.1
		IL_01f3: add
		IL_01f4: stloc.s 29

		IL_01f6: ldloc.s 29
		IL_01f8: ldloc.s 28
		IL_01fa: ldlen
		IL_01fb: conv.i4
		IL_01fc: blt.s IL_01d1
	// end loop

	IL_01fe: ldarg.1
	IL_01ff: ldc.i4 777
	IL_0204: bne.un.s IL_0226

	IL_0206: ldc.i4 777
	IL_020b: stloc.s 32
	IL_020d: ldarg.0
	IL_020e: ldfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::ressucitar
	IL_0213: stloc.s 33
	IL_0215: ldarg.0
	IL_0216: call instance native int [System.Windows.Forms]System.Windows.Forms.Control::get_Handle()
	IL_021b: ldloc.s 32
	IL_021d: ldc.i4.0
	IL_021e: ldloc.s 33
	IL_0220: call bool Auto_Target.Form1::RegisterHotKey(native int, int32, int32, int32)
	IL_0225: pop

	IL_0226: ret
} // end of method Form1::Hotkey
