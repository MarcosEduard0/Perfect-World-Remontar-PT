// IL code: Bot onmyown
.method private hidebysig 
	instance void SalvarTeclas () cil managed 
{
	// Method begins at RVA 0xd784
	// Header size: 12
	// Code size: 451 (0x1c3)
	.maxstack 3
	.locals init (
		[0] class [mscorlib]System.IO.StreamWriter
	)

	IL_0000: ldstr "Hotkey.ini"
	IL_0005: newobj instance void [mscorlib]System.IO.StreamWriter::.ctor(string)
	IL_000a: stloc.0
	.try
	{
		IL_000b: ldloc.0
		IL_000c: ldstr "BuffarPT="
		IL_0011: ldarg.0
		IL_0012: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::bufar
		IL_0017: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_001d: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0022: call string [mscorlib]System.String::Concat(string, string)
		IL_0027: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_002c: ldloc.0
		IL_002d: ldstr "Meditar="
		IL_0032: ldarg.0
		IL_0033: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::meditarr
		IL_0038: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_003e: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0043: call string [mscorlib]System.String::Concat(string, string)
		IL_0048: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_004d: ldloc.0
		IL_004e: ldstr "Atacar="
		IL_0053: ldarg.0
		IL_0054: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::atacar
		IL_0059: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_005f: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0064: call string [mscorlib]System.String::Concat(string, string)
		IL_0069: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_006e: ldloc.0
		IL_006f: ldstr "PegarItems="
		IL_0074: ldarg.0
		IL_0075: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::pegaritems
		IL_007a: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0080: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0085: call string [mscorlib]System.String::Concat(string, string)
		IL_008a: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_008f: ldloc.0
		IL_0090: ldstr "MontarPT="
		IL_0095: ldarg.0
		IL_0096: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::hotkeymontarpt
		IL_009b: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_00a1: callvirt instance string [mscorlib]System.Object::ToString()
		IL_00a6: call string [mscorlib]System.String::Concat(string, string)
		IL_00ab: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_00b0: ldloc.0
		IL_00b1: ldstr "SkillDaimon="
		IL_00b6: ldarg.0
		IL_00b7: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::skilldaimon
		IL_00bc: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_00c2: callvirt instance string [mscorlib]System.Object::ToString()
		IL_00c7: call string [mscorlib]System.String::Concat(string, string)
		IL_00cc: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_00d1: ldloc.0
		IL_00d2: ldstr "Teleportar="
		IL_00d7: ldarg.0
		IL_00d8: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::teleportar
		IL_00dd: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_00e3: callvirt instance string [mscorlib]System.Object::ToString()
		IL_00e8: call string [mscorlib]System.String::Concat(string, string)
		IL_00ed: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_00f2: ldloc.0
		IL_00f3: ldstr "Auto Cultivo="
		IL_00f8: ldarg.0
		IL_00f9: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::autof12
		IL_00fe: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0104: callvirt instance string [mscorlib]System.Object::ToString()
		IL_0109: call string [mscorlib]System.String::Concat(string, string)
		IL_010e: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_0113: ldloc.0
		IL_0114: ldstr "SeguirParar="
		IL_0119: ldarg.0
		IL_011a: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::seguir
		IL_011f: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0125: callvirt instance string [mscorlib]System.Object::ToString()
		IL_012a: call string [mscorlib]System.String::Concat(string, string)
		IL_012f: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_0134: ldloc.0
		IL_0135: ldstr "RemontarGrupo="
		IL_013a: ldarg.0
		IL_013b: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::remontarpt
		IL_0140: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_0146: callvirt instance string [mscorlib]System.Object::ToString()
		IL_014b: call string [mscorlib]System.String::Concat(string, string)
		IL_0150: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_0155: ldloc.0
		IL_0156: ldstr "Modo1={0}"
		IL_015b: ldarg.0
		IL_015c: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo1atkHook
		IL_0161: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.RadioButton::get_Checked()
		IL_0166: box [mscorlib]System.Boolean
		IL_016b: call string [mscorlib]System.String::Format(string, object)
		IL_0170: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_0175: ldloc.0
		IL_0176: ldstr "Modo2={0}"
		IL_017b: ldarg.0
		IL_017c: ldfld class [System.Windows.Forms]System.Windows.Forms.RadioButton Auto_Target.Form1::rbmodo2atkKey
		IL_0181: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.RadioButton::get_Checked()
		IL_0186: box [mscorlib]System.Boolean
		IL_018b: call string [mscorlib]System.String::Format(string, object)
		IL_0190: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_0195: ldloc.0
		IL_0196: ldstr "Accressep="
		IL_019b: ldarg.0
		IL_019c: ldflda valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::ressucitar
		IL_01a1: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
		IL_01a7: callvirt instance string [mscorlib]System.Object::ToString()
		IL_01ac: call string [mscorlib]System.String::Concat(string, string)
		IL_01b1: callvirt instance void [mscorlib]System.IO.TextWriter::WriteLine(string)
		IL_01b6: leave.s IL_01c2
	} // end .try
	finally
	{
		IL_01b8: ldloc.0
		IL_01b9: brfalse.s IL_01c1

		IL_01bb: ldloc.0
		IL_01bc: callvirt instance void [mscorlib]System.IDisposable::Dispose()

		IL_01c1: endfinally
	} // end handler

	IL_01c2: ret
} // end of method Form1::SalvarTeclas
