// IL code: Bot onmyown
.method family hidebysig virtual 
	instance void WndProc (
		valuetype [System.Windows.Forms]System.Windows.Forms.Message& ma
	) cil managed 
{
	// Method begins at RVA 0x91dc
	// Header size: 12
	// Code size: 1389 (0x56d)
	.maxstack 5
	.locals init (
		[0] class JogadorUI,
		[1] class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>,
		[2] native int,
		[3] int32,
		[4] int32,
		[5] valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>,
		[6] class JogadorUI,
		[7] class JogadorUI,
		[8] class JogadorUI,
		[9] class JogadorUI,
		[10] class JogadorUI,
		[11] class JogadorUI
	)

	IL_0000: ldarg.1
	IL_0001: call instance int32 [System.Windows.Forms]System.Windows.Forms.Message::get_Msg()
	IL_0006: ldc.i4 786
	IL_000b: bne.un IL_0565

	IL_0010: ldarg.1
	IL_0011: call instance native int [System.Windows.Forms]System.Windows.Forms.Message::get_WParam()
	IL_0016: stloc.2
	IL_0017: ldloca.s 2
	IL_0019: call instance int32 [mscorlib]System.IntPtr::ToInt32()
	IL_001e: ldarg.0
	IL_001f: ldfld class [mscorlib]System.Collections.Generic.List`1<class JogadorUI> Auto_Target.Form1::jogadores
	IL_0024: ldsfld class [mscorlib]System.Func`2<class JogadorUI, bool> Auto_Target.Form1/'<>c'::'<>9__160_0'
	IL_0029: dup
	IL_002a: brtrue.s IL_0043

	IL_002c: pop
	IL_002d: ldsfld class Auto_Target.Form1/'<>c' Auto_Target.Form1/'<>c'::'<>9'
	IL_0032: ldftn instance bool Auto_Target.Form1/'<>c'::'<WndProc>b__160_0'(class JogadorUI)
	IL_0038: newobj instance void class [mscorlib]System.Func`2<class JogadorUI, bool>::.ctor(object, native int)
	IL_003d: dup
	IL_003e: stsfld class [mscorlib]System.Func`2<class JogadorUI, bool> Auto_Target.Form1/'<>c'::'<>9__160_0'

	IL_0043: call !!0 [System.Core]System.Linq.Enumerable::FirstOrDefault<class JogadorUI>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>, class [mscorlib]System.Func`2<!!0, bool>)
	IL_0048: stloc.0
	IL_0049: ldarg.0
	IL_004a: ldfld class [mscorlib]System.Collections.Generic.List`1<class JogadorUI> Auto_Target.Form1::jogadores
	IL_004f: ldsfld class [mscorlib]System.Func`2<class JogadorUI, bool> Auto_Target.Form1/'<>c'::'<>9__160_1'
	IL_0054: dup
	IL_0055: brtrue.s IL_006e

	IL_0057: pop
	IL_0058: ldsfld class Auto_Target.Form1/'<>c' Auto_Target.Form1/'<>c'::'<>9'
	IL_005d: ldftn instance bool Auto_Target.Form1/'<>c'::'<WndProc>b__160_1'(class JogadorUI)
	IL_0063: newobj instance void class [mscorlib]System.Func`2<class JogadorUI, bool>::.ctor(object, native int)
	IL_0068: dup
	IL_0069: stsfld class [mscorlib]System.Func`2<class JogadorUI, bool> Auto_Target.Form1/'<>c'::'<>9__160_1'

	IL_006e: call class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0> [System.Core]System.Linq.Enumerable::Where<class JogadorUI>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>, class [mscorlib]System.Func`2<!!0, bool>)
	IL_0073: call class [mscorlib]System.Collections.Generic.List`1<!!0> [System.Core]System.Linq.Enumerable::ToList<class JogadorUI>(class [mscorlib]System.Collections.Generic.IEnumerable`1<!!0>)
	IL_0078: stloc.1
	IL_0079: stloc.3
	IL_007a: ldloc.3
	IL_007b: ldc.i4.1
	IL_007c: sub
	IL_007d: switch (IL_0565, IL_00cf, IL_0185, IL_0275, IL_0565, IL_034d, IL_0565, IL_0380, IL_0380, IL_0565, IL_0565, IL_049a, IL_03d8, IL_0467)

	IL_00ba: br IL_049a

	IL_00bf: ldloc.3
	IL_00c0: ldc.i4 777
	IL_00c5: beq IL_0501

	IL_00ca: br IL_0565

	IL_00cf: ldarg.0
	IL_00d0: ldstr "APERTOU BUFF"
	IL_00d5: call instance void Auto_Target.Form1::LogTeste(string)
	IL_00da: ldloc.0
	IL_00db: brfalse.s IL_011f

	IL_00dd: ldloc.0
	IL_00de: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_00e3: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_00e8: brfalse.s IL_011f

	IL_00ea: ldarg.0
	IL_00eb: ldstr "PRINCIPAL: "
	IL_00f0: ldloc.0
	IL_00f1: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_00f6: ldfld class [System]System.Diagnostics.Process Read_Write_ProcessMemory.Memoria64::Proc
	IL_00fb: callvirt instance int32 [System]System.Diagnostics.Process::get_Id()
	IL_0100: stloc.s 4
	IL_0102: ldloca.s 4
	IL_0104: call instance string [mscorlib]System.Int32::ToString()
	IL_0109: call string [mscorlib]System.String::Concat(string, string)
	IL_010e: call instance void Auto_Target.Form1::LogTeste(string)
	IL_0113: ldarg.0
	IL_0114: ldloc.0
	IL_0115: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_011a: call instance void Auto_Target.Form1::buffarPTm(class Read_Write_ProcessMemory.Memoria64)

	IL_011f: ldloc.1
	IL_0120: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_0125: stloc.s 5
	.try
	{
		IL_0127: br.s IL_0169
		// loop start (head: IL_0169)
			IL_0129: ldloca.s 5
			IL_012b: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_0130: stloc.s 6
			IL_0132: ldarg.0
			IL_0133: ldstr "SECUNDARIO: "
			IL_0138: ldloc.s 6
			IL_013a: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_013f: ldfld class [System]System.Diagnostics.Process Read_Write_ProcessMemory.Memoria64::Proc
			IL_0144: callvirt instance int32 [System]System.Diagnostics.Process::get_Id()
			IL_0149: stloc.s 4
			IL_014b: ldloca.s 4
			IL_014d: call instance string [mscorlib]System.Int32::ToString()
			IL_0152: call string [mscorlib]System.String::Concat(string, string)
			IL_0157: call instance void Auto_Target.Form1::LogTeste(string)
			IL_015c: ldarg.0
			IL_015d: ldloc.s 6
			IL_015f: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_0164: call instance void Auto_Target.Form1::buffarPT(class Read_Write_ProcessMemory.Memoria64)

			IL_0169: ldloca.s 5
			IL_016b: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_0170: brtrue.s IL_0129
		// end loop

		IL_0172: leave IL_0565
	} // end .try
	finally
	{
		IL_0177: ldloca.s 5
		IL_0179: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_017f: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_0184: endfinally
	} // end handler

	IL_0185: ldarg.0
	IL_0186: ldarg.0
	IL_0187: ldfld bool Auto_Target.Form1::atacarr
	IL_018c: ldc.i4.0
	IL_018d: ceq
	IL_018f: stfld bool Auto_Target.Form1::atacarr
	IL_0194: ldarg.0
	IL_0195: ldfld bool Auto_Target.Form1::atacarr
	IL_019a: brfalse.s IL_020e

	IL_019c: ldarg.0
	IL_019d: ldarg.0
	IL_019e: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_01a3: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_01a8: brtrue.s IL_01b2

	IL_01aa: ldarg.0
	IL_01ab: ldfld bool Auto_Target.Form1::seguindo
	IL_01b0: br.s IL_01b3

	IL_01b2: ldc.i4.1

	IL_01b3: stfld bool Auto_Target.Form1::voltarSeguirDepoisAtaque
	IL_01b8: ldarg.0
	IL_01b9: call instance void Auto_Target.Form1::PararSeguirLoop()
	IL_01be: ldarg.0
	IL_01bf: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_01c4: ldc.i4.0
	IL_01c5: callvirt instance void [System.Windows.Forms]System.Windows.Forms.CheckBox::set_Checked(bool)
	IL_01ca: ldarg.0
	IL_01cb: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_01d0: dup
	IL_01d1: brtrue.s IL_01d6

	IL_01d3: pop
	IL_01d4: br.s IL_01db

	IL_01d6: call instance void [mscorlib]System.Threading.CancellationTokenSource::Cancel()

	IL_01db: ldarg.0
	IL_01dc: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_01e1: dup
	IL_01e2: brtrue.s IL_01e7

	IL_01e4: pop
	IL_01e5: br.s IL_01ec

	IL_01e7: call instance void [mscorlib]System.Threading.CancellationTokenSource::Dispose()

	IL_01ec: ldarg.0
	IL_01ed: newobj instance void [mscorlib]System.Threading.CancellationTokenSource::.ctor()
	IL_01f2: stfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_01f7: ldarg.0
	IL_01f8: ldftn instance void Auto_Target.Form1::'<WndProc>b__160_2'()
	IL_01fe: newobj instance void [mscorlib]System.Action::.ctor(object, native int)
	IL_0203: call class [mscorlib]System.Threading.Tasks.Task [mscorlib]System.Threading.Tasks.Task::Run(class [mscorlib]System.Action)
	IL_0208: pop
	IL_0209: br IL_0565

	IL_020e: ldarg.0
	IL_020f: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_0214: dup
	IL_0215: brtrue.s IL_021a

	IL_0217: pop
	IL_0218: br.s IL_021f

	IL_021a: call instance void [mscorlib]System.Threading.CancellationTokenSource::Cancel()

	IL_021f: ldarg.0
	IL_0220: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_0225: dup
	IL_0226: brtrue.s IL_022b

	IL_0228: pop
	IL_0229: br.s IL_0230

	IL_022b: call instance void [mscorlib]System.Threading.CancellationTokenSource::Dispose()

	IL_0230: ldarg.0
	IL_0231: ldnull
	IL_0232: stfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_0237: ldarg.0
	IL_0238: ldfld bool Auto_Target.Form1::voltarSeguirDepoisAtaque
	IL_023d: brfalse.s IL_0269

	IL_023f: ldloc.0
	IL_0240: brfalse.s IL_0269

	IL_0242: ldloc.0
	IL_0243: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_0248: brfalse.s IL_0269

	IL_024a: ldarg.0
	IL_024b: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_0250: ldc.i4.1
	IL_0251: callvirt instance void [System.Windows.Forms]System.Windows.Forms.CheckBox::set_Checked(bool)
	IL_0256: ldarg.0
	IL_0257: ldc.i4.1
	IL_0258: stfld bool Auto_Target.Form1::seguindo
	IL_025d: ldarg.0
	IL_025e: ldloc.0
	IL_025f: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_0264: call instance void Auto_Target.Form1::IniciarSeguirLoop(class Read_Write_ProcessMemory.Memoria64)

	IL_0269: ldarg.0
	IL_026a: ldc.i4.0
	IL_026b: stfld bool Auto_Target.Form1::voltarSeguirDepoisAtaque
	IL_0270: br IL_0565

	IL_0275: ldarg.0
	IL_0276: ldarg.0
	IL_0277: ldfld bool Auto_Target.Form1::acultivo
	IL_027c: ldc.i4.0
	IL_027d: ceq
	IL_027f: stfld bool Auto_Target.Form1::acultivo
	IL_0284: ldarg.0
	IL_0285: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cb_autotg
	IL_028a: ldarg.0
	IL_028b: ldfld bool Auto_Target.Form1::acultivo
	IL_0290: callvirt instance void [System.Windows.Forms]System.Windows.Forms.CheckBox::set_Checked(bool)
	IL_0295: ldloc.0
	IL_0296: brfalse.s IL_02b1

	IL_0298: ldloc.0
	IL_0299: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_029e: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_02a3: brfalse.s IL_02b1

	IL_02a5: ldarg.0
	IL_02a6: ldloc.0
	IL_02a7: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_02ac: call instance void Auto_Target.Form1::autoF12m(class Read_Write_ProcessMemory.Memoria64)

	IL_02b1: ldloc.1
	IL_02b2: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_02b7: stloc.s 5
	.try
	{
		IL_02b9: br.s IL_02d1
		// loop start (head: IL_02d1)
			IL_02bb: ldloca.s 5
			IL_02bd: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_02c2: stloc.s 7
			IL_02c4: ldarg.0
			IL_02c5: ldloc.s 7
			IL_02c7: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_02cc: call instance void Auto_Target.Form1::autoF12sec(class Read_Write_ProcessMemory.Memoria64)

			IL_02d1: ldloca.s 5
			IL_02d3: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_02d8: brtrue.s IL_02bb
		// end loop

		IL_02da: leave.s IL_02ea
	} // end .try
	finally
	{
		IL_02dc: ldloca.s 5
		IL_02de: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_02e4: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_02e9: endfinally
	} // end handler

	IL_02ea: ldarg.0
	IL_02eb: ldfld bool Auto_Target.Form1::acultivo
	IL_02f0: brtrue IL_0565

	IL_02f5: ldloc.0
	IL_02f6: brfalse IL_0565

	IL_02fb: ldloc.0
	IL_02fc: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_0301: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_0306: brfalse IL_0565

	IL_030b: ldloc.1
	IL_030c: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_0311: stloc.s 5
	.try
	{
		IL_0313: br.s IL_0331
		// loop start (head: IL_0331)
			IL_0315: ldloca.s 5
			IL_0317: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_031c: stloc.s 8
			IL_031e: ldarg.0
			IL_031f: ldloc.s 8
			IL_0321: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_0326: ldloc.0
			IL_0327: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_032c: call instance void Auto_Target.Form1::SeguirF(class Read_Write_ProcessMemory.Memoria64, class Read_Write_ProcessMemory.Memoria64)

			IL_0331: ldloca.s 5
			IL_0333: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_0338: brtrue.s IL_0315
		// end loop

		IL_033a: leave IL_0565
	} // end .try
	finally
	{
		IL_033f: ldloca.s 5
		IL_0341: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_0347: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_034c: endfinally
	} // end handler

	IL_034d: ldloc.0
	IL_034e: brfalse IL_0565

	IL_0353: ldloc.0
	IL_0354: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_0359: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_035e: brfalse IL_0565

	IL_0363: ldarg.0
	IL_0364: ldloc.0
	IL_0365: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_036a: ldloc.0
	IL_036b: ldfld class PerfectWorld.PacketSender JogadorUI::Packet
	IL_0370: ldarg.0
	IL_0371: ldfld class [mscorlib]System.Collections.Generic.List`1<class JogadorUI> Auto_Target.Form1::jogadores
	IL_0376: call instance void Auto_Target.Form1::MontarPT(class Read_Write_ProcessMemory.Memoria64, class PerfectWorld.PacketSender, class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>)
	IL_037b: br IL_0565

	IL_0380: ldloc.0
	IL_0381: brfalse.s IL_039c

	IL_0383: ldloc.0
	IL_0384: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_0389: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_038e: brfalse.s IL_039c

	IL_0390: ldarg.0
	IL_0391: ldloc.0
	IL_0392: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_0397: call instance void Auto_Target.Form1::buffarPTm(class Read_Write_ProcessMemory.Memoria64)

	IL_039c: ldloc.1
	IL_039d: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_03a2: stloc.s 5
	.try
	{
		IL_03a4: br.s IL_03bc
		// loop start (head: IL_03bc)
			IL_03a6: ldloca.s 5
			IL_03a8: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_03ad: stloc.s 9
			IL_03af: ldarg.0
			IL_03b0: ldloc.s 9
			IL_03b2: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_03b7: call instance void Auto_Target.Form1::buffarPT(class Read_Write_ProcessMemory.Memoria64)

			IL_03bc: ldloca.s 5
			IL_03be: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_03c3: brtrue.s IL_03a6
		// end loop

		IL_03c5: leave IL_0565
	} // end .try
	finally
	{
		IL_03ca: ldloca.s 5
		IL_03cc: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_03d2: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_03d7: endfinally
	} // end handler

	IL_03d8: ldloc.0
	IL_03d9: brfalse IL_0565

	IL_03de: ldloc.0
	IL_03df: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_03e4: brfalse IL_0565

	IL_03e9: ldarg.0
	IL_03ea: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_03ef: ldarg.0
	IL_03f0: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_03f5: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_03fa: ldc.i4.0
	IL_03fb: ceq
	IL_03fd: callvirt instance void [System.Windows.Forms]System.Windows.Forms.CheckBox::set_Checked(bool)
	IL_0402: ldarg.0
	IL_0403: ldarg.0
	IL_0404: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cbstartstop
	IL_0409: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_040e: stfld bool Auto_Target.Form1::seguindo
	IL_0413: ldarg.0
	IL_0414: ldfld bool Auto_Target.Form1::seguindo
	IL_0419: brfalse.s IL_045c

	IL_041b: ldarg.0
	IL_041c: ldc.i4.0
	IL_041d: stfld bool Auto_Target.Form1::atacarr
	IL_0422: ldarg.0
	IL_0423: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_0428: dup
	IL_0429: brtrue.s IL_042e

	IL_042b: pop
	IL_042c: br.s IL_0433

	IL_042e: call instance void [mscorlib]System.Threading.CancellationTokenSource::Cancel()

	IL_0433: ldarg.0
	IL_0434: ldfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_0439: dup
	IL_043a: brtrue.s IL_043f

	IL_043c: pop
	IL_043d: br.s IL_0444

	IL_043f: call instance void [mscorlib]System.Threading.CancellationTokenSource::Dispose()

	IL_0444: ldarg.0
	IL_0445: ldnull
	IL_0446: stfld class [mscorlib]System.Threading.CancellationTokenSource Auto_Target.Form1::cts
	IL_044b: ldarg.0
	IL_044c: ldloc.0
	IL_044d: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_0452: call instance void Auto_Target.Form1::IniciarSeguirLoop(class Read_Write_ProcessMemory.Memoria64)
	IL_0457: br IL_0565

	IL_045c: ldarg.0
	IL_045d: call instance void Auto_Target.Form1::PararSeguirLoop()
	IL_0462: br IL_0565

	IL_0467: ldloc.0
	IL_0468: brfalse IL_0565

	IL_046d: ldloc.0
	IL_046e: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_0473: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_0478: brfalse IL_0565

	IL_047d: ldarg.0
	IL_047e: ldloc.0
	IL_047f: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_0484: ldloc.0
	IL_0485: ldfld class PerfectWorld.PacketSender JogadorUI::Packet
	IL_048a: ldloc.0
	IL_048b: ldfld class Flay_Haker.ArrayInventory JogadorUI::inv
	IL_0490: call instance void Auto_Target.Form1::remontarPT(class Read_Write_ProcessMemory.Memoria64, class PerfectWorld.PacketSender, class Flay_Haker.ArrayInventory)
	IL_0495: br IL_0565

	IL_049a: ldloc.3
	IL_049b: ldc.i4.s 15
	IL_049d: blt IL_00bf

	IL_04a2: ldloc.3
	IL_04a3: ldc.i4.s 20
	IL_04a5: bgt IL_00bf

	IL_04aa: ldloc.0
	IL_04ab: brfalse.s IL_04c7

	IL_04ad: ldloc.0
	IL_04ae: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox JogadorUI::CheckSecundario
	IL_04b3: callvirt instance bool [System.Windows.Forms]System.Windows.Forms.CheckBox::get_Checked()
	IL_04b8: brfalse.s IL_04c7

	IL_04ba: ldarg.0
	IL_04bb: ldloc.0
	IL_04bc: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_04c1: ldloc.3
	IL_04c2: call instance void Auto_Target.Form1::TeclaAtalho(class Read_Write_ProcessMemory.Memoria64, int32)

	IL_04c7: ldloc.1
	IL_04c8: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_04cd: stloc.s 5
	.try
	{
		IL_04cf: br.s IL_04e8
		// loop start (head: IL_04e8)
			IL_04d1: ldloca.s 5
			IL_04d3: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_04d8: stloc.s 10
			IL_04da: ldarg.0
			IL_04db: ldloc.s 10
			IL_04dd: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_04e2: ldloc.3
			IL_04e3: call instance void Auto_Target.Form1::TeclaAtalho(class Read_Write_ProcessMemory.Memoria64, int32)

			IL_04e8: ldloca.s 5
			IL_04ea: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_04ef: brtrue.s IL_04d1
		// end loop

		IL_04f1: leave.s IL_0565
	} // end .try
	finally
	{
		IL_04f3: ldloca.s 5
		IL_04f5: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_04fb: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_0500: endfinally
	} // end handler

	IL_0501: ldloc.0
	IL_0502: brfalse.s IL_051d

	IL_0504: ldarg.0
	IL_0505: ldloc.0
	IL_0506: ldloc.0
	IL_0507: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
	IL_050c: ldloc.0
	IL_050d: ldfld class PerfectWorld.PacketSender JogadorUI::Packet
	IL_0512: ldarg.0
	IL_0513: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cb_resscomep
	IL_0518: call instance void Auto_Target.Form1::Ressuscitar(class JogadorUI, class Read_Write_ProcessMemory.Memoria64, class PerfectWorld.PacketSender, class [System.Windows.Forms]System.Windows.Forms.CheckBox)

	IL_051d: ldloc.1
	IL_051e: callvirt instance valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<!0> class [mscorlib]System.Collections.Generic.List`1<class JogadorUI>::GetEnumerator()
	IL_0523: stloc.s 5
	.try
	{
		IL_0525: br.s IL_054c
		// loop start (head: IL_054c)
			IL_0527: ldloca.s 5
			IL_0529: call instance !0 valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::get_Current()
			IL_052e: stloc.s 11
			IL_0530: ldarg.0
			IL_0531: ldloc.s 11
			IL_0533: ldloc.s 11
			IL_0535: ldfld class Read_Write_ProcessMemory.Memoria64 JogadorUI::Memoria
			IL_053a: ldloc.s 11
			IL_053c: ldfld class PerfectWorld.PacketSender JogadorUI::Packet
			IL_0541: ldarg.0
			IL_0542: ldfld class [System.Windows.Forms]System.Windows.Forms.CheckBox Auto_Target.Form1::cb_resscomep
			IL_0547: call instance void Auto_Target.Form1::Ressuscitar(class JogadorUI, class Read_Write_ProcessMemory.Memoria64, class PerfectWorld.PacketSender, class [System.Windows.Forms]System.Windows.Forms.CheckBox)

			IL_054c: ldloca.s 5
			IL_054e: call instance bool valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>::MoveNext()
			IL_0553: brtrue.s IL_0527
		// end loop

		IL_0555: leave.s IL_0565
	} // end .try
	finally
	{
		IL_0557: ldloca.s 5
		IL_0559: constrained. valuetype [mscorlib]System.Collections.Generic.List`1/Enumerator<class JogadorUI>
		IL_055f: callvirt instance void [mscorlib]System.IDisposable::Dispose()
		IL_0564: endfinally
	} // end handler

	IL_0565: ldarg.0
	IL_0566: ldarg.1
	IL_0567: call instance void [System.Windows.Forms]System.Windows.Forms.Form::WndProc(valuetype [System.Windows.Forms]System.Windows.Forms.Message&)
	IL_056c: ret
} // end of method Form1::WndProc
