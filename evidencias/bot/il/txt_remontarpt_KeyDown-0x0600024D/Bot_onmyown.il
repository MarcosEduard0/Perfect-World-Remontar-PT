// IL code: Bot onmyown
.method private hidebysig 
	instance void txt_remontarpt_KeyDown (
		object sender,
		class [System.Windows.Forms]System.Windows.Forms.KeyEventArgs e
	) cil managed 
{
	// Method begins at RVA 0xeb94
	// Header size: 12
	// Code size: 59 (0x3b)
	.maxstack 3
	.locals init (
		[0] valuetype [System.Windows.Forms]System.Windows.Forms.Keys
	)

	IL_0000: ldarg.0
	IL_0001: ldarg.2
	IL_0002: callvirt instance valuetype [System.Windows.Forms]System.Windows.Forms.Keys [System.Windows.Forms]System.Windows.Forms.KeyEventArgs::get_KeyCode()
	IL_0007: stfld valuetype [System.Windows.Forms]System.Windows.Forms.Keys Auto_Target.Form1::remontarpt
	IL_000c: ldarg.0
	IL_000d: ldfld class [System.Windows.Forms]System.Windows.Forms.TextBox Auto_Target.Form1::txt_remontarpt
	IL_0012: ldarg.2
	IL_0013: callvirt instance valuetype [System.Windows.Forms]System.Windows.Forms.Keys [System.Windows.Forms]System.Windows.Forms.KeyEventArgs::get_KeyCode()
	IL_0018: stloc.0
	IL_0019: ldloca.s 0
	IL_001b: constrained. [System.Windows.Forms]System.Windows.Forms.Keys
	IL_0021: callvirt instance string [mscorlib]System.Object::ToString()
	IL_0026: dup
	IL_0027: brtrue.s IL_002f

	IL_0029: pop
	IL_002a: ldstr ""

	IL_002f: callvirt instance void [System.Windows.Forms]System.Windows.Forms.Control::set_Text(string)
	IL_0034: ldarg.0
	IL_0035: call instance void Auto_Target.Form1::SalvarTeclas()
	IL_003a: ret
} // end of method Form1::txt_remontarpt_KeyDown
