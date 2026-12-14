// IL code: Bot onmyown
.method private hidebysig 
	instance void CarregarTeclas () cil managed 
{
	// Method begins at RVA 0xd970
	// Header size: 12
	// Code size: 1004 (0x3ec)
	.maxstack 5
	.locals init (
		[0] string[],
		[1] int32,
		[2] string[],
		[3] valuetype [System.Windows.Forms]System.Windows.Forms.Keys,
		[4] string,
		[5] int32,
		[6] char,
		[7] bool
	)

	IL_0000: ldstr "Hotkey.ini"
	IL_0005: call bool [mscorlib]System.IO.File::Exists(string)
	IL_000a: brfalse IL_03eb

	IL_000f: ldstr "Hotkey.ini"
	IL_0014: call string[] [mscorlib]System.IO.File::ReadAllLines(string)
	IL_0019: stloc.0
	IL_001a: ldc.i4.0
	IL_001b: stloc.1
	IL_001c: br IL_03bc
	// loop start (head: IL_03bc)
		IL_0021: ldloc.0
		IL_0022: ldloc.1
		IL_0023: ldelem.ref
		IL_0024: ldc.i4.1
		IL_0025: newarr [mscorlib]System.Char
		IL_002a: dup
		IL_002b: ldc.i4.0
		IL_002c: ldc.i4.s 61
		IL_002e: stelem.i2
		IL_002f: callvirt instance string[] [mscorlib]System.String::Split(char[])
		IL_0034: stloc.2
		IL_0035: ldloc.2
		IL_0036: ldlen
		IL_0037: conv.i4
		IL_0038: ldc.i4.2
		IL_0039: bne.un IL_03b8

		IL_003e: ldloc.2
		IL_003f: ldc.i4.1
		IL_0040: ldelem.ref
		IL_0041: ldloca.s 3
		IL_0043: call bool [mscorlib]System.Enum::TryParse<valuetype [System.Windows.Forms]System.Windows.Forms.Keys>(string, !!0&)
		IL_0048: brfalse IL_0365

		IL_004d: ldloc.2
		IL_004e: ldc.i4.0
		IL_004f: ldelem.ref
		IL_0050: stloc.s 4
		IL_0052: ldloc.s 4
		IL_0054: brfalse IL_03b8

		IL_0059: ldloc.s 4
		IL_005b: call instance int32 [mscorlib]System.String::get_Length()
		IL_0060: stloc.s 5
		IL_0062: ldloc.s 5
		IL_0064: ldc.i4.6
		IL_0065: sub
		IL_0066: switch (IL_012f, IL_0119, IL_0090, IL_01c9, IL_00ab, IL_00cc, IL_019d, IL_01b3)

		IL_008b: br IL_03b8

		IL_0090: ldloc.s 4
		IL_0092: ldc.i4.0
		IL_0093: call instance char [mscorlib]System.String::get_Chars(int32)
		IL_0098: stloc.s 6
		IL_009a: ldloc.s 6
		IL_009c: ldc.i4.s 66
		IL_009e: beq.s IL_00ed

		IL_00a0: ldloc.s 6
		IL_00a2: ldc.i4.s 77
		IL_00a4: beq.s IL_0103

		IL_00a6: br IL_03b8

		IL_00ab: ldloc.s 4
		IL_00ad: ldc.i4.0
		IL_00ae: call instance char [mscorlib]System.String::get_Chars(int32)
		IL_00b3: stloc.s 6
		IL_00b5: ldloc.s 6
		IL_00b7: ldc.i4.s 80
		IL_00b9: beq IL_0145

		IL_00be: ldloc.s 6
		IL_00c0: ldc.i4.s 84
		IL_00c2: beq IL_015b

		IL_00c7: br IL_03b8

		IL_00cc: ldloc.s 4
		IL_00ce: ldc.i4.1
		IL_00cf: call instance char [mscorlib]System.String::get_Chars(int32)
		IL_00d4: stloc.s 6
		IL_00d6: ldloc.s 6
		IL_00d8: ldc.i4.s 101
		IL_00da: beq IL_0187

		IL_00df: ldloc.s 6
		IL_00e1: ldc.i4.s 107
		IL_00e3: beq IL_0171

		IL_00e8: br IL_03b8

		IL_00ed: ldloc.s 4
		IL_00ef: ldstr "BuffarPT"
		IL_00f4: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_00f9: brtrue IL_01df

		IL_00fe: br IL_03b8

		IL_0103: ldloc.s 4
		IL_0105: ldstr "MontarPT"
		IL_010a: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_010f: brtrue IL_026f

		IL_0114: br IL_03b8

		IL_0119: ldloc.s 4
		IL_011b: ldstr "Meditar"
		IL_0120: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0125: brtrue IL_0203

		IL_012a: br IL_03b8

		IL_012f: ldloc.s 4
		IL_0131: ldstr "Atacar"
		IL_0136: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_013b: brtrue IL_0227

		IL_0140: br IL_03b8

		IL_0145: ldloc.s 4
		IL_0147: ldstr "PegarItems"
		IL_014c: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0151: brtrue IL_024b

		IL_0156: br IL_03b8

		IL_015b: ldloc.s 4
		IL_015d: ldstr "Teleportar"
		IL_0162: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0167: brtrue IL_02b7

		IL_016c: br IL_03b8

		IL_0171: ldloc.s 4
		IL_0173: ldstr "SkillDaimon"
		IL_0178: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_017d: brtrue IL_0293

		IL_0182: br IL_03b8

		IL_0187: ldloc.s 4
		IL_0189: ldstr "SeguirParar"
		IL_018e: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0193: brtrue IL_02ff

		IL_0198: br IL_03b8

		IL_019d: ldloc.s 4
		IL_019f: ldstr "Auto Cultivo"
		IL_01a4: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_01a9: brtrue IL_02db

		IL_01ae: br IL_03b8

		IL_01b3: ldloc.s 4
		IL_01b5: ldstr "RemontarGrupo"
		IL_01ba: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_01bf: brtrue IL_0323

		IL_01c4: br IL_03b8

		IL_01c9: ldloc.s 4
		IL_01cb: ldstr "Accressep"
		IL_01d0: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_01d5: brtrue IL_0344

		IL_01da: br IL_03b8

		IL_01df: ldarg.0
		IL_01e0: ldloc.3
		IL_01e1: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::bufar
		IL_01e6: ldarg.0
		IL_01e7: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_bufar
		IL_01ec: ldloca.s 3
		IL_01ee: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_01f4: callvirt instance string [mscorlib]System.Object::ToString()
		IL_01f9: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_01fe: br IL_03b8

		IL_0203: ldarg.0
		IL_0204: ldloc.3
		IL_0205: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::meditarr
		IL_020a: ldarg.0
		IL_020b: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_meditar
		IL_0210: ldloca.s 3
		IL_0212: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0218: callvirt instance string [mscorlib]System.Object::ToString()
		IL_021d: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_0222: br IL_03b8

		IL_0227: ldarg.0
		IL_0228: ldloc.3
		IL_0229: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::atacar
		IL_022e: ldarg.0
		IL_022f: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_atacar
		IL_0234: ldloca.s 3
		IL_0236: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_023c: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0241: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_0246: br IL_03b8

		IL_024b: ldarg.0
		IL_024c: ldloc.3
		IL_024d: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::pegaritems
		IL_0252: ldarg.0
		IL_0253: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_cataritem
		IL_0258: ldloca.s 3
		IL_025a: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0260: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0265: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_026a: br IL_03b8

		IL_026f: ldarg.0
		IL_0270: ldloc.3
		IL_0271: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::hotkeymontarpt
		IL_0276: ldarg.0
		IL_0277: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_autopt
		IL_027c: ldloca.s 3
		IL_027e: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0284: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0289: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_028e: br IL_03b8

		IL_0293: ldarg.0
		IL_0294: ldloc.3
		IL_0295: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::skilldaimon
		IL_029a: ldarg.0
		IL_029b: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_skilldaimon
		IL_02a0: ldloca.s 3
		IL_02a2: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_02a8: callvirt instance string [mscorlib]System.Object::ToString()
		IL_02ad: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_02b2: br IL_03b8

		IL_02b7: ldarg.0
		IL_02b8: ldloc.3
		IL_02b9: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::teleportar
		IL_02be: ldarg.0
		IL_02bf: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_teleportar
		IL_02c4: ldloca.s 3
		IL_02c6: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_02cc: callvirt instance string [mscorlib]System.Object::ToString()
		IL_02d1: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_02d6: br IL_03b8

		IL_02db: ldarg.0
		IL_02dc: ldloc.3
		IL_02dd: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::autof12
		IL_02e2: ldarg.0
		IL_02e3: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_autof12
		IL_02e8: ldloca.s 3
		IL_02ea: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_02f0: callvirt instance string [mscorlib]System.Object::ToString()
		IL_02f5: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_02fa: br IL_03b8

		IL_02ff: ldarg.0
		IL_0300: ldloc.3
		IL_0301: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::seguir
		IL_0306: ldarg.0
		IL_0307: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_seguir
		IL_030c: ldloca.s 3
		IL_030e: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0314: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0319: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_031e: br IL_03b8

		IL_0323: ldarg.0
		IL_0324: ldloc.3
		IL_0325: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::remontarpt
		IL_032a: ldarg.0
		IL_032b: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_remontarpt
		IL_0330: ldloca.s 3
		IL_0332: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0338: callvirt instance string [mscorlib]System.Object::ToString()
		IL_033d: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_0342: br.s IL_03b8

		IL_0344: ldarg.0
		IL_0345: ldloc.3
		IL_0346: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::ressucitar
		IL_034b: ldarg.0
		IL_034c: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_accressep
		IL_0351: ldloca.s 3
		IL_0353: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0359: callvirt instance string [mscorlib]System.Object::ToString()
		IL_035e: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
		IL_0363: br.s IL_03b8

		IL_0365: ldloc.2
		IL_0366: ldc.i4.1
		IL_0367: ldelem.ref
		IL_0368: callvirt instance string [mscorlib]System.String::ToLower()
		IL_036d: ldstr "true"
		IL_0372: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0377: stloc.s 7
		IL_0379: ldloc.2
		IL_037a: ldc.i4.0
		IL_037b: ldelem.ref
		IL_037c: stloc.s 4
		IL_037e: ldloc.s 4
		IL_0380: ldstr "Modo1"
		IL_0385: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_038a: brtrue.s IL_039c

		IL_038c: ldloc.s 4
		IL_038e: ldstr "Modo2"
		IL_0393: call bool [mscorlib]System.String::op_Equality(string, string)
		IL_0398: brtrue.s IL_03ab

		IL_039a: br.s IL_03b8

		IL_039c: ldarg.0
		IL_039d: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo1atkHook
		IL_03a2: ldloc.s 7
		IL_03a4: callvirt instance void [System.Windows.Forms]System.Windows.Forms.RadioButton::set_Checked(bool)
		IL_03a9: br.s IL_03b8

		IL_03ab: ldarg.0
		IL_03ac: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo2atkKey
		IL_03b1: ldloc.s 7
		IL_03b3: callvirt instance void [System.Windows.Forms]System.Windows.Forms.RadioButton::set_Checked(bool)

		IL_03b8: ldloc.1
		IL_03b9: ldc.i4.1
		IL_03ba: add
		IL_03bb: stloc.1

		IL_03bc: ldloc.1
		IL_03bd: ldloc.0
		IL_03be: ldlen
		IL_03bf: conv.i4
		IL_03c0: blt IL_0021
	// end loop

	IL_03c5: ldarg.0
	IL_03c6: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo1atkHook
	IL_03cb: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.RadioButton::get_Checked()
	IL_03d0: brfalse.s IL_03eb

	IL_03d2: ldarg.0
	IL_03d3: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo2atkKey
	IL_03d8: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.RadioButton::get_Checked()
	IL_03dd: brfalse.s IL_03eb

	IL_03df: ldarg.0
	IL_03e0: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo2atkKey
	IL_03e5: ldc.i4.0
	IL_03e6: callvirt instance void [System.Windows.Forms]System.Windows.Forms.RadioButton::set_Checked(bool)

	IL_03eb: ret
} // end of method Form1::CarregarTeclas
