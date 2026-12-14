using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Auto_Target.Properties;
using Flay_Haker;
using PW;
using PerfectWorld;
using Pet_Auto_MS;
using Read_Write_ProcessMemory;

namespace Auto_Target;

public class Form1 : Form
{
	private struct MODULEENTRY32
	{
		public uint dwSize;

		public uint th32ModuleID;

		public uint th32ProcessID;

		public uint GlblcntUsage;

		public uint ProccntUsage;

		public IntPtr modBaseAddr;

		public uint modBaseSize;

		public IntPtr hModule;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
		public string szModule;

		[MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
		public string szExePath;
	}

	private struct LUID
	{
		public uint LowPart;

		public int HighPart;
	}

	private struct TOKEN_PRIVILEGES
	{
		public uint PrivilegeCount;

		public LUID Luid;

		public uint Attributes;
	}

	private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

	public static class MouseTeleporteHandler
	{
		public static Action OnMouseTeleport;
	}

	public struct Rect
	{
		public int Left { get; set; }

		public int Top { get; set; }

		public int Right { get; set; }

		public int Bottom { get; set; }
	}

	public static class DebuggerCheatStyle
	{
		public struct CONTEXT64
		{
			public ulong P1Home;

			public ulong P2Home;

			public ulong P3Home;

			public ulong P4Home;

			public ulong P5Home;

			public ulong P6Home;

			public uint ContextFlags;

			public uint MxCsr;

			public ushort SegCs;

			public ushort SegDs;

			public ushort SegEs;

			public ushort SegFs;

			public ushort SegGs;

			public ushort SegSs;

			public uint EFlags;

			public ulong Dr0;

			public ulong Dr1;

			public ulong Dr2;

			public ulong Dr3;

			public ulong Dr6;

			public ulong Dr7;

			public ulong Rax;

			public ulong Rcx;

			public ulong Rdx;

			public ulong Rbx;

			public ulong Rsp;

			public ulong Rbp;

			public ulong Rsi;

			public ulong Rdi;

			public ulong R8;

			public ulong R9;

			public ulong R10;

			public ulong R11;

			public ulong R12;

			public ulong R13;

			public ulong R14;

			public ulong R15;

			public ulong Rip;
		}

		public struct DEBUG_EVENT
		{
			public uint dwDebugEventCode;

			public uint dwProcessId;

			public uint dwThreadId;

			public DEBUG_EVENT_UNION u;
		}

		[StructLayout(LayoutKind.Explicit)]
		public struct DEBUG_EVENT_UNION
		{
			[FieldOffset(0)]
			public EXCEPTION_DEBUG_INFO Exception;
		}

		public struct EXCEPTION_DEBUG_INFO
		{
			public EXCEPTION_RECORD ExceptionRecord;

			public uint dwFirstChance;
		}

		public struct EXCEPTION_RECORD
		{
			public uint ExceptionCode;

			public uint ExceptionFlags;

			public IntPtr ExceptionRecord;

			public IntPtr ExceptionAddress;

			public uint NumberParameters;

			[MarshalAs(UnmanagedType.ByValArray, SizeConst = 15)]
			public UIntPtr[] ExceptionInformation;
		}

		[DllImport("kernel32.dll")]
		public static extern bool DebugActiveProcess(int dwProcessId);

		[DllImport("kernel32.dll")]
		public static extern bool DebugActiveProcessStop(int dwProcessId);

		[DllImport("kernel32.dll")]
		public static extern bool WaitForDebugEvent(out DEBUG_EVENT lpDebugEvent, int dwMilliseconds);

		[DllImport("kernel32.dll")]
		public static extern bool ContinueDebugEvent(int dwProcessId, int dwThreadId, uint dwContinueStatus);

		[DllImport("kernel32.dll")]
		public static extern IntPtr OpenThread(uint dwDesiredAccess, bool bInheritHandle, uint dwThreadId);

		[DllImport("kernel32.dll")]
		public static extern bool GetThreadContext(IntPtr hThread, ref CONTEXT64 lpContext);

		[DllImport("kernel32.dll")]
		public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

		[DllImport("kernel32.dll")]
		public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int nSize, out int lpNumberOfBytesWritten);

		[DllImport("kernel32.dll")]
		public static extern bool SetThreadContext(IntPtr hThread, ref CONTEXT64 lpContext);

		[DllImport("kernel32.dll")]
		public static extern bool FlushInstructionCache(IntPtr hProcess, IntPtr lpBaseAddress, uint dwSize);
	}

	private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

	public class QustID
	{
		public int ADR;

		public int QuetsID;
	}

	private const int PIPE_MAX_PACKET_SIZE = 8192;

	private volatile bool pipeMainRunning;

	private Thread pipeMainThread;

	private readonly object pipeLock = new object();

	private readonly Dictionary<int, NamedPipeClientStream> pipesSecundarios = new Dictionary<int, NamedPipeClientStream>();

	private const uint PROCESS_CREATE_THREAD = 2u;

	private const uint SYNCHRONIZE = 1048576u;

	private const uint MEM_COMMIT = 4096u;

	private const uint MEM_RESERVE = 8192u;

	private const uint MEM_RELEASE = 32768u;

	private const uint PAGE_READWRITE = 4u;

	private const uint WAIT_OBJECT_0 = 0u;

	private ClientWindow c1;

	private ClientWindow c2;

	private ClientWindow c3;

	private ClientWindow c4;

	private ClientWindow c5;

	private ClientWindow c6;

	private ClientWindow c7;

	private ClientWindow c8;

	private ClientWindow c9;

	private ClientWindow c10;

	private PacketSender packet1;

	private PacketSender packet2;

	private PacketSender packet3;

	private PacketSender packet4;

	private PacketSender packet5;

	private PacketSender packet6;

	private PacketSender packet7;

	private PacketSender packet8;

	private PacketSender packet9;

	private PacketSender packet10;

	private Memoria mam1;

	private Memoria mam2;

	private Memoria mam3;

	private Memoria mam4;

	private Memoria mam5;

	private Memoria mam6;

	private Memoria mam7;

	private Memoria mam8;

	private Memoria mam9;

	private Memoria mam10;

	private Memoria64 m;

	private Memoria64 m1;

	private Memoria64 m2;

	private Memoria64 m3;

	private Memoria64 m4;

	private Memoria64 m5;

	private Memoria64 m6;

	private Memoria64 m7;

	private Memoria64 m8;

	private Memoria64 m9;

	private Memoria64 m10;

	private Task t;

	private ArrayInventory invetoryarray;

	private ArrayInventory invetoryarray1;

	private ArrayInventory invetoryarray2;

	private ArrayInventory invetoryarray3;

	private ArrayInventory invetoryarray4;

	private ArrayInventory invetoryarray5;

	private ArrayInventory invetoryarray6;

	private ArrayInventory invetoryarray7;

	private ArrayInventory invetoryarray8;

	private ArrayInventory invetoryarray9;

	private ArrayInventory invetoryarray10;

	private bool check;

	private EncotrarProcesso encotrarProcesso;

	private Memoria mam;

	private PacketSender packet;

	private PlayerList listplayer;

	private Keys keySendGroup;

	private Keys keyExpulsar;

	private Keys keyMakeDundeonAlone;

	private IntPtr ptr;

	private Task t2;

	private Task t5;

	private Task t3;

	private Task t4;

	private AutoPather ap;

	private MemoryManager MemoryMan;

	private Keys keys;

	private ArrayInventory lv;

	private const uint PROCESS_VM_OPERATION = 8u;

	private const uint PROCESS_VM_WRITE = 32u;

	private const long SEND_PACKET_FUNCTION = 5383035168L;

	private const long REAL_BASE_ADDRESS = 5397284552L;

	private const uint TH32CS_SNAPMODULE = 8u;

	private const uint TH32CS_SNAPMODULE32 = 16u;

	private const uint PROCESS_QUERY_LIMITED_INFORMATION = 4096u;

	private const uint PAGE_EXECUTE_READWRITE = 64u;

	public bool ativartg = true;

	private Keys hotkeymontarpt;

	private Keys seguir;

	private Keys autof12;

	private Keys atacar;

	private Keys teleportar;

	private Keys meditarr;

	private Keys remontarpt;

	private Keys ressucitar;

	private Keys cavarcovil;

	private Keys bufar;

	private Keys skilldaimon;

	private Keys voo;

	private Keys pegaritems;

	private bool checkseg = true;

	private bool acultivo;

	private CancellationTokenSource ctsSeguir;

	private bool teclaAtalho;

	private DateTime ultimaTecla = DateTime.MinValue;

	private bool seguindo = true;

	private bool atacarr;

	private CancellationTokenSource cts;

	private bool voltarSeguirDepoisAtaque;

	private const int WH_KEYBOARD_LL = 13;

	private const int WM_KEYUP = 257;

	private const int VK_F1 = 112;

	private bool isF1Pressed;

	public bool attackativarcharsec1 = true;

	private List<JogadorUI> jogadores = new List<JogadorUI>();

	private JogadorUI jogadorPrincipal;

	private static readonly byte[] key = new byte[32]
	{
		67, 104, 97, 118, 101, 70, 105, 120, 97, 49,
		50, 51, 52, 53, 54, 55, 56, 57, 48, 49,
		50, 51, 52, 53, 54, 55, 56, 57, 48, 49,
		50, 51
	};

	private static readonly byte[] iv = new byte[16]
	{
		73, 110, 105, 116, 86, 101, 99, 116, 111, 114,
		49, 50, 51, 52, 53, 54
	};

	private int startTime = Environment.TickCount;

	public bool teleportbool = true;

	private const int WH_MOUSE_LL = 14;

	private const int WM_LBUTTONDOWN = 513;

	private const int WM_LBUTTONUP = 514;

	private static LowLevelMouseProc _proc = HookCallback;

	private static IntPtr _hookID = IntPtr.Zero;

	public static bool mouseClicked = false;

	private static Thread tpThread;

	private static bool tpThreadRunning = false;

	private readonly object _tpLock = new object();

	private static System.Windows.Forms.Timer mouseHoldTimer = new System.Windows.Forms.Timer();

	private static bool isMouseDown = false;

	private int ultimoTeleport = -1;

	private List<int> listaTPs = new List<int>();

	private List<ushort> teleportesPendentes = new List<ushort>();

	public bool movepathbool = true;

	public bool protectchar = true;

	public bool protectchar2 = true;

	private bool checkfollow;

	public bool botparadseguir = true;

	public bool pegarquestbool = true;

	public bool BotcheckSeguirSecs;

	private int verifyMortal;

	private Thread seguirThread;

	public bool isSeguirAtivo = true;

	private bool v;

	private bool v1;

	private bool v2;

	private static bool lastFlyState = false;

	private bool bucenga;

	public bool chcksec1 = true;

	public bool chcksec2 = true;

	public bool chcksec3 = true;

	public bool chcksec4 = true;

	public bool chcksec5 = true;

	public bool checkseguirsec1 = true;

	public bool checkseguirsec2 = true;

	public bool checkseguirsec3 = true;

	public bool checkseguirsec4 = true;

	public bool checkseguirsec5 = true;

	public bool checkflyer;

	private int MouseX = Control.MousePosition.X;

	private int MouseY = Control.MousePosition.Y;

	private IntPtr ptr1;

	private Process lolv;

	public bool chck = true;

	private bool nicolas = true;

	public bool cu = true;

	public bool encontrado;

	private IntPtr charsec1;

	private IntPtr charsec2;

	private IntPtr charsec3;

	private IntPtr charsec4;

	private IntPtr charsec5;

	private IntPtr charsec6;

	private IntPtr charsec7;

	private IntPtr charsec8;

	private IntPtr charsec9;

	private IntPtr charsec10;

	public bool check1 = true;

	private bool ass = true;

	public int X;

	public int Y;

	private IntPtr hookId = IntPtr.Zero;

	private const int WM_KEYDOWN = 256;

	private LowLevelKeyboardProc hookCallback;

	private const int PROCESS_VM_READ = 16;

	private const int PROCESS_QUERY_INFORMATION = 1024;

	private IntPtr handle;

	private Process lol;

	private Rect window;

	private bool modoCompacto;

	public bool FLTG = true;

	private bool secundariosAtivos;

	private Thread hookThread;

	private const uint WM_QUIT = 18u;

	private volatile uint hookMouseThreadId;

	public bool acceptrecal = true;

	public bool ativar = true;

	private bool chekquest = true;

	public bool f;

	private IContainer components;

	private ComboBox comboBox1;

	private Label label2;

	private CheckBox checkBox1;

	private Button button1;

	private Button button2;

	private ComboBox comboBox2;

	private TextBox textBox1;

	private Button button3;

	private Button button4;

	private Button button5;

	private ComboBox comboBox3;

	private Button button6;

	private CheckBox checkBox2;

	private CheckBox checkBox3;

	private TextBox textBox3;

	private TextBox textBox4;

	private TextBox textBox2;

	private Button button7;

	private CheckBox checkBox4;

	private Button button8;

	private TextBox textBox5;

	private CheckBox checkBox5;

	private Label label1;

	private CheckBox checkBox6;

	private ComboBox comboBox4;

	private ComboBox comboBox5;

	private CheckBox checkBox7;

	private CheckBox checkBox8;

	private TextBox textBox6;

	private TextBox textBox7;

	private CheckBox checkBox9;

	private CheckBox tg;

	private Button button9;

	private CheckBox checkBox10;

	private Button button10;

	private ComboBox comboBox6;

	private CheckBox cb_autopt;

	private ComboBox cb_person2;

	private ComboBox cb_person1;

	private Button button11;

	private Label label8;

	private Label label5;

	private TextBox textBox8;

	private Label label6;

	private TextBox textBox9;

	private Label label7;

	private TextBox textBox10;

	private ComboBox cb_person6;

	private ComboBox cb_person4;

	private ComboBox cb_person3;

	private CheckBox checkBox13;

	private CheckBox checkBox17;

	private CheckBox checkBox16;

	private CheckBox checkBox15;

	private CheckBox checkBox14;

	private Label label12;

	private TextBox textBox11;

	private CheckBox checkBox18;

	private CheckBox cb_attack;

	private CheckBox cb_buff;

	private CheckBox checkBox21;

	private Label label13;

	private CheckBox checkBox22;

	private Label label15;

	private TextBox textBox13;

	private Label label14;

	private TextBox textBox12;

	private Button button15;

	private Label label16;

	private CheckBox checkBox23;

	private CheckBox cb_autotele;

	private Panel panel1;

	private Panel panel2;

	private Panel panel3;

	private Label label17;

	private Button button12;

	private TextBox textBox14;

	private CheckBox checkBox12;

	private ComboBox cb_person10;

	private ComboBox cb_person7;

	private ComboBox cb_person9;

	private ComboBox cb_person6a;

	private ComboBox cb_person8;

	private CheckBox cb_ress;

	private Button button13;

	private TextBox textBox15;

	private CheckBox cb_autotg;

	private Button button14;

	private CheckBox checkBox24;

	private Button button16;

	private CheckBox checkBox25;

	private Label label23;

	private Label label24;

	private CheckBox cb_seguir;

	private CheckBox checkBox27;

	private TextBox textBox16;

	private Button button17;

	private Label label3;

	private GroupBox groupBox1;

	private CheckBox cb_autoquest;

	private Panel panel4;

	private Label label4;

	private Button button18;

	private Button button19;

	public CheckBox cbx_person9;

	public CheckBox cbx_person8;

	public CheckBox cbx_person7;

	public CheckBox cbx_person6;

	public CheckBox cbx_person5;

	public CheckBox cbx_person4;

	public CheckBox cbx_person3;

	public CheckBox cbx_person2;

	public CheckBox cbx_person1;

	private CheckBox cb_autof12;

	private TextBox txt_bufar;

	private Label label33;

	private TextBox txt_atacar;

	private Label label9;

	private TextBox txt_meditar;

	private Label label10;

	private TextBox txt_autof12;

	private Label label11;

	private TextBox txt_cataritem;

	private Label label18;

	private CheckBox cb_pegaritem;

	private TextBox txt_autopt;

	private Label label19;

	private TextBox txt_skilldaimon;

	private Label label20;

	private CheckBox cb_skilldaimon;

	private RadioButton rbmodo1atkHook;

	private RadioButton rbmodo2atkKey;

	private TextBox txt_teleportar;

	private Label label21;

	private CheckBox cbautocura;

	private CheckBox cbfastfly;

	private Button button20;

	private Button button21;

	private CheckBox cb_autopot;

	private CheckBox cb_remontar;

	private TextBox txt_remontarpt;

	private Label label25;

	private TextBox txt_seguir;

	private Label label22;

	private CheckBox cbstartstop;

	private CheckBox cbataqueautomatico;

	private Label label26;

	private ListBox listBoxPrimario;

	private ListBox listBoxSecundario;

	private ListBox listBox1;

	private FlowLayoutPanel flpJogadores;

	private Label label27;

	private CheckBox cbteclaatalho;

	private CheckBox cb_pular;

	private Button button22;

	private CheckBox cbselectall;

	private TextBox txt_accressep;

	private Label label28;

	private CheckBox cb_autorecall;

	private CheckBox cb_resscomep;

	private NotifyIcon notifyIcon1;

	public int UniqueID => mam.ReadMultPointerInt(14959780, 28, 28, 36, 76, 0);

	public int ActionMoveMode1 => mam1.ReadMultPointerInt(14961740, 52, 5376, 56);

	public int ActionMoveMode2 => mam2.ReadMultPointerInt(14961740, 52, 5376, 56);

	public int ActionMoveMode3 => mam3.ReadMultPointerInt(14961740, 52, 5376, 56);

	public int ActionMoveMode4 => mam4.ReadMultPointerInt(14961740, 52, 5376, 56);

	public int ActionMoveMode5 => mam5.ReadMultPointerInt(14961740, 52, 5376, 56);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint dwFreeType);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool GetExitCodeThread(IntPtr hThread, out uint lpExitCode);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetProcAddress(IntPtr hModule, string lpProcName);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool IsWow64Process(IntPtr hProcess, out bool wow64Process);

	public Form1()
	{
		InitializeComponent();
		CarregarTeclas();
		flpJogadores.AutoScroll = true;
		flpJogadores.FlowDirection = FlowDirection.TopDown;
		ModoCompacto();
	}

	private void SystemPermission()
	{
		int year = 2025;
		int month = 3;
		int day = 8;
		int hour = 0;
		int minute = 0;
		int second = 0;
		DateTime dateTime = new DateTime(year, month, day, hour, minute, second);
		while (true)
		{
			if (DateTime.Now >= dateTime)
			{
				Close();
			}
			Thread.Sleep(100);
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr LoadLibrary(string lpFileName);

	[DllImport("kernel32.dll")]
	private static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);

	[DllImport("kernel32.dll")]
	private static extern bool Module32First(IntPtr hSnapshot, ref MODULEENTRY32 lpme);

	[DllImport("kernel32.dll")]
	private static extern bool Module32Next(IntPtr hSnapshot, ref MODULEENTRY32 lpme);

	[DllImport("kernel32.dll")]
	private static extern bool CloseHandle(IntPtr hObject);

	private void StartMainPacketPipe()
	{
		if (pipeMainThread == null || !pipeMainThread.IsAlive)
		{
			pipeMainRunning = true;
			pipeMainThread = new Thread(MainPacketPipeLoop);
			pipeMainThread.IsBackground = true;
			pipeMainThread.Start();
			Log("PIPE MAIN: servidor LogolisPacketPipe64 iniciado.");
		}
	}

	private void StopMainPacketPipe()
	{
		pipeMainRunning = false;
		lock (pipeLock)
		{
			foreach (NamedPipeClientStream value in pipesSecundarios.Values)
			{
				try
				{
					value.Close();
					value.Dispose();
				}
				catch
				{
				}
			}
			pipesSecundarios.Clear();
		}
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.Packet != null))
		{
			try
			{
				item.Packet.StopPipeReceiver();
			}
			catch
			{
			}
		}
		Log("PIPE MAIN: parado.");
	}

	private void MainPacketPipeLoop()
	{
		while (pipeMainRunning)
		{
			try
			{
				using NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream("LogolisPacketPipe64", PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.None, 8196, 8196);
				Log("PIPE MAIN: aguardando conexão da DLL em LogolisPacketPipe64...");
				namedPipeServerStream.WaitForConnection();
				Log("PIPE MAIN: DLL conectada.");
				while (pipeMainRunning && namedPipeServerStream.IsConnected)
				{
					byte[] array = new byte[4];
					if (!ReadExact(namedPipeServerStream, array, 4))
					{
						break;
					}
					int num = BitConverter.ToInt32(array, 0);
					if (num > 0 && num <= 8192)
					{
						byte[] array2 = new byte[num];
						if (!ReadExact(namedPipeServerStream, array2, num))
						{
							break;
						}
						BroadcastPacketParaSecundarios(array2, num);
					}
				}
			}
			catch (ObjectDisposedException)
			{
			}
			catch (IOException)
			{
			}
			catch (Exception ex3)
			{
				Log("PIPE MAIN erro: " + ex3.Message);
			}
			if (pipeMainRunning)
			{
				Thread.Sleep(300);
			}
		}
	}

	private bool ReadExact(Stream stream, byte[] buffer, int count)
	{
		int num;
		for (int i = 0; i < count; i += num)
		{
			num = stream.Read(buffer, i, count - i);
			if (num <= 0)
			{
				return false;
			}
		}
		return true;
	}

	private void StartReceiversSecundarios()
	{
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked && j.Packet != null && j.ProcessoId != null))
		{
			try
			{
				item.Packet.StartPipeReceiver(item.ProcessoId.Id);
				Log($"PIPE SEC: receiver iniciado PID {item.ProcessoId.Id}");
			}
			catch (Exception ex)
			{
				Log($"PIPE SEC: erro iniciando receiver PID {item.ProcessoId.Id}: {ex.Message}");
			}
		}
	}

	private NamedPipeClientStream ConnectPipeSecundario(JogadorUI sec)
	{
		if (sec == null || sec.ProcessoId == null)
		{
			return null;
		}
		int id = sec.ProcessoId.Id;
		lock (pipeLock)
		{
			if (pipesSecundarios.TryGetValue(id, out var value))
			{
				if (value != null && value.IsConnected)
				{
					return value;
				}
				try
				{
					value.Close();
					value.Dispose();
				}
				catch
				{
				}
				pipesSecundarios.Remove(id);
			}
			string text = "LogolisClientPipe_" + id;
			NamedPipeClientStream namedPipeClientStream = new NamedPipeClientStream(".", text, PipeDirection.Out, PipeOptions.None);
			try
			{
				namedPipeClientStream.Connect(1000);
				pipesSecundarios[id] = namedPipeClientStream;
				Log("PIPE SEC: conectado em " + text);
				return namedPipeClientStream;
			}
			catch (Exception ex)
			{
				try
				{
					namedPipeClientStream.Dispose();
				}
				catch
				{
				}
				Log("PIPE SEC: falha conectando " + text + ": " + ex.Message);
				return null;
			}
		}
	}

	private void BroadcastPacketParaSecundarios(byte[] packetBuffer, int size)
	{
		if (packetBuffer == null || size <= 0 || size > 8192)
		{
			return;
		}
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked && j.Packet != null && j.ProcessoId != null).ToList())
		{
			NamedPipeClientStream namedPipeClientStream = ConnectPipeSecundario(item);
			if (namedPipeClientStream == null || !namedPipeClientStream.IsConnected)
			{
				continue;
			}
			try
			{
				byte[] bytes = BitConverter.GetBytes(size);
				namedPipeClientStream.Write(bytes, 0, bytes.Length);
				namedPipeClientStream.Write(packetBuffer, 0, size);
				namedPipeClientStream.Flush();
			}
			catch (Exception ex)
			{
				int id = item.ProcessoId.Id;
				Log($"PIPE SEC: erro enviando para PID {id}: {ex.Message}");
				lock (pipeLock)
				{
					if (pipesSecundarios.TryGetValue(id, out var value))
					{
						try
						{
							value.Close();
							value.Dispose();
						}
						catch
						{
						}
						pipesSecundarios.Remove(id);
					}
				}
			}
		}
	}

	private void LogLastError(string where)
	{
		int lastWin32Error = Marshal.GetLastWin32Error();
		Log($"{where} falhou: erro {lastWin32Error} - {new Win32Exception(lastWin32Error).Message}");
	}

	private IntPtr GetRemoteLoadLibraryWAddress(int pid)
	{
		try
		{
			Process processById = Process.GetProcessById(pid);
			IntPtr intPtr = OpenProcess(1024, bInheritHandle: false, pid);
			if (intPtr != IntPtr.Zero)
			{
				IsWow64Process(intPtr, out var _);
				CloseHandle(intPtr);
			}
			foreach (ProcessModule module in processById.Modules)
			{
				if (module.ModuleName.Equals("kernel32.dll", StringComparison.OrdinalIgnoreCase))
				{
					IntPtr moduleHandle = GetModuleHandle("kernel32.dll");
					IntPtr procAddress = GetProcAddress(moduleHandle, "LoadLibraryW");
					if (moduleHandle == IntPtr.Zero || procAddress == IntPtr.Zero)
					{
						Log("Falha ao obter endereços locais");
						return IntPtr.Zero;
					}
					long num = procAddress.ToInt64() - moduleHandle.ToInt64();
					IntPtr result = new IntPtr(module.BaseAddress.ToInt64() + num);
					Log($"kernel32.dll local: 0x{moduleHandle.ToInt64():X}");
					Log($"LoadLibraryW local: 0x{procAddress.ToInt64():X}");
					Log($"kernel32.dll remoto: 0x{module.BaseAddress.ToInt64():X}");
					Log($"LoadLibraryW remoto calculado: 0x{result.ToInt64():X}");
					Log($"Offset: 0x{num:X}");
					return result;
				}
			}
			Log("kernel32.dll não encontrado no processo remoto");
			return IntPtr.Zero;
		}
		catch (Exception ex)
		{
			Log("Erro GetRemoteLoadLibraryWAddress: " + ex.Message);
			return IntPtr.Zero;
		}
	}

	public static IntPtr CreateRemoteThread(IntPtr processHandle, long address)
	{
		return CreateRemoteThread(processHandle, (IntPtr)0, 0u, (IntPtr)address, (IntPtr)0, 0u, (IntPtr)0);
	}

	public static IntPtr CreateRemoteThread(IntPtr processHandle, IntPtr address)
	{
		return CreateRemoteThread(processHandle, (IntPtr)0, 0u, address, (IntPtr)0, 0u, (IntPtr)0);
	}

	private bool InjectDLL(int pid, string dllPath)
	{
		try
		{
			Log("========================================");
			Log($"Injetando DLL no PID: {pid}");
			Log("DLL: " + dllPath);
			Log("========================================");
			if (!File.Exists(dllPath))
			{
				Log("DLL não encontrada: " + dllPath);
				return false;
			}
			EnableDebugPrivilege();
			IntPtr intPtr = MemFunctions.OpenProcess(pid);
			if (intPtr == IntPtr.Zero)
			{
				LogLastError("OpenProcess para injeção");
				Log("Execute o manager como administrador.");
				return false;
			}
			try
			{
				byte[] bytes = Encoding.Unicode.GetBytes(dllPath + "\0");
				uint memorySize = (uint)bytes.Length;
				long num = MemFunctions.AllocateMemory(intPtr, (int)memorySize);
				if (num == 0L)
				{
					LogLastError("VirtualAllocEx");
					return false;
				}
				try
				{
					MemFunctions.MemWriteBytes(intPtr, num, bytes);
					Log($"Caminho da DLL escrito em: 0x{num:X}");
					IntPtr remoteLoadLibraryWAddress = GetRemoteLoadLibraryWAddress(pid);
					if (remoteLoadLibraryWAddress == IntPtr.Zero)
					{
						return false;
					}
					Log($"LoadLibraryW remoto: 0x{remoteLoadLibraryWAddress.ToInt64():X}");
					IntPtr intPtr2 = CreateRemoteThread(intPtr, IntPtr.Zero, 0u, remoteLoadLibraryWAddress, new IntPtr(num), 0u, IntPtr.Zero);
					if (intPtr2 == IntPtr.Zero)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						Log($"CreateRemoteThread falhou: {lastWin32Error}");
						return false;
					}
					try
					{
						uint num2 = WaitForSingleObject(intPtr2, 15000u);
						if (num2 != 0)
						{
							Log($"LoadLibraryW remoto não terminou em 15 segundos. Wait={num2}");
							return false;
						}
						uint lpExitCode = 0u;
						if (!GetExitCodeThread(intPtr2, out lpExitCode))
						{
							LogLastError("GetExitCodeThread");
							return false;
						}
						Log($"LoadLibraryW exitCode: 0x{lpExitCode:X8}");
						if (lpExitCode == 0)
						{
							Log("LoadLibraryW executou, mas retornou NULL. A DLL não carregou.");
							Log("Verifique dependências: VC++ Runtime, DllMain, ou DLL bloqueada.");
							return false;
						}
						Log($"LoadLibraryW remoto retornou módulo: 0x{lpExitCode:X8}");
						Log("✅ DLL INJETADA COM SUCESSO!");
						return true;
					}
					finally
					{
						MemFunctions.CloseProcess(intPtr2);
					}
				}
				finally
				{
					MemFunctions.FreeMemory(intPtr, (int)num);
				}
			}
			finally
			{
				MemFunctions.CloseProcess(intPtr);
			}
		}
		catch (Exception ex)
		{
			Log("Exceção: " + ex.Message);
			return false;
		}
	}

	private bool IsDllInjected(int pid, string dllName)
	{
		try
		{
			foreach (ProcessModule module in Process.GetProcessById(pid).Modules)
			{
				if (module.ModuleName.Equals(dllName, StringComparison.OrdinalIgnoreCase))
				{
					Log("✅ DLL ENCONTRADA: " + module.ModuleName);
					Log($"   Base: 0x{module.BaseAddress.ToInt64():X}");
					Log($"   Size: {module.ModuleMemorySize}");
					Log("   File: " + module.FileName);
					return true;
				}
			}
			Log("❌ DLL " + dllName + " NÃO encontrada no processo");
			return false;
		}
		catch (Exception ex)
		{
			Log("Erro ao verificar DLL: " + ex.Message);
			return false;
		}
	}

	private bool SetupSendPacketOpcode(IntPtr hProcess)
	{
		try
		{
			byte[] array = new byte[65]
			{
				80, 83, 81, 82, 65, 80, 72, 187, 0, 0,
				0, 0, 0, 0, 0, 0, 73, 184, 0, 0,
				0, 0, 0, 0, 0, 0, 72, 184, 0, 0,
				0, 0, 0, 0, 0, 0, 72, 185, 0, 0,
				0, 0, 0, 0, 0, 0, 72, 139, 9, 72,
				139, 73, 64, 72, 139, 211, 255, 208, 65, 88,
				90, 89, 91, 88, 195
			};
			IntPtr intPtr = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)array.Length, 12288u, 64u);
			if (intPtr == IntPtr.Zero)
			{
				Log("Falha ao alocar memória para opcode");
				return false;
			}
			Log("Opcode alocado em: 0x" + intPtr.ToString("X8"));
			if (!WriteProcessMemory(hProcess, intPtr, array, (uint)array.Length, out var _))
			{
				Log("Falha ao escrever opcode");
				VirtualFreeEx(hProcess, intPtr, 0u, 32768u);
				return false;
			}
			byte[] bytes = BitConverter.GetBytes(5383035168L);
			WriteProcessMemory(hProcess, IntPtr.Add(intPtr, 28), bytes, (uint)bytes.Length, out var lpNumberOfBytesWritten2);
			byte[] bytes2 = BitConverter.GetBytes(5397284552L);
			WriteProcessMemory(hProcess, IntPtr.Add(intPtr, 38), bytes2, (uint)bytes2.Length, out lpNumberOfBytesWritten2);
			Log("Opcode configurado com sucesso!");
			Log($"sendPacket: 0x{5383035168L:X8}");
			Log($"baseAddress: 0x{5397284552L:X8}");
			return true;
		}
		catch (Exception ex)
		{
			Log("SetupSendPacketOpcode exceção: " + ex.Message);
			return false;
		}
	}

	private IntPtr GetRemoteLoadLibraryWAddress1(int pid)
	{
		IntPtr moduleHandle = GetModuleHandle("kernel32.dll");
		if (moduleHandle == IntPtr.Zero)
		{
			LogLastError("GetModuleHandleW(kernel32.dll)");
			return IntPtr.Zero;
		}
		IntPtr procAddress = GetProcAddress(moduleHandle, "LoadLibraryW");
		if (procAddress == IntPtr.Zero)
		{
			LogLastError("GetProcAddress(LoadLibraryW)");
			return IntPtr.Zero;
		}
		Log($"kernel32 local: 0x{moduleHandle.ToInt64():X}");
		Log($"LoadLibraryW local: 0x{procAddress.ToInt64():X}");
		ulong remoteModuleBase = GetRemoteModuleBase(pid, "kernel32.dll");
		if (remoteModuleBase == 0L)
		{
			Log("Não achei kernel32.dll no processo alvo.");
			return IntPtr.Zero;
		}
		ulong num = (ulong)(procAddress.ToInt64() - moduleHandle.ToInt64());
		ulong num2 = remoteModuleBase + num;
		Log($"kernel32 remoto: 0x{remoteModuleBase:X}");
		Log($"LoadLibraryW remoto: 0x{num2:X}");
		Log($"Offset: 0x{num:X}");
		return new IntPtr((long)num2);
	}

	private ulong GetRemoteModuleBase(int pid, string moduleName)
	{
		IntPtr intPtr = CreateToolhelp32Snapshot(24u, (uint)pid);
		if (intPtr == IntPtr.Zero || intPtr == (IntPtr)(-1))
		{
			Log($"CreateToolhelp32Snapshot falhou: {Marshal.GetLastWin32Error()}");
			return 0uL;
		}
		try
		{
			MODULEENTRY32 lpme = new MODULEENTRY32
			{
				dwSize = (uint)Marshal.SizeOf(typeof(MODULEENTRY32))
			};
			if (!Module32First(intPtr, ref lpme))
			{
				Log($"Module32First falhou: {Marshal.GetLastWin32Error()}");
				return 0uL;
			}
			do
			{
				if (lpme.szModule.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
				{
					Log($"Encontrou {moduleName} em: 0x{lpme.modBaseAddr.ToInt64():X}");
					return (ulong)lpme.modBaseAddr.ToInt64();
				}
			}
			while (Module32Next(intPtr, ref lpme));
			Log("Module " + moduleName + " não encontrado no processo");
			return 0uL;
		}
		finally
		{
			CloseHandle(intPtr);
		}
	}

	private void EnableDebugPrivilege()
	{
		try
		{
			IntPtr TokenHandle = IntPtr.Zero;
			if (!OpenProcessToken(GetCurrentProcess(), 40u, out TokenHandle))
			{
				Log("OpenProcessToken falhou");
				return;
			}
			try
			{
				if (!LookupPrivilegeValue(null, "SeDebugPrivilege", out var lpLuid))
				{
					Log("LookupPrivilegeValue falhou");
					return;
				}
				TOKEN_PRIVILEGES NewState = new TOKEN_PRIVILEGES
				{
					PrivilegeCount = 1u,
					Luid = lpLuid,
					Attributes = 2u
				};
				if (!AdjustTokenPrivileges(TokenHandle, DisableAllPrivileges: false, ref NewState, 0u, IntPtr.Zero, IntPtr.Zero))
				{
					Log("AdjustTokenPrivileges falhou");
				}
				else
				{
					Log("SeDebugPrivilege habilitado com sucesso");
				}
			}
			finally
			{
				CloseHandle(TokenHandle);
			}
		}
		catch (Exception ex)
		{
			Log("EnableDebugPrivilege exceção: " + ex.Message);
		}
	}

	private bool HookSendPacketToDll(IntPtr hProcess, int pid, string dllName, string exportName)
	{
		long num = 5383035168L;
		ulong remoteModuleBase = GetRemoteModuleBase(pid, dllName);
		if (remoteModuleBase == 0L)
		{
			Log("❌ DLL " + dllName + " não encontrada no processo.");
			return false;
		}
		IntPtr intPtr = LoadLibrary(dllName);
		if (intPtr == IntPtr.Zero)
		{
			Log("❌ Falha ao carregar localmente " + dllName + ".");
			return false;
		}
		IntPtr procAddress = GetProcAddress(intPtr, exportName);
		if (procAddress == IntPtr.Zero)
		{
			Log("❌ Export " + exportName + " não encontrada na DLL.");
			FreeLibrary(intPtr);
			return false;
		}
		long num2 = procAddress.ToInt64() - intPtr.ToInt64();
		FreeLibrary(intPtr);
		long num3 = (long)remoteModuleBase + num2;
		Log($"✅ Função remota: 0x{num3:X}");
		byte[] array = BuildJmpX64(num, num3);
		if (!VirtualProtectEx(hProcess, (IntPtr)num, (uint)array.Length, 64u, out var lpflOldProtect))
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			Log($"❌ VirtualProtectEx falhou: erro {lastWin32Error}");
			return false;
		}
		bool flag = WriteProcessMemory(hProcess, (IntPtr)num, array, (uint)array.Length, out var _);
		if (!flag)
		{
			int lastWin32Error2 = Marshal.GetLastWin32Error();
			Log($"❌ WriteProcessMemory falhou: erro {lastWin32Error2}");
		}
		VirtualProtectEx(hProcess, (IntPtr)num, (uint)array.Length, lpflOldProtect, out var _);
		if (flag)
		{
			Log("✅ Hook instalado com sucesso em sendPacket!");
			return flag;
		}
		Log("❌ Falha ao instalar hook.");
		return flag;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool FreeLibrary(IntPtr hModule);

	private byte[] BuildJmpX64(long fromAddress, long toAddress)
	{
		byte[] array = new byte[14]
		{
			255, 37, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0
		};
		Array.Copy(BitConverter.GetBytes(toAddress), 0, array, 6, 8);
		return array;
	}

	private bool RecriarPacketSenderDoPrincipal()
	{
		try
		{
			JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal);
			if (jogadorUI == null)
			{
				return false;
			}
			if (jogadorUI.HandleProcesso != IntPtr.Zero)
			{
				CloseHandle(jogadorUI.HandleProcesso);
				jogadorUI.HandleProcesso = IntPtr.Zero;
			}
			IntPtr intPtr = OpenProcess(2035711, bInheritHandle: false, jogadorUI.ProcessoId.Id);
			if (intPtr == IntPtr.Zero)
			{
				Log("Falha ao abrir processo.");
				return false;
			}
			jogadorUI.HandleProcesso = intPtr;
			jogadorUI.Packet = new PacketSender(intPtr);
			Log($"PacketSender recriado. Handle: 0x{intPtr.ToInt64():X}");
			return true;
		}
		catch (Exception ex)
		{
			Log("Erro: " + ex.Message);
			return false;
		}
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool VirtualProtectEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flNewProtect, out uint lpflOldProtect);

	private void Log(string message)
	{
		try
		{
			string path = Path.Combine(Application.StartupPath, "injection_log.txt");
			string text = DateTime.Now.ToString("HH:mm:ss") + " - " + message;
			File.AppendAllText(path, text + Environment.NewLine);
			Console.WriteLine(text);
		}
		catch
		{
		}
	}

	private bool CarregarDllDaPastaDoPrograma(string nomeDll)
	{
		if (string.IsNullOrWhiteSpace(nomeDll))
		{
			MessageBox.Show("Nome da DLL vazio.");
			return false;
		}
		if (!nomeDll.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			nomeDll += ".dll";
		}
		string text = Path.Combine(Application.StartupPath, nomeDll);
		if (!File.Exists(text))
		{
			MessageBox.Show("DLL não encontrada:\n" + text);
			return false;
		}
		JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal);
		if (jogadorUI == null || jogadorUI.ProcessoId == null)
		{
			MessageBox.Show("Processo principal não encontrado.");
			return false;
		}
		int id = jogadorUI.ProcessoId.Id;
		Log($"Injetando no processo principal: {id}");
		Log("DLL: " + text);
		if (IsDllInjected(id, nomeDll))
		{
			MessageBox.Show("DLL " + nomeDll + " já está injetada!");
			return true;
		}
		InjectDLL(id, text);
		Thread.Sleep(1000);
		if (IsDllInjected(id, nomeDll))
		{
			MessageBox.Show("✅ DLL " + nomeDll + " injetada com sucesso!");
			return true;
		}
		MessageBox.Show("❌ FALHA AO INJETAR DLL " + nomeDll + "!\n\nA DLL pode estar:\n1. Faltando dependências (VC++ Redist)\n2. Bloqueada por antivírus\n3. Incompatível (32/64 bits)");
		return false;
	}

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out LUID lpLuid);

	[DllImport("advapi32.dll", SetLastError = true)]
	private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr GetCurrentProcess();

	[DllImport("user32.dll")]
	public static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vlc);

	[DllImport("user32.dll")]
	public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

	public void Hotkey(int id)
	{
		if (id == 1)
		{
			int id2 = 1;
			int vlc = (int)meditarr;
			RegisterHotKey(Handle, id2, 0, vlc);
		}
		if (id == 2)
		{
			int id3 = 2;
			int vlc2 = (int)bufar;
			RegisterHotKey(Handle, id3, 0, vlc2);
		}
		if (id == 3)
		{
			int id4 = 3;
			int vlc3 = (int)atacar;
			RegisterHotKey(Handle, id4, 0, vlc3);
		}
		if (id == 4)
		{
			int id5 = 4;
			int vlc4 = (int)autof12;
			RegisterHotKey(Handle, id5, 0, vlc4);
		}
		if (id == 5)
		{
			int id6 = 5;
			int vlc5 = (int)pegaritems;
			RegisterHotKey(Handle, id6, 0, vlc5);
		}
		if (id == 6)
		{
			int id7 = 6;
			int vlc6 = (int)hotkeymontarpt;
			RegisterHotKey(Handle, id7, 0, vlc6);
		}
		if (id == 7)
		{
			int id8 = 7;
			int vlc7 = (int)skilldaimon;
			RegisterHotKey(Handle, id8, 0, vlc7);
		}
		if (id == 8)
		{
			int id9 = 8;
			int vlc8 = 37;
			RegisterHotKey(Handle, id9, 0, vlc8);
		}
		if (id == 9)
		{
			int id10 = 9;
			int vlc9 = 97;
			RegisterHotKey(Handle, id10, 0, vlc9);
		}
		if (id == 10)
		{
			int id11 = 10;
			int vlc10 = 38;
			RegisterHotKey(Handle, id11, 0, vlc10);
		}
		if (id == 11)
		{
			int id12 = 11;
			int vlc11 = 99;
			RegisterHotKey(Handle, id12, 0, vlc11);
		}
		if (id == 12)
		{
			int id13 = 12;
			int vlc12 = (int)teleportar;
			RegisterHotKey(Handle, id13, 0, vlc12);
		}
		if (id == 13)
		{
			int id14 = 13;
			int vlc13 = (int)seguir;
			RegisterHotKey(Handle, id14, 0, vlc13);
		}
		if (id == 14)
		{
			int id15 = 14;
			int vlc14 = (int)remontarpt;
			RegisterHotKey(Handle, id15, 0, vlc14);
		}
		if (id == 15)
		{
			Keys[] array = new Keys[6]
			{
				Keys.F3,
				Keys.F4,
				Keys.F5,
				Keys.F6,
				Keys.F7,
				Keys.F8
			};
			for (int i = 0; i < array.Length; i++)
			{
				int id16 = 15 + i;
				Keys vlc15 = array[i];
				RegisterHotKey(Handle, id16, 0, (int)vlc15);
			}
		}
		if (id == 777)
		{
			int id17 = 777;
			int vlc16 = (int)ressucitar;
			RegisterHotKey(Handle, id17, 0, vlc16);
		}
	}

	private void AtacarLoop(CancellationToken token)
	{
		while (!token.IsCancellationRequested)
		{
			foreach (JogadorUI item in jogadores.Where((JogadorUI j) => j.CheckSecundario?.Checked ?? false))
			{
				AtacarCombo(item.Memoria, item.CheckSecundario);
			}
			Thread.Sleep(100);
		}
	}

	private void AtacarCombo(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb != null && cb.Checked)
		{
			if (m.ReadByte(att.BaseUnfreeze) == 0)
			{
				m.WriteInt(att.BaseUnfreeze, 1);
			}
			m.PostMessager(Memoria64.VK.VK_F1);
		}
	}

	private void SeguirTodos()
	{
		JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal && j.CheckSecundario.Checked);
		if (jogadorUI == null)
		{
			return;
		}
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked))
		{
			SeguirF(item.Memoria, jogadorUI.Memoria);
		}
	}

	private void LogTeste(string texto)
	{
		File.AppendAllText("teste_hotkey.txt", DateTime.Now.ToString("HH:mm:ss.fff") + " - " + texto + Environment.NewLine);
	}

	protected override void WndProc(ref Message ma)
	{
		if (ma.Msg == 786)
		{
			int num = ma.WParam.ToInt32();
			JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal);
			List<JogadorUI> list = jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked).ToList();
			int num2 = num;
			switch (num2)
			{
			default:
				if (num2 != 777)
				{
					break;
				}
				if (jogadorUI != null)
				{
					Ressuscitar(jogadorUI, jogadorUI.Memoria, jogadorUI.Packet, cb_resscomep);
				}
				foreach (JogadorUI item in list)
				{
					Ressuscitar(item, item.Memoria, item.Packet, cb_resscomep);
				}
				break;
			case 2:
				LogTeste("APERTOU BUFF");
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					LogTeste("PRINCIPAL: " + jogadorUI.Memoria.Proc.Id);
					buffarPTm(jogadorUI.Memoria);
				}
				foreach (JogadorUI item2 in list)
				{
					LogTeste("SECUNDARIO: " + item2.Memoria.Proc.Id);
					buffarPT(item2.Memoria);
				}
				break;
			case 3:
				atacarr = !atacarr;
				if (atacarr)
				{
					voltarSeguirDepoisAtaque = cbstartstop.Checked || seguindo;
					PararSeguirLoop();
					cbstartstop.Checked = false;
					cts?.Cancel();
					cts?.Dispose();
					cts = new CancellationTokenSource();
					Task.Run(() =>
					{
						AtacarLoop(cts.Token);
					});
					break;
				}
				cts?.Cancel();
				cts?.Dispose();
				cts = null;
				if (voltarSeguirDepoisAtaque && jogadorUI != null && jogadorUI.Memoria != null)
				{
					cbstartstop.Checked = true;
					seguindo = true;
					IniciarSeguirLoop(jogadorUI.Memoria);
				}
				voltarSeguirDepoisAtaque = false;
				break;
			case 4:
				acultivo = !acultivo;
				cb_autotg.Checked = acultivo;
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					autoF12m(jogadorUI.Memoria);
				}
				foreach (JogadorUI item3 in list)
				{
					autoF12sec(item3.Memoria);
				}
				if (acultivo || jogadorUI == null || !jogadorUI.CheckSecundario.Checked)
				{
					break;
				}
				foreach (JogadorUI item4 in list)
				{
					SeguirF(item4.Memoria, jogadorUI.Memoria);
				}
				break;
			case 6:
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					MontarPT(jogadorUI.Memoria, jogadorUI.Packet, jogadores);
				}
				break;
			case 8:
			case 9:
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					buffarPTm(jogadorUI.Memoria);
				}
				foreach (JogadorUI item5 in list)
				{
					buffarPT(item5.Memoria);
				}
				break;
			case 13:
				if (jogadorUI != null && jogadorUI.Memoria != null)
				{
					cbstartstop.Checked = !cbstartstop.Checked;
					seguindo = cbstartstop.Checked;
					if (seguindo)
					{
						atacarr = false;
						cts?.Cancel();
						cts?.Dispose();
						cts = null;
						IniciarSeguirLoop(jogadorUI.Memoria);
					}
					else
					{
						PararSeguirLoop();
					}
				}
				break;
			case 14:
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					remontarPT(jogadorUI.Memoria, jogadorUI.Packet, jogadorUI.inv);
				}
				break;
			case 15:
			case 16:
			case 17:
			case 18:
			case 19:
			case 20:
				if (jogadorUI != null && jogadorUI.CheckSecundario.Checked)
				{
					TeclaAtalho(jogadorUI.Memoria, num2);
				}
				foreach (JogadorUI item6 in list)
				{
					TeclaAtalho(item6.Memoria, num2);
				}
				break;
			case 1:
			case 5:
			case 7:
			case 10:
			case 11:
				break;
			}
		}
		base.WndProc(ref ma);
	}

	private void IniciarSeguirLoop(Memoria64 memoriaPrincipal)
	{
		if (memoriaPrincipal == null || ctsSeguir != null)
		{
			return;
		}
		ctsSeguir = new CancellationTokenSource();
		CancellationToken token = ctsSeguir.Token;
		Task.Run(() =>
		{
			while (!token.IsCancellationRequested && seguindo)
			{
				foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario != null && j.CheckSecundario.Checked && j.Memoria != null).ToList())
				{
					SeguirMembro(item.Memoria, memoriaPrincipal);
				}
				Thread.Sleep(150);
			}
		}, token);
	}

	private void PararSeguirLoop()
	{
		seguindo = false;
		ctsSeguir?.Cancel();
		ctsSeguir?.Dispose();
		ctsSeguir = null;
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario != null && j.CheckSecundario.Checked && j.Memoria != null).ToList())
		{
			PararDeSeguir(item.Memoria);
		}
	}

	private void DesregistrarHotkeys()
	{
		for (int i = 15; i <= 23; i++)
		{
			UnregisterHotKey(Handle, i);
		}
	}

	private void TeclaAtalho(Memoria64 m, int hotkeyId)
	{
		if (m != null && hotkeyId >= 15 && hotkeyId <= 20)
		{
			int num = 114 + (hotkeyId - 15);
			if (!IsMamPrincInFocus(m) && m.ReadByte(att.BaseUnfreeze) != 1)
			{
				m.WriteByte(att.BaseUnfreeze, 1);
			}
			m.PostMessager((Memoria64.VK)num);
		}
	}

	private void autoF12m(Memoria64 m)
	{
		if (m != null && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F12);
		}
	}

	private void autoF12sec(Memoria64 m)
	{
		if (m != null)
		{
			m.WriteInt(att.BaseUnfreeze, 1);
			if (m.ReadByte(att.BaseUnfreeze) == 1)
			{
				m.PostMessager(Memoria64.VK.VK_F12);
			}
			m.WriteInt(att.BaseUnfreeze, 0);
		}
	}

	public void SeguirF(Memoria64 sec, Memoria64 m)
	{
		if (sec == null || m == null)
		{
			return;
		}
		Thread thread = new Thread(() =>
		{
			while (seguindo)
			{
				SeguirMembro(sec, m);
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void medtarm(Memoria64 m, IntPtr ptr)
	{
		if (m != null && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F5);
		}
	}

	private void buffarPTm(Memoria64 m)
	{
		if (m != null && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F2);
		}
	}

	private void AtacarCombom(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb.Checked && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F8);
		}
	}

	private void PegarItemm(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb.Checked && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F2);
		}
	}

	private void AutoF12m(Memoria64 m, CheckBox cb)
	{
		if (m != null && m.ReadByte(att.BaseUnfreeze) == 1)
		{
			m.PostMessager(Memoria64.VK.VK_F12);
		}
	}

	private void SkilldeDaimonm(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb.Checked)
		{
			m.PostMessager(Memoria64.VK.VK_F6);
		}
	}

	private void teleport(Memoria64 m, Memoria64 sec, PacketSender pk, CheckBox cb)
	{
		if (m != null && sec != null)
		{
			int num = m.ReadMultPointerInt(att.BaseAdrTelinhamap, att.mapatelinhaid);
			if (cb.Checked)
			{
				if (sec != null)
				{
					int iDItem = sec.ReadMultPointerInt(att.BaseAdr, att.idpedrateleport);
					sec.WriteMultPointerInt(att.BaseAdrTelinhamap, num, att.mapatelinhaid);
					pk.TeleportMapWithPedraTeleporteTempestuoso(1, iDItem, num);
				}
				else
				{
					Console.WriteLine("Erro: 'sec' é nulo.");
				}
			}
		}
		else
		{
			Console.WriteLine("Erro: 'm' ou 'sec' são nulos.");
		}
	}

	private float calculardistancia(Memoria64 sec, Memoria64 princ)
	{
		if (princ == null || sec == null)
		{
			return 0f;
		}
		long baseAdr = att.BaseAdr;
		float num = princ.ReadMultPointerFloat(baseAdr, att.x);
		float num2 = princ.ReadMultPointerFloat(baseAdr, att.y);
		float num3 = princ.ReadMultPointerFloat(baseAdr, att.z);
		float num4 = sec.ReadMultPointerFloat(baseAdr, att.x);
		float num5 = sec.ReadMultPointerFloat(baseAdr, att.y);
		float num6 = sec.ReadMultPointerFloat(baseAdr, att.z);
		float num7 = num - num4;
		float num8 = num2 - num5;
		float num9 = num3 - num6;
		return (float)Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
	}

	private void buffarPT(Memoria64 m)
	{
		LogTeste("buffarPT chamou: " + m.Proc.Id);
		m.WriteByte(att.BaseUnfreeze, 1);
		m.PostMessager(Memoria64.VK.VK_F2);
	}

	private void SkilldeDaimon(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb.Checked)
		{
			m.WriteInt(att.BaseUnfreeze, 1);
			m.PostMessager(Memoria64.VK.VK_F6);
			m.WriteInt(att.BaseUnfreeze, 0);
		}
	}

	private void PegarItem(Memoria64 m, CheckBox cb)
	{
		if (m != null && cb.Checked)
		{
			m.WriteInt(att.BaseUnfreeze, 1);
			m.PostMessager(Memoria64.VK.VK_F2);
			m.WriteInt(att.BaseUnfreeze, 0);
		}
	}

	private void AutoF12(Memoria64 m, CheckBox cb)
	{
		if (m != null)
		{
			m.WriteByte(att.BaseUnfreeze, 1);
			m.PostMessager(Memoria64.VK.VK_F12);
			m.WriteInt(att.BaseUnfreeze, 0);
		}
	}

	public void AttackWithCombo(Memoria mam, Memoria.VK hotkey)
	{
		while (attackativarcharsec1)
		{
			mam.WriteByte(14962972, 1);
			mam.PostMessager(charsec1, hotkey);
			mam.WriteByte(14962972, 0);
			Thread.Sleep(1000);
		}
	}

	private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in comboBox1.Items)
		{
			if (item.Name == comboBox1.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				m = new Memoria64(item.ProcessId, processById);
				lv = new ArrayInventory(m, item.ProcessId, item.hwnd, item.Process);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				packet = new PacketSender(hHandle);
				ptr = processById.MainWindowHandle;
			}
		}
	}

	private void RenomearClientes(Memoria64 m)
	{
		if (m != null)
		{
			long baseAdr = att.BaseAdr;
			int str = att.str;
			int charptr = att.charptr;
			int offname = att.offname1;
			int num = 0;
			string text = m.ReadMultPointerString(baseAdr, 30, new int[4] { str, charptr, offname, num });
			int classeID = m.ReadMultPointerInt(baseAdr, att.classeid);
			m.MudarNomeJanela(ClasseID(classeID).ToString() + " | " + text);
		}
	}

	private void RenomearClientesm(Memoria64 m)
	{
		if (m != null)
		{
			long baseAdr = att.BaseAdr;
			int str = att.str;
			int charptr = att.charptr;
			int offname = att.offname1;
			int num = 0;
			string text = m.ReadMultPointerString(baseAdr, 30, new int[4] { str, charptr, offname, num });
			int classeID = m.ReadMultPointerInt(baseAdr, att.classeid);
			m.MudarNomeJanela("Main | " + ClasseID(classeID).ToString() + " | " + text);
		}
	}

	public string ClasseID(int ClasseID)
	{
		string result = "";
		switch (ClasseID)
		{
		case 0:
			result = "WR";
			break;
		case 1:
			result = "MG";
			break;
		case 2:
			result = "PSY";
			break;
		case 3:
			result = "WF";
			break;
		case 4:
			result = "WB";
			break;
		case 5:
			result = "MC";
			break;
		case 6:
			result = "EA";
			break;
		case 7:
			result = "EP";
			break;
		case 8:
			result = "SK";
			break;
		case 9:
			result = "MS";
			break;
		case 10:
			result = "RT";
			break;
		case 11:
			result = "TM";
			break;
		case 12:
			result = "AT";
			break;
		case 13:
			result = "PL";
			break;
		case 14:
			result = "AD";
			break;
		case 15:
			result = "BD";
			break;
		case 16:
			result = "CF";
			break;
		case 17:
			result = "DA";
			break;
		}
		return result;
	}

	public string GetHDDSerialNumber(string drive)
	{
		if (drive == "" || drive == null)
		{
			drive = "C";
		}
		ManagementObject managementObject = new ManagementObject("win32_logicaldisk.deviceid=\"" + drive + ":\"");
		managementObject.Get();
		return managementObject["VolumeSerialNumber"].ToString();
	}

	private void SelfDestruct()
	{
		Process process = new Process();
		string text = "Token_Generator.bat";
		string path = Path.Combine(Directory.GetCurrentDirectory(), text);
		string name = new FileInfo(Application.ExecutablePath).Name;
		StreamWriter streamWriter = new StreamWriter(path);
		streamWriter.WriteLine("attrib \"" + name + "\" -a -s -r -h");
		streamWriter.WriteLine(":Repeat");
		streamWriter.WriteLine("del \"" + name + "\"");
		streamWriter.WriteLine("if exist \"" + name + "\" goto Repeat");
		streamWriter.WriteLine("del \"" + text + "\"");
		streamWriter.Close();
		process.StartInfo.FileName = text;
		process.StartInfo.CreateNoWindow = true;
		process.StartInfo.UseShellExecute = false;
		try
		{
			process.Start();
		}
		catch (Exception)
		{
			Close();
		}
	}

	private void CarregarJogadores()
	{
		jogadores.Clear();
		flpJogadores.Controls.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			JogadorUI jogadorUI = new JogadorUI(clientWindow, (JogadorUI j) =>
			{
				jogadorPrincipal = j;
				foreach (JogadorUI jogadore in jogadores)
				{
					if (jogadore != j)
					{
						jogadore.RadioPrincipal.Checked = false;
					}
				}
			}, flpJogadores.ClientSize.Width);
			jogadores.Add(jogadorUI);
			flpJogadores.Controls.Add(jogadorUI.PainelUI);
			jogadorUI.PainelUI.Refresh();
		}
	}

	private void OnSelecionadoPrincipal(JogadorUI selecionado)
	{
		foreach (JogadorUI jogadore in jogadores)
		{
			if (jogadore != selecionado)
			{
				jogadore.RadioPrincipal.Checked = false;
			}
		}
	}

	private static string Encrypt(string plainText)
	{
		using Aes aes = Aes.Create();
		aes.Key = key;
		aes.IV = iv;
		ICryptoTransform cryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV);
		byte[] bytes = Encoding.UTF8.GetBytes(plainText);
		return Convert.ToBase64String(cryptoTransform.TransformFinalBlock(bytes, 0, bytes.Length));
	}

	private static string GetUniqueHWID()
	{
		try
		{
			string cpuId = GetCpuId();
			string biosSerial = GetBiosSerial();
			string diskSerial = GetDiskSerial();
			string s = cpuId + "|" + biosSerial + "|" + diskSerial;
			using SHA256 sHA = SHA256.Create();
			return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-", "");
		}
		catch
		{
			return "UNKNOWN-HWID";
		}
	}

	private static string GetCpuId()
	{
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("SELECT ProcessorId FROM Win32_Processor").Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				return managementObjectEnumerator.Current["ProcessorId"]?.ToString() ?? "";
			}
		}
		return "";
	}

	private static string GetBiosSerial()
	{
		using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_BIOS").Get().GetEnumerator())
		{
			if (managementObjectEnumerator.MoveNext())
			{
				return managementObjectEnumerator.Current["SerialNumber"]?.ToString() ?? "";
			}
		}
		return "";
	}

	private static string GetDiskSerial()
	{
		foreach (ManagementBaseObject item in new ManagementObjectSearcher("SELECT SerialNumber FROM Win32_PhysicalMedia").Get())
		{
			string text = item["SerialNumber"]?.ToString()?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
		}
		return "";
	}

	private static string GetBiosUUID()
	{
		try
		{
			foreach (ManagementBaseObject item in new ManagementObjectSearcher("SELECT UUID FROM Win32_ComputerSystemProduct").Get())
			{
				string text = item["UUID"] as string;
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
		}
		catch
		{
		}
		return "UNKNOWN-HWID";
	}

	private void Form1_Load(object sender, EventArgs e)
	{
		notifyIcon1.Text = "Bot onmyown";
		CarregarJogadores();
		Control.CheckForIllegalCrossThreadCalls = false;
		string text = Encrypt(GetUniqueHWID());
		if (!new List<string>
		{
			"N/+p4bqfEjoMlOKNb9rawWr/v2fxUWxWqEJ2tZuyF6Sv92Bqw9VfQXXh8TO8Ntv5LJZCudchkT59oGDirndxmUuByFbcRYrq21wbkmZHGnM=", "PSG1rhmeKeseLB3w6N5mT74/VMEyhms4eJUBVVzQsWamX+hYamHzbnj4Cj/rS3KnOeqDzC0Wv+PQTWKvmeuRv4P7xabRk/bxhu9pQTEix3M=", "5wFpkgPBLvT1dDC/8CtT/4IdRFiRwd8ts6lkUInui82gYaSqtx3OutO3ZapfFOAtC34I8UJDfkQWeJCk79RjIlDbTEdOe2oAwaLrL6LNk/A=", "ru6zu8Og2h1kf/c2EF5NZaO3us1GDVXXTUfqC/kVv5agIugLlqX5EwyR+aqW86/LAsKR6M853eunYLwyoGPjuL3qFqzpCZUddFZE18YCj1w=", "1pyFWWUS8CQ4zpO3jydIMy/L1TONfbeeXxgJRJ6kyhFfPNwazcIrxpmfSeSaPxnVI0iCzW9O8XpvJzsobuYXLYTTOQIU5kLyCN55cjyYBWk=", "+V/38HCl81Nh1PQU7vzplbx2fGky+/jGMo5jes99YznR5eNe3+qmYdTjOEWzklQMtXP2JiCkmcG+gXCxtm2xW6NCTnV4bL7jjGhj/IByfIA=", "OMnER5blwZpxU8Or6nagstb5f9Kp5H6g4U2ygEPRJcgpwIxW+PNqy4c/N72KxdTYYZygPIJRADUMOMdod1BruTFgKAYfnJ17BnZL8gGwIjQ=", "bsuO2S8uzOhS+IDN5l7akMHoijnlybTVxmA1hGtUW5NwDuq68XK+70Edi1f7Eop86qpdXgQLGhqDiGqgeAOAULRTJAL+/QfBjPVfsutpAwg=", "VcI/huhhRtam40a0iwXtCSSgrx60t1KeXI9u4jbHPFUO+mZ0bmM+5JX7lKXKvMpDirDzvWStLTWioyDPGKboFXuDoSyzJC0VRqNZmwW4NCk=", "jNJlzvNteK2zPxv/3hwTeWJOAzVOz/FQofgrCQcHjQ3Ddfqb9yoMTLfJn0cIjvNIq0xl7WQt9gbOuPWNpns47ePU7SuXtAe6xk1MGTrh8KQ=",
			"5e4T9op68KwF7EkJtGmg4G3sKwP00YRisINpXo6/NNWfwK1s0vLPF2kuazpRvn1uWHMCiuhcrTsV40aVc9dUWCY7maG4iqj04SrDNXSQHFs="
		}.Contains(text))
		{
			MessageBox.Show("Não registrado, Mande isso para o Desenvolvedor: " + text);
			Clipboard.SetText(text);
			Application.Exit();
			SelfDestruct();
		}
	}

	private uint RGBFunctionByLUTOBI()
	{
		double num = (double)(Environment.TickCount - startTime) / 1000.0;
		int num2 = 20;
		double num3 = num % (double)num2 / (double)num2;
		int val;
		int val2;
		int val3;
		if (num3 < 1.0 / 6.0)
		{
			val = 255;
			val2 = (int)(num3 * 6.0 * 255.0);
			val3 = 0;
		}
		else if (num3 < 1.0 / 3.0)
		{
			val = (int)((1.0 / 3.0 - num3) * 6.0 * 255.0);
			val2 = 255;
			val3 = 0;
		}
		else if (num3 < 0.5)
		{
			val = 0;
			val2 = 255;
			val3 = (int)((num3 - 1.0 / 3.0) * 6.0 * 255.0);
		}
		else if (num3 < 2.0 / 3.0)
		{
			val = 0;
			val2 = (int)((2.0 / 3.0 - num3) * 6.0 * 255.0);
			val3 = 255;
		}
		else if (num3 < 5.0 / 6.0)
		{
			val = (int)((num3 - 2.0 / 3.0) * 6.0 * 255.0);
			val2 = 0;
			val3 = 255;
		}
		else
		{
			val = 255;
			val2 = 0;
			val3 = (int)((1.0 - num3) * 6.0 * 255.0);
		}
		val = Math.Max(0, Math.Min(255, val));
		val2 = Math.Max(0, Math.Min(255, val2));
		val3 = Math.Max(0, Math.Min(255, val3));
		return ColorToUInt(Color.FromArgb(val, val2, val3));
	}

	private uint ColorToUInt(Color color)
	{
		return (uint)((color.A << 24) | (color.R << 16) | (color.G << 8) | color.B);
	}

	private void button1_Click(object sender, EventArgs e)
	{
		comboBox1.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			comboBox1.Items.Add(clientWindow);
		}
		comboBox1.SelectedIndex = 0;
	}

	private void button2_Click(object sender, EventArgs e)
	{
		packet.SendGroup(int.Parse(textBox1.Text));
	}

	private void comboBox2_DropDown(object sender, EventArgs e)
	{
		comboBox2.Items.Clear();
		listplayer.ListPlayers();
		foreach (ListPlayer listPlayer in listplayer.listPlayers)
		{
			comboBox2.Items.Add(listPlayer.Name);
			TextBox textBox = textBox1;
			int iD = listPlayer.ID;
			textBox.Text = iD.ToString();
		}
	}

	private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (comboBox2.SelectedIndex != -1)
		{
			int index = listplayer.listPlayers.FindIndex((ListPlayer p) => p.Name.Contains(comboBox2.SelectedItem.ToString()));
			textBox1.Text = listplayer.listPlayers[index].ID.ToString();
		}
	}

	private void button3_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void button4_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
	}

	private void button5_Click(object sender, EventArgs e)
	{
		comboBox3.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			comboBox3.Items.Add(clientWindow);
		}
	}

	private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in comboBox3.Items)
		{
			if (item.Name == comboBox1.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				mam = new Memoria(item.ProcessId, processById);
				IntPtr intPtr = MemFunctions.OpenProcess(item.ProcessId);
				packet = new PacketSender(intPtr);
				invetoryarray3 = new ArrayInventory(m3, item.ProcessId, intPtr, processById);
				listplayer = new PlayerList(item.ProcessId, processById);
				MemoryMan = new MemoryManager(intPtr);
				ap = new AutoPather(MemoryMan);
				ptr = processById.MainWindowHandle;
			}
		}
	}

	[DllImport("user32.dll", SetLastError = true)]
	private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

	private void SetHookMouseTeleporte()
	{
		using Process process = Process.GetCurrentProcess();
		using ProcessModule processModule = process.MainModule;
		_hookID = SetWindowsHookEx(14, _proc, GetModuleHandle(processModule.ModuleName), 0u);
	}

	public void InitializeMouseTeleporteHandler(JogadorUI princ, List<JogadorUI> jogadores, CheckBox cb_autotele)
	{
		if (tpThreadRunning)
		{
			return;
		}
		tpThreadRunning = true;
		tpThread = new Thread(() =>
		{
			while (tpThreadRunning)
			{
				bool autoTele = false;
				cb_autotele.Invoke((MethodInvoker)(() =>
				{
					autoTele = cb_autotele.Checked;
				}));
				if (((princ != null) & autoTele) && isMouseDown)
				{
					lock (_tpLock)
					{
						TeleportarTodosPlayers(princ, jogadores, cb_autotele);
					}
				}
				Thread.Sleep(5);
			}
		});
		tpThread.IsBackground = true;
		tpThread.Start();
	}

	private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
	{
		if (nCode >= 0)
		{
			if (wParam == (IntPtr)513)
			{
				isMouseDown = true;
				MouseTeleporteHandler.OnMouseTeleport?.Invoke();
			}
			else if (wParam == (IntPtr)514)
			{
				isMouseDown = false;
			}
		}
		return CallNextHookEx(_hookID, nCode, wParam, lParam);
	}

	[DllImport("kernel32.dll")]
	public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, int dwSize, out int lpNumberOfBytesRead);

	public byte[] ReadBytes(IntPtr processHandle, long address, int size)
	{
		byte[] array = new byte[size];
		ReadProcessMemory(processHandle, (IntPtr)address, array, size, out var _);
		return array;
	}

	private void TeleportarTodosPlayers(JogadorUI princ, List<JogadorUI> secundarios, CheckBox cb)
	{
		if (princ == null || secundarios == null || secundarios.Count == 0)
		{
			return;
		}
		int num = princ.Memoria.ReadMultPointerInt(att.BaseAdrTelinhamap1, att.mapatelinhaid1);
		if (num == -1)
		{
			return;
		}
		foreach (JogadorUI secundario in secundarios)
		{
			if (secundario != null && !secundario.IsPrincipal && secundario.CheckSecundario.Checked)
			{
				int num2 = secundario.inv.FindItemByID(59412, secundario.Memoria);
				int num3 = secundario.inv.FindItemByID(72926, secundario.Memoria);
				if (num2 != -1)
				{
					secundario.Memoria.WriteMultPointerInt(att.BaseAdrTelinhamap1, num, att.mapatelinhaid1);
				}
				if (num3 != -1)
				{
					secundario.Memoria.WriteMultPointerInt(att.BaseAdrTelinhamap3, num, att.mapatelinhaid1);
				}
				secundario.Memoria.ReadMultPointerByte(att.BaseAdrtelinhaabrirmapaonoff, att.telinhaabrirmapaonoff);
				secundario.Packet.TeleporteTele((byte)num2, 59412, num);
				secundario.Packet.TeleporteTele((byte)num3, 72926, num);
				Thread.Sleep(80);
			}
		}
	}

	private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
	}

	private void EspelharBytesEntreClientes(Memoria64 mamPrinc, Memoria64 mamSec)
	{
		long baseAddress = 5393087152L;
		int[] offsets = new int[1] { 24 };
		int byteCount = 12;
		new Thread(() =>
		{
			while (true)
			{
				try
				{
					long adr = mamPrinc.ReadMultPointAddres(baseAddress, offsets);
					long adr2 = mamSec.ReadMultPointAddres(baseAddress, offsets);
					byte[] valor = mamPrinc.ReadBytes(adr, byteCount);
					mamSec.WriteBytes(adr2, valor);
				}
				catch (Exception ex)
				{
					Console.WriteLine("[Erro EspelharBytes] " + ex.Message);
				}
				Thread.Sleep(1);
			}
		}).Start();
	}

	private void PararDeSeguir(Memoria64 mam)
	{
		if (mam != null && mam.ReadMultPointerInt(att.BaseAdr, att.actionstructmoveMode) == 1)
		{
			mam.WriteMultPointerInt(att.BaseAdr, 0, att.actionstructmove);
		}
	}

	private void ligarUseItem()
	{
		Task.WaitAll(new List<Task>
		{
			Task.Run(() =>
			{
				atriz(m, packet, invetoryarray, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m1, packet1, invetoryarray1, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m2, packet2, invetoryarray2, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m3, packet3, invetoryarray3, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m4, packet4, invetoryarray4, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m5, packet5, invetoryarray5, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m6, packet6, invetoryarray6, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m7, packet7, invetoryarray7, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m8, packet8, invetoryarray8, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m9, packet9, invetoryarray9, checkBox25);
			}),
			Task.Run(() =>
			{
				atriz(m10, packet10, invetoryarray10, checkBox25);
			})
		}.ToArray());
	}

	private void atriz(Memoria64 mam, PacketSender packet, ArrayInventory inventory, CheckBox cb)
	{
		while (cb.Checked)
		{
			if (mam != null)
			{
				string configFilePath = "itemsForEquip.ini";
				inventory.LoadItemsForEquip(configFilePath);
				Parallel.ForEach(inventory.FindItemsInInventory(mam), (int itemID) =>
				{
					packet.swapEquipWithInv((byte)inventory.FindItemByID(itemID, mam), 22);
				});
			}
			Thread.Sleep(1000);
		}
	}

	private void SaveFoundItemsToFile(List<int> foundItems, string filePath)
	{
		try
		{
			using StreamWriter streamWriter = new StreamWriter(filePath);
			foreach (int foundItem in foundItems)
			{
				streamWriter.WriteLine(foundItem);
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Erro ao salvar os itens encontrados no arquivo: " + ex.Message);
		}
	}

	private void medtar(Memoria64 m, PacketSender p)
	{
		if (p != null)
		{
			if (m.ReadMultPointerByte(att.BaseAdr, att.meditaronoff) == 1)
			{
				p.Meditar();
			}
			else
			{
				p.SairDoMeditar();
			}
		}
	}

	public void Seguir(JogadorUI j, Memoria64 sec, Memoria64 princ, CheckBox cb)
	{
		if (sec == null || princ == null)
		{
			return;
		}
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			if (cb.Checked)
			{
				SeguirMembro(sec, princ);
			}
			Thread.Sleep(100);
		}
	}

	public void PegarTG(JogadorUI j, Memoria64 princ, Memoria64 sec, CheckBox cb, PacketSender pk)
	{
		if (sec == null || princ == null)
		{
			return;
		}
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			uint num = (uint)princ.ReadMultPointerInt(att.BaseAdr, att.tg);
			uint num2 = (uint)sec.ReadMultPointerInt(att.BaseAdr, att.tg);
			if (cb.Checked && num2 != num)
			{
				pk.PegarTG((int)num);
				Thread.Sleep(200);
			}
			Thread.Sleep(100);
		}
	}

	public void Outrasacoes(JogadorUI j, Memoria64 sec, Memoria64 princ, PacketSender pk, CheckBox cb, CheckBox cb1)
	{
		if (sec == null || princ == null)
		{
			return;
		}
		long baseAdr = att.BaseAdr;
		long baseUnfreeze = att.BaseUnfreeze;
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			if (!IsMamPrincInFocus(sec))
			{
				int num = sec.ReadMultPointerInt(baseAdr, att.hp);
				int num2 = princ.ReadMultPointerInt(baseAdr, att.vooOffOn);
				int num3 = sec.ReadMultPointerInt(baseAdr, att.vooOffOn);
				int idvoar = sec.ReadMultPointerInt(baseAdr, att.slotvoo);
				if (cb.Checked && num == 0)
				{
					pk.Ress();
				}
				if (princ.KeyPressAsyc(Keys.Escape))
				{
					pk.cancelAction();
					Thread.Sleep(1000);
				}
				if (cb1.Checked && princ.KeyPressAsyc(Keys.Space) && num2 == 0)
				{
					sec.WriteInt(baseUnfreeze, 1);
					sec.PostMessager(Memoria64.VK.VK_SPACE);
					sec.WriteInt(baseUnfreeze, 0);
				}
				if (num3 != num2 && num3 == 2)
				{
					pk.Voar(idvoar);
					Thread.Sleep(1000);
				}
				if (princ.KeyPressAsyc(Keys.X))
				{
					sec.WriteInt(baseUnfreeze, 1);
					sec.PostMessager(Memoria64.VK.VK_x);
					sec.WriteByte(baseUnfreeze, 0);
				}
			}
			Thread.Sleep(100);
		}
	}

	private void SeguirMembro(Memoria64 sec, Memoria64 princ)
	{
		int idpersonagem = princ.ReadMultPointerInt(att.BaseAdr, att.meuid);
		if (!IsMamPrincInFocus(sec) && calculardistancia(sec, princ) >= 1f && calculardistancia(sec, princ) < 95.1f)
		{
			FollowLeader(sec, idpersonagem);
		}
	}

	private void AutoCura(JogadorUI j, Memoria64 m, Memoria64 sec, PacketSender p, CheckBox cb)
	{
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			uint num = (uint)sec.ReadMultPointerInt(att.BaseAdr, att.tg);
			int num2 = m.ReadMultPointerInt(att.BaseAdr, att.meuid);
			if (cb.Checked && calculardistancia(sec, m) <= 50f)
			{
				if (num != num2)
				{
					p.PegarTG(num2);
				}
				else
				{
					sec.WriteInt(att.BaseUnfreeze, 1);
					sec.PostMessager(Memoria64.VK.VK_F4);
					sec.WriteInt(att.BaseUnfreeze, 0);
				}
			}
			Thread.Sleep(100);
		}
	}

	[DllImport("user32.dll")]
	private static extern IntPtr GetForegroundWindow();

	private bool IsMamPrincInFocus(Memoria64 m)
	{
		return GetForegroundWindow() == m.Proc.MainWindowHandle;
	}

	private void Ressuscitar(JogadorUI j, Memoria64 m, PacketSender p, CheckBox cb)
	{
		int num = m.ReadMultPointerInt(att.BaseAdr, att.hp);
		if (cb.Checked && num == 0)
		{
			p.AceitarRessComEP();
			Thread.Sleep(1000);
		}
	}

	private void AutoRecall(JogadorUI j, Memoria64 mPrinc, Memoria64 mSec, PacketSender packet, CheckBox cb)
	{
		if (j == null || mPrinc == null || mSec == null || packet == null || cb == null)
		{
			return;
		}
		while (secundariosAtivos && (j.IsPrincipal || j.CheckSecundario.Checked))
		{
			if (!cb.Checked)
			{
				Thread.Sleep(200);
			}
			else if (mSec.ReadMultPointerByte(att.BaseRecall, att.telinharecallonoff) == 1)
			{
				foreach (JogadorUI item in jogadores.Where((JogadorUI x) => x.IsPrincipal || x.CheckSecundario.Checked))
				{
					if (item != null && item.Memoria != null && item != j)
					{
						int num = item.Memoria.ReadMultPointerInt(att.BaseAdr, att.meuid);
						if (num > 0)
						{
							packet.AceptRecal(num);
							Thread.Sleep(80);
						}
					}
				}
				Thread.Sleep(1000);
			}
			else
			{
				Thread.Sleep(100);
			}
		}
	}

	private void BotSeguir(JogadorUI j, Memoria64 mamPrinc, Memoria64 mamSec, PacketSender packet, IntPtr ptr, CheckBox cbress, CheckBox cbtg, CheckBox cbproteger, CheckBox cbandarstop)
	{
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			if ((mamPrinc != null || mamSec != null) && !IsMamPrincInFocus(mamSec))
			{
				long baseUnfreeze = att.BaseUnfreeze;
				long baseAdr = att.BaseAdr;
				int num = mamPrinc.ReadMultPointerInt(baseAdr, att.skillid);
				uint num2 = (uint)mamPrinc.ReadMultPointerInt(baseAdr, att.tg);
				uint num3 = (uint)mamSec.ReadMultPointerInt(baseAdr, att.tg);
				int num4 = mamPrinc.ReadMultPointerInt(baseAdr, att.vooOffOn);
				mamSec.ReadMultPointerInt(baseAdr, att.vooOffOn);
				int num5 = mamSec.ReadMultPointerInt(baseAdr, att.hp);
				mamPrinc.ReadMultPointerInt(baseAdr, att.meuid);
				byte b = mamPrinc.ReadMultPointerByte(baseAdr, att.AttackStatus);
				if (cbress.Checked && num5 == 0)
				{
					packet.Ress();
					Thread.Sleep(1000);
				}
				bool flag = num4 == 2;
				if (flag != lastFlyState)
				{
					mamSec.WriteInt(baseUnfreeze, 1);
					mamSec.PostMessager(Memoria64.VK.VK_F3);
					mamSec.WriteInt(baseUnfreeze, 0);
					v = flag;
					lastFlyState = flag;
				}
				if (b == 1)
				{
					AtacarCombo(mamSec);
				}
				if (cbtg.Checked && calculardistancia(mamSec, mamPrinc) <= 50f && num3 != num2)
				{
					packet.PegarTG((int)num2);
					Thread.Sleep(200);
				}
				if (cbproteger.Checked)
				{
					if (mamPrinc.KeyPressAsyc(Keys.F2))
					{
						mamSec.WriteInt(baseUnfreeze, 1);
						mamSec.PostMessager4(ptr, Memoria64.VK.VK_F2);
						mamSec.WriteInt(baseUnfreeze, 0);
					}
					if (mamPrinc.KeyPressAsyc(Keys.Escape))
					{
						mamSec.WriteInt(baseUnfreeze, 1);
						packet.cancelAction();
						mamSec.WriteInt(baseUnfreeze, 0);
						Thread.Sleep(1000);
					}
					if (mamPrinc.KeyPressAsyc(Keys.Space) && num4 == 0)
					{
						mamSec.WriteInt(baseUnfreeze, 1);
						mamSec.PostMessager4(ptr, Memoria64.VK.VK_SPACE);
						mamSec.WriteInt(baseUnfreeze, 0);
					}
					if (mamPrinc.KeyPressAsyc(Keys.X) && verifyMortal == 0)
					{
						verifyMortal = 1;
						mamSec.WriteInt(baseUnfreeze, 1);
						mamSec.PostMessager4(ptr, Memoria64.VK.VK_x);
						mamSec.WriteByte(baseUnfreeze, 0);
					}
					if (mamPrinc.KeyPress(Memoria64.VK.VK_F1))
					{
						AtacarCombo(mamSec);
					}
					else if (cbandarstop.Checked)
					{
						if (num == 0)
						{
							SeguirMembro(mamSec, mamPrinc);
						}
					}
					else
					{
						PararSeguir(mamSec, cbandarstop);
					}
				}
			}
			Thread.Sleep(100);
		}
	}

	private void PararSeguir(Memoria64 m, CheckBox cb)
	{
		if (m != null && !cb.Checked && m.ReadMultPointerInt(att.BaseAdr, att.actionstructmove) != 0)
		{
			m.WriteMultPointerInt(att.BaseAdr, 0, att.actionstructmove);
		}
	}

	private void AtacarCombo(Memoria64 m)
	{
		if (m != null)
		{
			m.WriteInt(att.BaseUnfreeze, 1);
			m.PostMessager(Memoria64.VK.VK_F1);
			m.WriteInt(att.BaseUnfreeze, 0);
		}
	}

	private void FollowLeadercb(Memoria64 sec, int idpersonagem, CheckBox cb)
	{
		if (sec != null && cb.Checked && !IsMamPrincInFocus(sec))
		{
			long baseAdrtelinhagrupo = att.BaseAdrtelinhagrupo;
			sec.WriteMultPointerInt(baseAdrtelinhagrupo, 1, att.telinhagrupo);
			sec.WriteMultPointerInt(baseAdrtelinhagrupo, 100, att.telinhagrupox);
			sec.WriteMultPointerInt(baseAdrtelinhagrupo, 0, att.telinhagrupoy);
			sec.WriteMultPointerInt(baseAdrtelinhagrupo, idpersonagem, att.idtelinha);
			if (sec.ReadMultPointerInt(baseAdrtelinhagrupo, att.telinhagrupo) == 1)
			{
				Thread.Sleep(100);
			}
			sec.ControlClickEquerdo(147, 45);
		}
	}

	private void FollowLeader(Memoria64 sec, int idpersonagem)
	{
		if (sec == null || IsMamPrincInFocus(sec))
		{
			return;
		}
		long baseAdrtelinhagrupo = att.BaseAdrtelinhagrupo;
		sec.WriteMultPointerInt(baseAdrtelinhagrupo, 1, att.telinhagrupo);
		sec.WriteMultPointerInt(baseAdrtelinhagrupo, 100, att.telinhagrupox);
		sec.WriteMultPointerInt(baseAdrtelinhagrupo, 0, att.telinhagrupoy);
		sec.WriteMultPointerInt(baseAdrtelinhagrupo, idpersonagem, att.idtelinha);
		if (sec.ReadMultPointerInt(att.BaseAdr, att.actionstructmoveMode) == 0)
		{
			if (sec.ReadMultPointerInt(baseAdrtelinhagrupo, att.telinhagrupo) == 1)
			{
				Thread.Sleep(100);
			}
			sec.ControlClickEquerdo(147, 45);
		}
	}

	private void button6_Click(object sender, EventArgs e)
	{
	}

	private void textBox2_KeyDown(object sender, KeyEventArgs e)
	{
		keySendGroup = e.KeyCode;
		textBox2.Text = e.KeyCode.ToString();
	}

	private void textBox3_KeyDown(object sender, KeyEventArgs e)
	{
		keyExpulsar = e.KeyCode;
		textBox3.Text = e.KeyCode.ToString();
	}

	private void textBox4_KeyDown(object sender, KeyEventArgs e)
	{
		keyMakeDundeonAlone = e.KeyCode;
		textBox4.Text = e.KeyCode.ToString();
	}

	private void MoveChar(Memoria mam, float X, float Y, float Z, float height)
	{
		int num = mam.ReadMultPointerInt(14961740, 52, 5376);
		int adr = mam.ReadInt(num + 24);
		int num2 = mam.ReadInt(adr);
		mam.WriteInt(num2 + 8, 0);
		mam.WriteFloat(num2 + 32, X);
		mam.WriteFloat(num2 + 40, Z);
		mam.WriteInt(num2 + 8, 0);
		mam.WriteInt(num2 + 8, 0);
		mam.WriteInt(num2 + 8, 0);
		mam.WriteInt(num2 + 44, 0);
	}

	private void button7_Click(object sender, EventArgs e)
	{
	}

	private void checkBox4_CheckedChanged(object sender, EventArgs e)
	{
	}

	public void remontarPT(Memoria64 m, PacketSender packet, ArrayInventory lv)
	{
		int meuid = m.ReadMultPointerInt(att.BaseAdr, att.meuid);
		int num = m.ReadMultPointerInt(att.BaseAdr, att.idlider);
		List<int> list = (from x in lv.ArrayPT(m)
			select x.id).ToList();
		if (num != meuid || list.Count < 2)
		{
			return;
		}
		int num2 = list.Last();
		List<int> manter = new List<int> { meuid, num2 };
		list.Where((int id) => !manter.Contains(id)).ToList().ForEach((int id) =>
		{
			packet.ExpulsarDoGrupo(id);
			Thread.Sleep(100);
		});
		if (num2 != meuid)
		{
			packet.Entregarlider(num2);
			Thread.Sleep(300);
			packet.SairDoGrupo();
			Thread.Sleep(300);
			list.Where((int id) => id != meuid).ToList().ForEach((int id) =>
			{
				Thread.Sleep(1000);
				packet.SendGroup(id);
			});
		}
	}

	public void Name123()
	{
		mam.ReadMultPointerString(14961740, 30, new int[3] { 52, 1788, 0 });
		while (true)
		{
			switch (mam.ReadMultPointerByte(14961740, new int[2] { 52, 1944 }))
			{
			case 1:
				mam.WriteMultPointerByte(14961740, 0, new int[2] { 52, 1944 });
				break;
			case 0:
				mam.WriteMultPointerByte(14961740, 1, new int[2] { 52, 1944 });
				break;
			}
			Thread.Sleep(100);
		}
	}

	private float GetDistance(float[] mycord, float[] enemycord)
	{
		return (float)Math.Sqrt((mycord[0] - enemycord[0]) * (mycord[0] - enemycord[0]) + (mycord[1] - enemycord[1]) * (mycord[1] - enemycord[1]) + (mycord[2] - enemycord[2]) * (mycord[2] - enemycord[2]));
	}

	private float GetHeight(float[] mycord, float[] enemycord)
	{
		return (float)Math.Sqrt((mycord[0] - enemycord[0]) * (mycord[0] - enemycord[0]));
	}

	private void targetAim(float[] mycord, float[] enemycord)
	{
		float num = (float)Math.PI;
		float valor = (float)Math.Atan2(enemycord[2] - mycord[2], GetDistance(mycord, enemycord)) * 90f / num;
		float valor2 = (0f - (float)Math.Atan2(enemycord[0] - mycord[0], enemycord[1] - mycord[1])) / num * 180f;
		mam.WriteMultPointerFloat(14961740, valor, new int[2] { 52, 2624 });
		mam.WriteMultPointerFloat(14961740, valor2, new int[2] { 52, 2632 });
	}

	[DllImport("user32.dll")]
	public static extern bool GetWindowRect(IntPtr hwnd, ref Rect rectangle);

	public Rect NotePadLocation()
	{
		Process[] processesByName = Process.GetProcessesByName("elementclient");
		for (int i = 0; i < processesByName.Length; i++)
		{
			lol = processesByName[i];
		}
		ptr1 = lol.MainWindowHandle;
		Rect rectangle = default;
		GetWindowRect(ptr1, ref rectangle);
		return rectangle;
	}

	public void ActionMoveModeFunction(Memoria action)
	{
		action.ReadMultPointerInt(14961740, 52, 5376, 56);
	}

	private void button8_Click(object sender, EventArgs e)
	{
	}

	private void checkBox9_CheckedChanged(object sender, EventArgs e)
	{
	}

	public void While()
	{
		while (cu)
		{
			if (mam.KeyPressAsyc(Keys.Tab))
			{
				Thread.Sleep(100);
				packet.PegarTG(listplayer.EncontrarPlayeMaisproximo());
			}
			Thread.Sleep(100);
		}
	}

	private void button9_Click(object sender, EventArgs e)
	{
	}

	private void tg_CheckedChanged(object sender, EventArgs e)
	{
		if (tg.Checked)
		{
			new Task(() =>
			{
				While();
			}).Start();
		}
	}

	public int Farme(string nomeNPC)
	{
		int adr = 14961740;
		mam.ReadMultPointerInt(15101548, 632, 1228, 40, 1520);
		mam.ReadMultPointerInt(14961740, 52, 1444);
		mam.ReadMultPointerFloat(adr, new int[2] { 52, 60 });
		mam.ReadMultPointerFloat(adr, new int[2] { 52, 68 });
		int num = mam.ReadMultPointerInt(14959780, 28, 28, 32, 96);
		int result = 0;
		for (int i = 0; i < num; i++)
		{
			int adr2 = mam.ReadMultPointAddres(14959780, new int[5] { 28, 28, 32, 92, 0 }) + i * 4;
			string text = mam.ReadMultPointerString(adr2, 30, new int[2] { 604, 0 });
			int num2 = mam.ReadMultPointerInt(adr2, 276);
			if (text.Contains(nomeNPC))
			{
				result = num2;
			}
		}
		return result;
	}

	public string ProcurarNomeBoss(string nome)
	{
		mam.ReadMultPointerInt(14961740, 52, 1444);
		int num = mam.ReadMultPointerInt(14959780, 28, 28, 32, 96);
		string result = "";
		for (int i = 0; i < num; i++)
		{
			int adr = mam.ReadMultPointAddres(14959780, new int[5] { 28, 28, 32, 92, 0 }) + i * 4;
			string text = mam.ReadMultPointerString(adr, 30, new int[2] { 604, 0 });
			if (text.Contains(nome))
			{
				return text;
			}
		}
		return result;
	}

	public int EncontrarBoss(string nome)
	{
		return Farme(ProcurarNomeBoss(nome));
	}

	public void EquiparBolsa()
	{
		packet.swapEquipWithInv(2, 22);
	}

	public int VerificarItem()
	{
		int num = mam.ReadMultPointerInt(14959780, 28, 28, 36, 20);
		for (int i = 0; i < num; i++)
		{
			if (num > 0)
			{
				mam.PostMessager(ptr, Memoria.VK.VK_F2);
				Thread.Sleep(100);
				mam.PostMessager(ptr, Memoria.VK.VK_F2);
			}
		}
		return num;
	}

	public void MatarBoss(string nome)
	{
		uint num = (uint)mam.ReadMultPointerInt(14961740, 52, 1444);
		packet.PegarTG(EncontrarBoss(nome));
		Thread.Sleep(1000);
		num = (uint)mam.ReadMultPointerInt(14961740, 52, 1444);
		while (num != 0)
		{
			byte b = mam.ReadMultPointerByte(14961740, new int[2] { 52, 2849 });
			mam.ReadMultPointerByte(14961740, new int[3] { 52, 2024, 8 });
			if (b != 1)
			{
				mam.WriteByte(14962972, 1);
				mam.PostMessager(ptr, Memoria.VK.VK_1);
			}
			else
			{
				mam.WriteByte(14962972, 0);
			}
			num = (uint)mam.ReadMultPointerInt(14961740, 52, 1444);
			Thread.Sleep(500);
		}
		Thread.Sleep(500);
		mam.WriteByte(14962972, 1);
		VerificarItem();
		mam.WriteByte(14962972, 0);
	}

	public void coco()
	{
	}

	private void cb_person1_DropDown(object sender, EventArgs e)
	{
		cb_person1.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			cb_person1.Items.Add(clientWindow);
		}
	}

	private void cb_person1_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person1.Items)
		{
			if (item.Name == cb_person1.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				m1 = new Memoria64(item.ProcessId, processById);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				packet1 = new PacketSender(hHandle);
				invetoryarray1 = new ArrayInventory(m1, item.ProcessId, hHandle, processById);
				charsec1 = processById.MainWindowHandle;
			}
		}
	}

	private void button11_Click(object sender, EventArgs e)
	{
		JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal);
		if (jogadorUI == null)
		{
			return;
		}
		long baseAdr = att.BaseAdr;
		int[] offsetlist = new int[3]
		{
			att.str,
			att.charptr,
			att.myid
		};
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked))
		{
			int iDplayer = item.Memoria.ReadMultPointerInt(baseAdr, offsetlist);
			Thread.Sleep(100);
			jogadorUI.Packet.SendGroup(iDplayer);
		}
	}

	private void MontarPT(Memoria64 princ, PacketSender packet, List<JogadorUI> jogadores)
	{
		long baseAdr = att.BaseAdr;
		int[] offsetlist = new int[3]
		{
			att.str,
			att.charptr,
			att.myid
		};
		foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked))
		{
			int iDplayer = item.Memoria.ReadMultPointerInt(baseAdr, offsetlist);
			packet.SendGroup(iDplayer);
		}
	}

	private void cb_person2_DropDown(object sender, EventArgs e)
	{
		cb_person2.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name))
			{
				cb_person2.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person2_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person2.Items)
		{
			if (item.Name == cb_person2.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				mam2 = new Memoria(item.ProcessId, processById);
				packet2 = new PacketSender(hHandle);
				m2 = new Memoria64(item.ProcessId, processById);
				invetoryarray2 = new ArrayInventory(m2, item.ProcessId, hHandle, processById);
				c2 = new ClientWindow("", 0, IntPtr.Zero);
				c2.Name = item.Name;
				charsec2 = processById.MainWindowHandle;
			}
		}
	}

	private void cb_person4_DropDown(object sender, EventArgs e)
	{
		cb_person4.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name))
			{
				cb_person4.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person4_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person4.Items)
		{
			if (item.Name == cb_person4.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				mam4 = new Memoria(item.ProcessId, processById);
				packet4 = new PacketSender(hHandle);
				m4 = new Memoria64(item.ProcessId, processById);
				invetoryarray4 = new ArrayInventory(m4, item.ProcessId, hHandle, processById);
				c4 = new ClientWindow("", 0, IntPtr.Zero);
				c4.Name = item.Name;
				charsec4 = processById.MainWindowHandle;
			}
		}
	}

	private void cb_person6_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person6.Items)
		{
			if (item.Name == cb_person6.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				mam5 = new Memoria(item.ProcessId, processById);
				packet5 = new PacketSender(hHandle);
				m5 = new Memoria64(item.ProcessId, processById);
				invetoryarray5 = new ArrayInventory(m5, item.ProcessId, hHandle, processById);
				c5 = new ClientWindow("", 0, IntPtr.Zero);
				c5.Name = item.Name;
				charsec5 = processById.MainWindowHandle;
			}
		}
	}

	private void cb_person6_DropDown(object sender, EventArgs e)
	{
		cb_person6.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name))
			{
				cb_person6.Items.Add(clientWindow);
			}
		}
	}

	private void textBox11_KeyDown(object sender, KeyEventArgs e)
	{
		keys = e.KeyCode;
		textBox11.Text = e.KeyCode.ToString();
	}

	private void checkBox18_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox19_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox20_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox21_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void HookHotKeys(int id)
	{
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
		Hotkey(id);
	}

	private void UnhookHotKeys(int id)
	{
		UnregisterHotKey(Handle, id);
	}

	private void checkBox22_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void button15_Click(object sender, EventArgs e)
	{
	}

	private void pular(Memoria mamPrinc, Memoria mamSec, IntPtr ptr)
	{
		while (true)
		{
			int num = mamPrinc.ReadMultPointerInt(14961740, 52, 2624);
			int num2 = mamPrinc.ReadMultPointerInt(14961740, 52, 2632);
			if ((num != 0) & (num2 != 0))
			{
				mamSec.WriteMultPointerInt(14961740, num, new int[2] { 52, 2624 });
				mamSec.WriteMultPointerInt(14961740, num2, new int[2] { 52, 2632 });
			}
			if (mam.KeyPressAsyc(Keys.Space))
			{
				mamSec.WriteByte(14962972, 1);
				mamSec.PostMessager(ptr, Memoria.VK.VK_SPACE);
				mamSec.WriteByte(14962972, 0);
			}
			else if (mam.KeyPressAsyc(Keys.X))
			{
				mamSec.WriteByte(14962972, 1);
				mamSec.PostMessager(ptr, Memoria.VK.VK_x);
				mamSec.WriteByte(14962972, 0);
			}
			Thread.Sleep(1);
		}
	}

	private void tabPage1_Click(object sender, EventArgs e)
	{
	}

	private void checkBox11_CheckedChanged(object sender, EventArgs e)
	{
		_ = cb_autotele.Checked;
	}

	private void cb_person6a_DropDown(object sender, EventArgs e)
	{
		cb_person6a.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && c6 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name))
			{
				cb_person6a.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person7_DropDown(object sender, EventArgs e)
	{
		cb_person7.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && c6 != null && c7 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name) && !clientWindow.ToString().Contains(c6.Name))
			{
				cb_person7.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person8_DropDown(object sender, EventArgs e)
	{
		cb_person8.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && c6 != null && c7 != null && c8 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name) && !clientWindow.ToString().Contains(c6.Name) && !clientWindow.ToString().Contains(c7.Name))
			{
				cb_person8.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person9_DropDown(object sender, EventArgs e)
	{
		cb_person9.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && c6 != null && c7 != null && c8 != null && c9 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name) && !clientWindow.ToString().Contains(c6.Name) && !clientWindow.ToString().Contains(c7.Name) && !clientWindow.ToString().Contains(c8.Name))
			{
				cb_person9.Items.Add(clientWindow);
			}
		}
	}

	private void cb_person10_DropDown(object sender, EventArgs e)
	{
		cb_person10.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && c4 != null && c5 != null && c6 != null && c7 != null && c8 != null && c9 != null && c10 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name) && !clientWindow.ToString().Contains(c4.Name) && !clientWindow.ToString().Contains(c5.Name) && !clientWindow.ToString().Contains(c6.Name) && !clientWindow.ToString().Contains(c7.Name) && !clientWindow.ToString().Contains(c8.Name) && !clientWindow.ToString().Contains(c9.Name))
			{
				cb_person10.Items.Add(clientWindow);
			}
		}
	}

	private void checkaccptalone_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void FlyToUp(Memoria mam, float dY, IntPtr ptr, int fly, bool check)
	{
		int adr = 17262768;
		int adr2 = 4378247;
		int adr3 = 17261548;
		int num = 48;
		mam.WriteByte(adr2, 44);
		float num2 = mam.ReadMultPointerFloat(adr3, new int[2] { num, 64 });
		int num3 = mam.ReadMultPointerInt(adr3, num, 2112);
		float num4 = (float)Math.Round(num2, 0);
		switch (fly)
		{
		case 1:
			if (num3 == 0)
			{
				mam.WriteByte(adr, 1);
				mam.PostMessager(ptr, Memoria.VK.VK_F3);
			}
			break;
		case 0:
			if (num3 == 2)
			{
				mam.WriteByte(adr, 1);
				mam.PostMessager(ptr, Memoria.VK.VK_F3);
			}
			break;
		}
		while ((num4 <= dY) & check)
		{
			num2 = mam.ReadMultPointerFloat(adr3, new int[2] { num, 64 });
			num4 = (float)Math.Round(num2, 0);
			mam.WriteByte(adr, 1);
			mam.WriteByte(adr2, byte.MaxValue);
		}
		check = false;
		mam.WriteByte(adr2, 44);
	}

	private void FlyToDown(Memoria mam, float dY, IntPtr ptr, int fly, bool check)
	{
		int adr = 17262768;
		int adr2 = 4378247;
		int adr3 = 17261548;
		int num = 48;
		mam.WriteByte(adr2, 44);
		float num2 = mam.ReadMultPointerFloat(adr3, new int[2] { num, 64 });
		int num3 = mam.ReadMultPointerInt(adr3, num, 2112);
		float num4 = (float)Math.Round(num2, 0);
		switch (fly)
		{
		case 1:
			if (num3 == 0)
			{
				mam.WriteByte(adr, 1);
				mam.PostMessager(ptr, Memoria.VK.VK_F3);
			}
			break;
		case 0:
			if (num3 == 2)
			{
				mam.WriteByte(adr, 1);
				mam.PostMessager(ptr, Memoria.VK.VK_F3);
			}
			break;
		}
		while ((num4 >= dY) & check)
		{
			num2 = mam.ReadMultPointerFloat(adr3, new int[2] { num, 64 });
			num4 = (float)Math.Round(num2, 0);
			mam.WriteByte(adr, 1);
			mam.WriteByte(adr2, 0);
		}
		check = false;
		mam.WriteByte(adr2, 44);
	}

	private void FlyToNormal(Memoria mam, float dY, IntPtr ptr, int fly)
	{
		int adr = 4378247;
		mam.WriteByte(adr, 44);
	}

	public void FunctionFlyToDestine(Memoria mam, float dY, IntPtr ptr, int flyonoff, bool check)
	{
		while (ass)
		{
			int adr = 17262768;
			int adr2 = 4378247;
			int adr3 = 17261548;
			int num = 48;
			mam.WriteByte(adr2, 44);
			float num2 = mam.ReadMultPointerFloat(adr3, new int[2] { num, 64 });
			float num3 = (float)Math.Round(num2, 0);
			mam.WriteByte(adr, 1);
			float num4 = Math.Abs(dY - num2);
			if (num3 > dY)
			{
				mam.WriteByte(adr2, 0);
			}
			else if (num3 < dY)
			{
				mam.WriteByte(adr2, byte.MaxValue);
			}
			else if (num4 < 1f)
			{
				mam.WriteByte(adr2, 44);
			}
			Thread.Sleep(1);
		}
	}

	private void button13_Click_1(object sender, EventArgs e)
	{
	}

	private void groupBox1_Enter(object sender, EventArgs e)
	{
	}

	private void tabControl1_Click(object sender, EventArgs e)
	{
	}

	private void button12_Click_1(object sender, EventArgs e)
	{
	}

	private void label22_Click(object sender, EventArgs e)
	{
	}

	private void comboBox1_DropDown(object sender, EventArgs e)
	{
		comboBox1.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			comboBox1.Items.Add(clientWindow);
		}
		comboBox1.SelectedIndex = 0;
	}

	private void cbautoquest_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void button18_Click(object sender, EventArgs e)
	{
		WindowState = FormWindowState.Minimized;
	}

	private void button19_Click(object sender, EventArgs e)
	{
		Application.Exit();
	}

	private void label4_Click(object sender, EventArgs e)
	{
	}

	private void groupBox1_Enter_1(object sender, EventArgs e)
	{
	}

	private void button20_Click(object sender, EventArgs e)
	{
	}

	private void checkBox20_CheckedChanged_1(object sender, EventArgs e)
	{
	}

	private void SalvarTeclas()
	{
		using StreamWriter streamWriter = new StreamWriter("Hotkey.ini");
		streamWriter.WriteLine("BuffarPT=" + bufar);
		streamWriter.WriteLine("Meditar=" + meditarr);
		streamWriter.WriteLine("Atacar=" + atacar);
		streamWriter.WriteLine("PegarItems=" + pegaritems);
		streamWriter.WriteLine("MontarPT=" + hotkeymontarpt);
		streamWriter.WriteLine("SkillDaimon=" + skilldaimon);
		streamWriter.WriteLine("Teleportar=" + teleportar);
		streamWriter.WriteLine("Auto Cultivo=" + autof12);
		streamWriter.WriteLine("SeguirParar=" + seguir);
		streamWriter.WriteLine("RemontarGrupo=" + remontarpt);
		streamWriter.WriteLine($"Modo1={rbmodo1atkHook.Checked}");
		streamWriter.WriteLine($"Modo2={rbmodo2atkKey.Checked}");
		streamWriter.WriteLine("Accressep=" + ressucitar);
	}

	private void CarregarTeclas()
	{
		if (!File.Exists("Hotkey.ini"))
		{
			return;
		}
		string[] array = File.ReadAllLines("Hotkey.ini");
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split('=');
			if (array2.Length != 2)
			{
				continue;
			}
			if (Enum.TryParse<Keys>(array2[1], out var result))
			{
				switch (array2[0])
				{
				case "BuffarPT":
					bufar = result;
					txt_bufar.Text = result.ToString();
					break;
				case "Meditar":
					meditarr = result;
					txt_meditar.Text = result.ToString();
					break;
				case "Atacar":
					atacar = result;
					txt_atacar.Text = result.ToString();
					break;
				case "PegarItems":
					pegaritems = result;
					txt_cataritem.Text = result.ToString();
					break;
				case "MontarPT":
					hotkeymontarpt = result;
					txt_autopt.Text = result.ToString();
					break;
				case "SkillDaimon":
					skilldaimon = result;
					txt_skilldaimon.Text = result.ToString();
					break;
				case "Teleportar":
					teleportar = result;
					txt_teleportar.Text = result.ToString();
					break;
				case "Auto Cultivo":
					autof12 = result;
					txt_autof12.Text = result.ToString();
					break;
				case "SeguirParar":
					seguir = result;
					txt_seguir.Text = result.ToString();
					break;
				case "RemontarGrupo":
					remontarpt = result;
					txt_remontarpt.Text = result.ToString();
					break;
				case "Accressep":
					ressucitar = result;
					txt_accressep.Text = result.ToString();
					break;
				}
				continue;
			}
			bool flag = array2[1].ToLower() == "true";
			string text = array2[0];
			if (!(text == "Modo1"))
			{
				if (text == "Modo2")
				{
					rbmodo2atkKey.Checked = flag;
				}
			}
			else
			{
				rbmodo1atkHook.Checked = flag;
			}
		}
		if (rbmodo1atkHook.Checked && rbmodo2atkKey.Checked)
		{
			rbmodo2atkKey.Checked = false;
		}
	}

	private void txt_bufar_KeyDown(object sender, KeyEventArgs e)
	{
		bufar = e.KeyCode;
		txt_bufar.Text = e.KeyCode.ToString() ?? "";
		Hotkey(2);
		SalvarTeclas();
	}

	private void txt_meditar_KeyDown(object sender, KeyEventArgs e)
	{
		meditarr = e.KeyCode;
		txt_meditar.Text = e.KeyCode.ToString() ?? "";
		Hotkey(12);
		SalvarTeclas();
	}

	private void txt_atacar_TextChanged(object sender, EventArgs e)
	{
	}

	private void txt_atacar_KeyDown(object sender, KeyEventArgs e)
	{
		atacar = e.KeyCode;
		txt_atacar.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void txt_cataritem_KeyDown(object sender, KeyEventArgs e)
	{
		pegaritems = e.KeyCode;
		txt_cataritem.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void txt_autopt_KeyDown(object sender, KeyEventArgs e)
	{
		hotkeymontarpt = e.KeyCode;
		txt_autopt.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void txt_skilldaimon_KeyDown(object sender, KeyEventArgs e)
	{
		skilldaimon = e.KeyCode;
		txt_skilldaimon.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void rbmodo1atkHook_CheckedChanged(object sender, EventArgs e)
	{
		SalvarTeclas();
	}

	private void txt_teleportar_KeyDown(object sender, KeyEventArgs e)
	{
		teleportar = e.KeyCode;
		txt_teleportar.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void rbmodo2atkKey_CheckedChanged(object sender, EventArgs e)
	{
		SalvarTeclas();
	}

	private void txt_autof12_KeyDown(object sender, KeyEventArgs e)
	{
		autof12 = e.KeyCode;
		txt_autof12.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void button20_Click_1(object sender, EventArgs e)
	{
		LimparPastaTemp();
	}

	[DllImport("kernel32.dll")]
	public static extern IntPtr OpenProcess(int dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	public void DumpEnderecoFixo(JogadorUI jogador, long endereco, int tamanho)
	{
		try
		{
			IntPtr intPtr = OpenProcess(1040, bInheritHandle: false, jogador.Client.ProcessId);
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception("Handle inválido.");
			}
			string arg = BitConverter.ToString(MemoryDumpHelper.DumpMemory(intPtr, endereco, tamanho)).Replace("-", " ");
			Console.WriteLine($"Dump @ {endereco:X}:\n{arg}");
		}
		catch (Exception ex)
		{
			Console.WriteLine("Erro no dump: " + ex.Message);
		}
	}

	public void DumpEnderecoFixo(JogadorUI jogador, long endereco, int tamanho, ListBox listBox)
	{
		try
		{
			IntPtr intPtr = OpenProcess(1040, bInheritHandle: false, jogador.Client.ProcessId);
			if (intPtr == IntPtr.Zero)
			{
				throw new Exception("Handle inválido.");
			}
			string arg = BitConverter.ToString(MemoryDumpHelper.DumpMemory(intPtr, endereco, tamanho)).Replace("-", " ");
			listBox.Items.Add($"Dump @ 0x{endereco:X} => {arg}");
		}
		catch (Exception ex)
		{
			listBox.Items.Add("Erro: " + ex.Message);
		}
	}

	public void DumpEnderecoParaListBox(JogadorUI jogador, long endereco, int tamanho, ListBox listBox)
	{
		try
		{
			byte[] array = new byte[tamanho];
			if (!ReadProcessMemory(jogador.HandleProcesso, (IntPtr)endereco, array, array.Length, out var lpNumberOfBytesRead) || lpNumberOfBytesRead <= 0)
			{
				MessageBox.Show("Falha ao ler memória.");
				return;
			}
			listBox.Items.Clear();
			for (int i = 0; i < lpNumberOfBytesRead; i += 16)
			{
				string text = $"{endereco + i:X8}  ";
				for (int j = 0; j < 16 && i + j < lpNumberOfBytesRead; j++)
				{
					text += $"{array[i + j]:X2} ";
				}
				listBox.Items.Add(text);
			}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Erro: " + ex.Message);
		}
	}

	public static void MonitorarEscrita(JogadorUI jogador, long endereco, int tamanho, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			byte[] array = new byte[tamanho];
			while (true)
			{
				byte[] array2 = new byte[tamanho];
				if (ReadProcessMemory(jogador.HandleProcesso, (IntPtr)endereco, array2, array2.Length, out var lpNumberOfBytesRead) && lpNumberOfBytesRead == tamanho)
				{
					bool flag = false;
					for (int i = 0; i < tamanho; i++)
					{
						if (array2[i] != array[i])
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						string linha = $"[{DateTime.Now:HH:mm:ss}] 0x{endereco:X}: ";
						for (int j = 0; j < tamanho; j++)
						{
							linha += $"{array2[j]:X2} ";
						}
						listBox.Invoke((MethodInvoker)(() =>
						{
							listBox.Items.Insert(0, linha);
							if (listBox.Items.Count > 100)
							{
								listBox.Items.RemoveAt(listBox.Items.Count - 1);
							}
						}));
						Array.Copy(array2, array, tamanho);
					}
				}
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarRegistradores(JogadorUI jogador, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string linha = $"[{DateTime.Now:HH:mm:ss}] " + $"RIP: 0x{lpContext.Rip:X} | RAX: 0x{lpContext.Rax:X} | RBX: 0x{lpContext.Rbx:X} | RCX: 0x{lpContext.Rcx:X} | RDX: 0x{lpContext.Rdx:X}";
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, linha);
								if (listBox.Items.Count > 100)
								{
									listBox.Items.RemoveAt(listBox.Items.Count - 1);
								}
							}));
						}
						Thread.Sleep(200);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarConteudoDosRegistradores(JogadorUI jogador, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							string resultado = $"[{DateTime.Now:HH:mm:ss}]";
							for (int i = 0; i < array.Length; i++)
							{
								byte[] array3 = new byte[8];
								string arg = (ReadProcessMemory(jogador.HandleProcesso, new IntPtr((long)array2[i]), array3, array3.Length, out var _) ? BitConverter.ToInt64(array3, 0).ToString("X16") : "??");
								resultado += $"\n{array[i]} → 0x{array2[i]:X16} → [{arg}]";
							}
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, resultado);
								if (listBox.Items.Count > 100)
								{
									listBox.Items.RemoveAt(listBox.Items.Count - 1);
								}
							}));
						}
						Thread.Sleep(300);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar conteúdo dos registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarBytesDosRegistradores(JogadorUI jogador, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							string resultado = $"[{DateTime.Now:HH:mm:ss}]";
							for (int i = 0; i < array.Length; i++)
							{
								byte[] array3 = new byte[16];
								string arg = (ReadProcessMemory(jogador.HandleProcesso, new IntPtr((long)array2[i]), array3, array3.Length, out var _) ? string.Join(" ", array3.Select((byte b) => b.ToString("X2"))) : "??");
								resultado += $"\n{array[i]} → 0x{array2[i]:X16} → [{arg}]";
							}
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, resultado);
								if (listBox.Items.Count > 100)
								{
									listBox.Items.RemoveAt(listBox.Items.Count - 1);
								}
							}));
						}
						Thread.Sleep(300);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar bytes dos registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarBytesDosRegistradoresv(JogadorUI jogador, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}]");
							}));
							int i = 0;
							while (i < array.Length)
							{
								byte[] array3 = new byte[50];
								string text = (ReadProcessMemory(jogador.HandleProcesso, new IntPtr((long)array2[i]), array3, array3.Length, out var lpNumberOfBytesRead) ? string.Join(" ", array3.Select((byte b) => b.ToString("X2"))) : "??");
								string linha = array[i] + ": " + text;
								listBox.Invoke((MethodInvoker)(() =>
								{
									listBox.Items.Insert(1 + i, linha);
									if (listBox.Items.Count > 100)
									{
										listBox.Items.RemoveAt(listBox.Items.Count - 1);
									}
								}));
								lpNumberOfBytesRead = i++;
							}
						}
						Thread.Sleep(1);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar bytes dos registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarBytesDosRegistradoresv3(JogadorUI jogador, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				int linhaAtual = 0;
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] LINHA {linhaAtual}");
							}));
							int i = 0;
							int lpNumberOfBytesRead;
							while (i < array.Length)
							{
								byte[] array3 = new byte[200];
								string text = (ReadProcessMemory(jogador.HandleProcesso, new IntPtr((long)array2[i]), array3, array3.Length, out lpNumberOfBytesRead) ? string.Join(" ", array3.Select((byte b) => b.ToString("X2"))) : "??");
								string linha = array[i] + ": " + text;
								listBox.Invoke((MethodInvoker)(() =>
								{
									listBox.Items.Insert(1 + i, linha);
								}));
								for (int num = 0; num < array3.Length - 1; num++)
								{
									if (array3[num] == 109 && array3[num + 1] == 0)
									{
										MessageBox.Show($"\ud83d\udea8 Encontrado 6D 00 em {array[i]} na linha {linhaAtual} (endereço 0x{array2[i]:X})", "Detectado");
										return;
									}
								}
								lpNumberOfBytesRead = i++;
							}
							lpNumberOfBytesRead = linhaAtual++;
						}
						Thread.Sleep(1);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar bytes dos registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarBytesDosRegistradoresv4(JogadorUI jogador, ListBox listBox)
	{
		string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "detec_log.txt");
		int linhaAtual = 0;
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] LINHA {linhaAtual}");
							}));
							int i = 0;
							int lpNumberOfBytesRead;
							while (i < array.Length)
							{
								byte[] array3 = new byte[200];
								bool flag = ReadProcessMemory(jogador.HandleProcesso, new IntPtr((long)array2[i]), array3, array3.Length, out lpNumberOfBytesRead);
								string text = (flag ? string.Join(" ", array3.Select((byte b) => b.ToString("X2"))) : "??");
								string linha = array[i] + ": " + text;
								listBox.Invoke((MethodInvoker)(() =>
								{
									listBox.Items.Insert(1 + i, linha);
								}));
								if (flag && array3.Length >= 2 && array3[0] == 109 && array3[1] == 0)
								{
									string arg = $"\ud83d\udea8 Detectado header 6D 00\nRegistrador: {array[i]}\nLinha: {linhaAtual}\nEndereço: 0x{array2[i]:X}\nBytes: {text}";
									MessageBox.Show(arg, "Header Detectado");
									File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] {arg}\n\n");
								}
								lpNumberOfBytesRead = i++;
							}
							lpNumberOfBytesRead = linhaAtual++;
						}
						Thread.Sleep(1);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar bytes dos registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarEnderecoComHeader(JogadorUI jogador, long endereco, ListBox listBox)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				int num = 0;
				while (true)
				{
					byte[] array = new byte[200];
					bool flag = ReadProcessMemory(jogador.HandleProcesso, new IntPtr(endereco), array, array.Length, out var _);
					string arg = (flag ? string.Join(" ", array.Select((byte b) => b.ToString("X2"))) : "??");
					string linhaTexto = $"[{DateTime.Now:HH:mm:ss}] LINHA {num}: {arg}";
					listBox.Invoke((MethodInvoker)(() =>
					{
						listBox.Items.Insert(0, linhaTexto);
					}));
					if (flag && array.Length >= 2 && array[0] == 109 && array[1] == 0)
					{
						string arg2 = $"\ud83d\udea8 Detectado 6D 00 no endereço 0x{endereco:X}\nLinha: {num}";
						MessageBox.Show(arg2, "Header Detectado");
						File.AppendAllText("detec_log.txt", $"[{DateTime.Now:HH:mm:ss}] {arg2}\n{arg}\n\n");
					}
					num++;
					Thread.Sleep(1);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar endereço: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarEnderecoHeader6D00(JogadorUI jogador, long endereco, ListBox listBox)
	{
		string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "header_detectado_log.txt");
		int linha = 0;
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					byte[] array = new byte[200];
					bool flag = ReadProcessMemory(jogador.HandleProcesso, new IntPtr(endereco), array, array.Length, out var lpNumberOfBytesRead);
					string arg = (flag ? string.Join(" ", array.Select((byte b) => b.ToString("X2"))) : "??");
					string linhaTexto = $"[{DateTime.Now:HH:mm:ss}] LINHA {linha}: {arg}";
					listBox.Invoke((MethodInvoker)(() =>
					{
						listBox.Items.Insert(0, linhaTexto);
					}));
					if (flag && array.Length >= 2 && array[0] == 109 && array[1] == 0)
					{
						string arg2 = $"\ud83d\udea8 Detectado header 6D 00 no endereço 0x{endereco:X}\nLinha: {linha}\nBytes: {arg}";
						MessageBox.Show(arg2, "Header Detectado");
						File.AppendAllText(logPath, $"[{DateTime.Now:HH:mm:ss}] {arg2}\n\n");
					}
					lpNumberOfBytesRead = linha++;
					Thread.Sleep(1);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao monitorar endereço: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void VerificarRegistradoresApontandoParaEndereco(JogadorUI jogador, long enderecoAlvo, ListBox listBox, int tolerancia = 256)
	{
		Thread thread = new Thread(() =>
		{
			try
			{
				while (true)
				{
					uint id = (uint)Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
					IntPtr intPtr = DebuggerCheatStyle.OpenThread(74u, bInheritHandle: false, id);
					if (intPtr == IntPtr.Zero)
					{
						Thread.Sleep(500);
					}
					else
					{
						DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
						{
							string[] array = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array2 = new ulong[16]
							{
								lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
								lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
							};
							for (int i = 0; i < array.Length; i++)
							{
								long num = (long)array2[i];
								if (Math.Abs(num - enderecoAlvo) <= tolerancia)
								{
									byte[] array3 = new byte[32];
									string text = (ReadProcessMemory(jogador.HandleProcesso, new IntPtr(num), array3, array3.Length, out var _) ? string.Join(" ", array3.Select((byte b) => b.ToString("X2"))) : "??");
									string linha = $"\ud83d\udccd {array[i]} aponta para 0x{num:X} (offset: {num - enderecoAlvo})\nBytes: {text}";
									listBox.Invoke((MethodInvoker)(() =>
									{
										listBox.Items.Insert(0, linha);
									}));
								}
							}
						}
						Thread.Sleep(100);
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Erro ao verificar registradores: " + ex.Message);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool SetThreadContext(IntPtr hThread, ref DebuggerCheatStyle.CONTEXT64 lpContext);

	[DllImport("kernel32.dll", SetLastError = true)]
	public static extern bool FlushInstructionCache(IntPtr hProcess, IntPtr lpBaseAddress, uint dwSize);

	public static void AtivarHardwareBreakpoint(JogadorUI jogador, long endereco, ListBox listBox)
	{
		int processId = jogador.Client.ProcessId;
		Process proc = Process.GetProcessById(processId);
		if (!DebuggerCheatStyle.DebugActiveProcess(processId))
		{
			MessageBox.Show("Erro ao anexar debugger.");
			return;
		}
		foreach (ProcessThread thread2 in proc.Threads)
		{
			IntPtr intPtr = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)thread2.Id);
			if (!(intPtr == IntPtr.Zero))
			{
				DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
				{
					ContextFlags = 65552u
				};
				if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
				{
					lpContext.Dr0 = (ulong)endereco;
					lpContext.Dr7 = 1uL;
					SetThreadContext(intPtr, ref lpContext);
				}
			}
		}
		Thread thread = new Thread(() =>
		{
			while (true)
			{
				if (DebuggerCheatStyle.WaitForDebugEvent(out var lpDebugEvent, 1000))
				{
					if (lpDebugEvent.dwDebugEventCode == 1 && lpDebugEvent.u.Exception.ExceptionRecord.ExceptionCode == 2147483652u)
					{
						IntPtr hThread = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, lpDebugEvent.dwThreadId);
						DebuggerCheatStyle.CONTEXT64 lpContext2 = new DebuggerCheatStyle.CONTEXT64
						{
							ContextFlags = 65543u
						};
						if (DebuggerCheatStyle.GetThreadContext(hThread, ref lpContext2))
						{
							string[] nomes = new string[16]
							{
								"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
								"R10", "R11", "R12", "R13", "R14", "R15"
							};
							ulong[] array = new ulong[16]
							{
								lpContext2.Rax, lpContext2.Rbx, lpContext2.Rcx, lpContext2.Rdx, lpContext2.Rsi, lpContext2.Rdi, lpContext2.Rsp, lpContext2.Rbp, lpContext2.R8, lpContext2.R9,
								lpContext2.R10, lpContext2.R11, lpContext2.R12, lpContext2.R13, lpContext2.R14, lpContext2.R15
							};
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, $"[BREAKPOINT] Executado em 0x{endereco:X} às {DateTime.Now:HH:mm:ss}");
							}));
							int i = 0;
							while (i < nomes.Length)
							{
								byte[] array2 = new byte[64];
								if (ReadProcessMemory(proc.Handle, new IntPtr((long)array[i]), array2, array2.Length, out var lpNumberOfBytesRead) && array2.Length >= 2 && array2[0] == 109 && array2[1] == 0)
								{
									string hex = string.Join(" ", array2.Select((byte b) => b.ToString("X2")));
									listBox.Invoke((MethodInvoker)(() =>
									{
										listBox.Items.Insert(1, "\ud83d\udce6 " + nomes[i] + " aponta para pacote: " + hex);
									}));
								}
								lpNumberOfBytesRead = i++;
							}
						}
						DebuggerCheatStyle.ContinueDebugEvent((int)lpDebugEvent.dwProcessId, (int)lpDebugEvent.dwThreadId, 65538u);
					}
					else
					{
						DebuggerCheatStyle.ContinueDebugEvent((int)lpDebugEvent.dwProcessId, (int)lpDebugEvent.dwThreadId, 65538u);
					}
				}
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void AplicarHardwareBreakpointSemDebug(JogadorUI jogador, long endereco)
	{
		foreach (ProcessThread thread in Process.GetProcessById(jogador.Client.ProcessId).Threads)
		{
			IntPtr intPtr = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)thread.Id);
			if (!(intPtr == IntPtr.Zero))
			{
				DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
				{
					ContextFlags = 65552u
				};
				if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
				{
					lpContext.Dr0 = (ulong)endereco;
					lpContext.Dr7 = 1uL;
					SetThreadContext(intPtr, ref lpContext);
				}
			}
		}
	}

	public static void MonitorarRegistradoresv111(JogadorUI jogador, ListBox listBox)
	{
		int processId = jogador.Client.ProcessId;
		Process proc = Process.GetProcessById(processId);
		int threadId = proc.Threads[0].Id;
		Thread thread = new Thread(() =>
		{
			while (true)
			{
				IntPtr hThread = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)threadId);
				DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
				{
					ContextFlags = 65543u
				};
				if (DebuggerCheatStyle.GetThreadContext(hThread, ref lpContext))
				{
					string[] nomes = new string[16]
					{
						"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
						"R10", "R11", "R12", "R13", "R14", "R15"
					};
					ulong[] array = new ulong[16]
					{
						lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
						lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
					};
					int i = 0;
					while (i < nomes.Length)
					{
						byte[] array2 = new byte[64];
						if (ReadProcessMemory(proc.Handle, new IntPtr((long)array[i]), array2, array2.Length, out var lpNumberOfBytesRead) && array2.Length >= 2 && array2[0] == 109 && array2[1] == 0)
						{
							string hex = string.Join(" ", array2.Select((byte b) => b.ToString("X2")));
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, "\ud83d\udce6 " + nomes[i] + " aponta para pacote: " + hex);
							}));
						}
						lpNumberOfBytesRead = i++;
					}
				}
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void AplicarDR0NaThreadPrincipal(JogadorUI jogador, long endereco)
	{
		int id = Process.GetProcessById(jogador.Client.ProcessId).Threads[0].Id;
		IntPtr intPtr = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)id);
		if (!(intPtr == IntPtr.Zero))
		{
			DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
			{
				ContextFlags = 65552u
			};
			if (DebuggerCheatStyle.GetThreadContext(intPtr, ref lpContext))
			{
				lpContext.Dr0 = (ulong)endereco;
				SetThreadContext(intPtr, ref lpContext);
			}
		}
	}

	public static void MonitorarRegistradoresPassivamente(JogadorUI jogador, ListBox listBox)
	{
		int processId = jogador.Client.ProcessId;
		Process proc = Process.GetProcessById(processId);
		int threadId = proc.Threads[0].Id;
		Thread thread = new Thread(() =>
		{
			while (true)
			{
				IntPtr hThread = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)threadId);
				DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
				{
					ContextFlags = 65543u
				};
				if (DebuggerCheatStyle.GetThreadContext(hThread, ref lpContext))
				{
					string[] nomes = new string[16]
					{
						"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
						"R10", "R11", "R12", "R13", "R14", "R15"
					};
					ulong[] array = new ulong[16]
					{
						lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
						lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
					};
					int i = 0;
					while (i < nomes.Length)
					{
						byte[] array2 = new byte[64];
						if (ReadProcessMemory(proc.Handle, new IntPtr((long)array[i]), array2, array2.Length, out var lpNumberOfBytesRead) && array2.Length >= 2 && array2[0] == 109 && array2[1] == 0)
						{
							string hex = string.Join(" ", array2.Select((byte b) => b.ToString("X2")));
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, "\ud83d\udce6 " + nomes[i] + " aponta para pacote: " + hex);
							}));
						}
						lpNumberOfBytesRead = i++;
					}
				}
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	public static void MonitorarPacotesNosRegistradores(JogadorUI jogador, ListBox listBox)
	{
		int processId = jogador.Client.ProcessId;
		Process proc = Process.GetProcessById(processId);
		int threadId = proc.Threads[0].Id;
		Thread thread = new Thread(() =>
		{
			while (true)
			{
				IntPtr hThread = DebuggerCheatStyle.OpenThread(2032639u, bInheritHandle: false, (uint)threadId);
				DebuggerCheatStyle.CONTEXT64 lpContext = new DebuggerCheatStyle.CONTEXT64
				{
					ContextFlags = 65543u
				};
				if (DebuggerCheatStyle.GetThreadContext(hThread, ref lpContext))
				{
					string[] nomes = new string[16]
					{
						"RAX", "RBX", "RCX", "RDX", "RSI", "RDI", "RSP", "RBP", "R8", "R9",
						"R10", "R11", "R12", "R13", "R14", "R15"
					};
					ulong[] array = new ulong[16]
					{
						lpContext.Rax, lpContext.Rbx, lpContext.Rcx, lpContext.Rdx, lpContext.Rsi, lpContext.Rdi, lpContext.Rsp, lpContext.Rbp, lpContext.R8, lpContext.R9,
						lpContext.R10, lpContext.R11, lpContext.R12, lpContext.R13, lpContext.R14, lpContext.R15
					};
					int i = 0;
					while (i < nomes.Length)
					{
						byte[] array2 = new byte[64];
						if (ReadProcessMemory(proc.Handle, new IntPtr((long)array[i]), array2, array2.Length, out var lpNumberOfBytesRead) && array2.Length >= 2 && array2[0] == 109 && array2[1] == 0)
						{
							string hex = string.Join(" ", array2.Select((byte b) => b.ToString("X2")));
							listBox.Invoke((MethodInvoker)(() =>
							{
								listBox.Items.Insert(0, "\ud83d\udce6 " + nomes[i] + " aponta para pacote: " + hex);
							}));
						}
						lpNumberOfBytesRead = i++;
					}
				}
				Thread.Sleep(100);
			}
		});
		thread.IsBackground = true;
		thread.Start();
	}

	private void button21_Click(object sender, EventArgs e)
	{
	}

	public Rect NotePadLocation(IntPtr ptr)
	{
		Rect rectangle = default;
		GetWindowRect(ptr, ref rectangle);
		return rectangle;
	}

	public void movimentarBonecos(float x, float z, IntPtr hwnd)
	{
		int num = Math.Abs(NotePadLocation(hwnd).Left - NotePadLocation(hwnd).Right);
		m.ControlClickEquerdo(num - 80, 90);
		Thread.Sleep(100);
		m.WriteMultPointerFloat(att.BaseAdr, x, new int[6] { 56, 96, 11208, 48, 0, 48 });
		m.WriteMultPointerFloat(att.BaseAdr, z, new int[6] { 56, 96, 11208, 48, 0, 56 });
	}

	private void cb_seguir_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void txt_seguir_KeyDown(object sender, KeyEventArgs e)
	{
		seguir = e.KeyCode;
		txt_seguir.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void label3_Click(object sender, EventArgs e)
	{
	}

	private void button22_Click(object sender, EventArgs e)
	{
	}

	private void ModoCompacto()
	{
		foreach (JogadorUI jogadore in jogadores)
		{
			jogadore.CheckSecundario.Text = (modoCompacto ? jogadore.ClasseSigla : (jogadore.ClasseSigla + " " + jogadore.NomePersonagem));
			jogadore.RadioPrincipal.Visible = !modoCompacto;
			jogadore.PainelUI.Width = (modoCompacto ? 80 : 309);
			jogadore.PainelUI.Height = 25;
			jogadore.CheckSecundario.Location = new Point(0, 8);
		}
		flpJogadores.Width = (modoCompacto ? 40 : 320);
		flpJogadores.AutoScroll = !modoCompacto;
	}

	private void cbteclaatalho_CheckedChanged(object sender, EventArgs e)
	{
		if (cbteclaatalho.Checked)
		{
			Hotkey(15);
		}
		else
		{
			DesregistrarHotkeys();
		}
	}

	private void cbfastfly_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void button22_Click_1(object sender, EventArgs e)
	{
		JogadorUI jogadorUI = jogadores.FirstOrDefault((JogadorUI j) => j.IsPrincipal);
		jogadorUI.Packet.TeleporteTele((byte)jogadorUI.inv.FindItemByID(72926, jogadorUI.Memoria), 72926, 4301);
	}

	private void cbselectall_CheckedChanged(object sender, EventArgs e)
	{
		bool flag = cbselectall.Checked;
		foreach (JogadorUI jogadore in jogadores)
		{
			jogadore.CheckSecundario.Checked = flag;
		}
	}

	private void txt_accressep_KeyDown(object sender, KeyEventArgs e)
	{
		ressucitar = e.KeyCode;
		txt_accressep.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
	{
		Show();
		notifyIcon1.Visible = false;
		WindowState = FormWindowState.Normal;
	}

	private void Form1_Resize(object sender, EventArgs e)
	{
		if (WindowState == FormWindowState.Minimized)
		{
			Hide();
			notifyIcon1.Visible = true;
		}
		else if (WindowState == FormWindowState.Normal)
		{
			notifyIcon1.Visible = false;
		}
	}

	private void label24_Click(object sender, EventArgs e)
	{
		modoCompacto = !modoCompacto;
		ModoCompacto();
	}

	private void txt_remontarpt_KeyDown(object sender, KeyEventArgs e)
	{
		remontarpt = e.KeyCode;
		txt_remontarpt.Text = e.KeyCode.ToString() ?? "";
		SalvarTeclas();
	}

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool UnhookWindowsHookEx(IntPtr hhk);

	[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

	[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
	private static extern IntPtr GetModuleHandle(string lpModuleName);

	private void Unhook()
	{
		UnhookWindowsHookEx(hookId);
	}

	public void Msgs(string msg)
	{
		MessageBox.Show(msg ?? "");
	}

	private void button17_Click(object sender, EventArgs e)
	{
		m.ReadMultPointerInt(att.BaseAdr, att.meuid);
		_ = att.BaseAccPT;
		_ = att.BaseNumerosAccPT;
	}

	private void textBox16_KeyDown(object sender, KeyEventArgs e)
	{
		meditarr = e.KeyCode;
		textBox16.Text = e.KeyCode.ToString() ?? "";
	}

	private void LigarAutoCultivo(Memoria mamSec, IntPtr ptr)
	{
		if (mamSec != null)
		{
			int adr = 19454696;
			int adr2 = 19450780;
			int num = mamSec.ReadMultPointerInt(adr2, 28, 48, 2148);
			mamSec.WriteInt(adr, 1);
			if (num != 0)
			{
				mamSec.PostMessager(ptr, Memoria.VK.VK_F8);
			}
			mamSec.WriteInt(adr, 0);
		}
	}

	private void LigarAutoCultivoPrimario(Memoria mamSec, IntPtr ptr)
	{
		if (mamSec != null)
		{
			int adr = 19454696;
			int adr2 = 19450780;
			int num = mamSec.ReadMultPointerInt(adr2, 28, 48, 2148);
			mamSec.WriteInt(adr, 1);
			if (num != 0)
			{
				mamSec.PostMessager(ptr, Memoria.VK.VK_F8);
			}
		}
	}

	private void checkBox24_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox25_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void cb_person6a_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person6a.Items)
		{
			if (item.Name == cb_person6a.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				mam6 = new Memoria(item.ProcessId, processById);
				packet6 = new PacketSender(hHandle);
				m6 = new Memoria64(item.ProcessId, processById);
				invetoryarray6 = new ArrayInventory(m6, item.ProcessId, hHandle, processById);
				c6 = new ClientWindow("", 0, IntPtr.Zero);
				c6.Name = item.Name;
				charsec6 = processById.MainWindowHandle;
			}
		}
	}

	private void checkBox26_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void checkBox27_CheckedChanged(object sender, EventArgs e)
	{
	}

	private void Form1_FormClosing(object sender, FormClosingEventArgs e)
	{
		Environment.Exit(0);
	}

	private void FastFly(JogadorUI j, Memoria64 m, Memoria64 sec, CheckBox cb)
	{
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			_ = cb.Checked;
			Thread.Sleep(100);
		}
	}

	private void LimparPastaTemp()
	{
		string tempPath = Path.GetTempPath();
		Console.WriteLine("Limpando arquivos temporários em: " + tempPath);
		try
		{
			string[] files = Directory.GetFiles(tempPath);
			foreach (string text in files)
			{
				try
				{
					File.Delete(text);
					Console.WriteLine("Arquivo deletado: " + text);
				}
				catch (Exception ex)
				{
					Console.WriteLine("Erro ao deletar arquivo: " + text + " -> " + ex.Message);
				}
			}
			files = Directory.GetDirectories(tempPath);
			foreach (string text2 in files)
			{
				try
				{
					Directory.Delete(text2, recursive: true);
					Console.WriteLine("Pasta deletada: " + text2);
				}
				catch (Exception ex2)
				{
					Console.WriteLine("Erro ao deletar pasta: " + text2 + " -> " + ex2.Message);
				}
			}
			Console.WriteLine("Limpeza concluída.");
		}
		catch (Exception ex3)
		{
			Console.WriteLine("Erro geral: " + ex3.Message);
		}
	}

	private void AutoPot(Memoria64 m, CheckBox cb, ArrayInventory ai)
	{
		if (m == null)
		{
			return;
		}
		while (true)
		{
			if (cb.Checked)
			{
				if (ai.FindItemByID(21353, m) != -1)
				{
					ai.FindAutoPot(m, 21353, 36766);
				}
			}
			else if (ai.FindItemByID(36766, m) != -1)
			{
				ai.FindAutoPot(m, 36766, 21353);
			}
			Thread.Sleep(1000);
		}
	}

	private void RenomearClientes(ClientWindow client, bool isPrincipal)
	{
		if (client != null)
		{
			Process processById = Process.GetProcessById(client.ProcessId);
			MemFunctions.OpenProcess(client.ProcessId);
			Memoria64 memoria = new Memoria64(client.ProcessId, processById);
			long baseAdr = att.BaseAdr;
			int[] offsetlist = new int[4]
			{
				att.str,
				att.charptr,
				att.offname1,
				0
			};
			string text = memoria.ReadMultPointerString(baseAdr, 30, offsetlist);
			int classeID = memoria.ReadMultPointerInt(baseAdr, att.classeid);
			string text2 = ClasseID(classeID);
			string text3 = (isPrincipal ? "Main | " : "");
			memoria.MudarNomeJanela(text3 + text2 + " " + text);
		}
	}

	private void IniciarHookMouse()
	{
		if (hookThread == null || !hookThread.IsAlive)
		{
			hookThread = new Thread(() =>
			{
				SetHookMouseTeleporte();
				Application.Run();
			});
			hookThread.SetApartmentState(ApartmentState.STA);
			hookThread.IsBackground = true;
			hookThread.Start();
		}
	}

	[DllImport("kernel32.dll")]
	private static extern uint GetCurrentThreadId();

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool PostThreadMessage(uint idThread, uint Msg, UIntPtr wParam, IntPtr lParam);

	private void PararHookMouse()
	{
		isMouseDown = false;
		if (_hookID != IntPtr.Zero)
		{
			UnhookWindowsHookEx(_hookID);
			_hookID = IntPtr.Zero;
		}
		if (hookMouseThreadId != 0)
		{
			PostThreadMessage(hookMouseThreadId, 18u, UIntPtr.Zero, IntPtr.Zero);
		}
		if (hookThread != null && hookThread.IsAlive)
		{
			hookThread.Join(300);
		}
		hookThread = null;
		hookMouseThreadId = 0u;
	}

	private void button14_Click_1(object sender, EventArgs e)
	{
		if (button14.Text == "Ativar Bot")
		{
			JogadorUI principal = jogadores.FirstOrDefault((JogadorUI jogadorUI) => jogadorUI.IsPrincipal);
			if (principal == null)
			{
				MessageBox.Show("Selecione um personagem principal primeiro.");
				return;
			}
			Hotkey(14);
			Hotkey(777);
			IniciarHookMouse();
			secundariosAtivos = true;
			foreach (JogadorUI jogador in jogadores.Where((JogadorUI jogadorUI) => jogadorUI.CheckSecundario.Checked))
			{
				RenomearClientes(jogador.Client, jogador.IsPrincipal);
				Thread thread = new Thread(() =>
				{
					AutoPot(jogador.Memoria, cb_autopot, jogador.inv);
				});
				thread.IsBackground = true;
				thread.Start();
			}
			Thread thread2 = new Thread(() =>
			{
				AutoRecall(principal, principal.Memoria, principal.Memoria, principal.Packet, cb_autorecall);
			});
			thread2.IsBackground = true;
			thread2.Start();
			foreach (JogadorUI secundario in jogadores.Where((JogadorUI jogadorUI) => !jogadorUI.IsPrincipal && jogadorUI.CheckSecundario.Checked))
			{
				Thread thread3 = new Thread(() =>
				{
					AutoCura(secundario, principal.Memoria, secundario.Memoria, secundario.Packet, cbautocura);
				});
				thread3.IsBackground = true;
				thread3.Start();
				Thread thread4 = new Thread(() =>
				{
					FastFly(secundario, principal.Memoria, secundario.Memoria, cbfastfly);
				});
				thread4.IsBackground = true;
				thread4.Start();
				Thread thread5 = new Thread(() =>
				{
					PegarQuest1(secundario, principal.Memoria, secundario.Memoria, secundario.Packet, secundario.CharSec, secundario.CheckSecundario);
				});
				thread5.IsBackground = true;
				thread5.Start();
				Thread thread6 = new Thread(() =>
				{
					AutoRecall(secundario, principal.Memoria, secundario.Memoria, secundario.Packet, cb_autorecall);
				});
				thread6.IsBackground = true;
				thread6.Start();
			}
			foreach (JogadorUI j in jogadores.Where((JogadorUI jogadorUI) => !jogadorUI.IsPrincipal && jogadorUI.CheckSecundario.Checked))
			{
				acceptrecal = true;
				Thread thread7 = new Thread(() =>
				{
					AceitarGrupoAutomatico(j, principal.Memoria, jogadores, cb_autopt);
				});
				thread7.IsBackground = true;
				thread7.Start();
			}
			InitializeMouseTeleporteHandler(principal, jogadores, cb_autotele);
			cbfastfly.Checked = true;
			cb_autopot.Checked = true;
			cb_remontar.Checked = true;
			cb_autorecall.Checked = true;
			cb_resscomep.Checked = true;
			if (rbmodo1atkHook.Checked)
			{
				foreach (JogadorUI jogador2 in jogadores.Where((JogadorUI jogadorUI) => !jogadorUI.IsPrincipal && jogadorUI.CheckSecundario.Checked))
				{
					Thread thread8 = new Thread(() =>
					{
						PegarTG(jogador2, principal.Memoria, jogador2.Memoria, cb_autotg, jogador2.Packet);
					});
					thread8.IsBackground = true;
					thread8.Start();
					Thread thread9 = new Thread(() =>
					{
						Outrasacoes(jogador2, jogador2.Memoria, principal.Memoria, jogador2.Packet, cb_ress, cb_pular);
					});
					thread9.IsBackground = true;
					thread9.Start();
				}
				cb_skilldaimon.Checked = true;
				cb_pegaritem.Checked = true;
				cb_autopt.Checked = true;
				cb_autotele.Checked = true;
				cb_seguir.Checked = true;
				cb_autotg.Checked = true;
				cb_autoquest.Checked = true;
				Hotkey(1);
				Hotkey(2);
				Hotkey(3);
				Hotkey(4);
				Hotkey(5);
				Hotkey(6);
				Hotkey(7);
				Hotkey(12);
				Hotkey(13);
			}
			if (rbmodo2atkKey.Checked)
			{
				foreach (JogadorUI jogador3 in jogadores.Where((JogadorUI jogadorUI) => !jogadorUI.IsPrincipal && jogadorUI.CheckSecundario.Checked))
				{
					Thread thread10 = new Thread(() =>
					{
						BotSeguir(jogador3, principal.Memoria, jogador3.Memoria, jogador3.Packet, jogador3.CharSec, cb_ress, cb_autotg, cb_seguir, cbstartstop);
					});
					thread10.IsBackground = true;
					thread10.Start();
				}
				cb_autopt.Checked = true;
				cb_autotele.Checked = true;
				cb_seguir.Checked = true;
				cb_autotg.Checked = true;
				cb_autoquest.Checked = true;
				Hotkey(6);
				Hotkey(7);
				Hotkey(8);
				Hotkey(9);
				Hotkey(10);
				Hotkey(11);
				Hotkey(13);
			}
			button14.Text = "Desativar Bot";
			Thread thread11 = new Thread(ligarUseItem);
			thread11.IsBackground = true;
			thread11.Start();
			BotcheckSeguirSecs = true;
		}
		else
		{
			secundariosAtivos = false;
			BotcheckSeguirSecs = false;
			tpThreadRunning = false;
			isMouseDown = false;
			PararHookMouse();
			for (int num = 1; num <= 14; num++)
			{
				UnhookHotKeys(num);
			}
			UnhookHotKeys(777);
			button14.Text = "Ativar Bot";
		}
	}

	private void button16_Click(object sender, EventArgs e)
	{
	}

	private void Form1_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			X = Left - Control.MousePosition.X;
			Y = Top - Control.MousePosition.Y;
		}
	}

	private void Form1_MouseMove(object sender, MouseEventArgs e)
	{
		if (e.Button == MouseButtons.Left)
		{
			Left = X + Control.MousePosition.X;
			Top = Y + Control.MousePosition.Y;
		}
	}

	private void cb_person3_SelectedIndexChanged(object sender, EventArgs e)
	{
		foreach (ClientWindow item in cb_person3.Items)
		{
			if (item.Name == cb_person3.SelectedItem.ToString())
			{
				Process processById = Process.GetProcessById(item.ProcessId);
				IntPtr hHandle = MemFunctions.OpenProcess(item.ProcessId);
				mam3 = new Memoria(item.ProcessId, processById);
				packet3 = new PacketSender(hHandle);
				m3 = new Memoria64(item.ProcessId, processById);
				invetoryarray3 = new ArrayInventory(m3, item.ProcessId, hHandle, processById);
				c3 = new ClientWindow("", 0, IntPtr.Zero);
				c3.Name = item.Name;
				charsec3 = processById.MainWindowHandle;
			}
		}
	}

	private void cb_person3_DropDown(object sender, EventArgs e)
	{
		cb_person3.Items.Clear();
		encotrarProcesso = new EncotrarProcesso();
		foreach (ClientWindow clientWindow in encotrarProcesso.ClientWindows)
		{
			if (c1 != null && c2 != null && c3 != null && !clientWindow.ToString().Contains(c1.Name) && !clientWindow.ToString().Contains(c2.Name) && !clientWindow.ToString().Contains(c3.Name))
			{
				cb_person3.Items.Add(clientWindow);
			}
		}
	}

	private void button13_Click(object sender, EventArgs e)
	{
		int num = Math.Abs(NotePadLocation().Left - NotePadLocation().Right);
		mam.ControlClickEquerdo(num - 60, 120);
		Thread.Sleep(50);
	}

	private void comboBox6_DropDown(object sender, EventArgs e)
	{
		comboBox6.Items.Clear();
		listplayer.ListMobs();
		foreach (ListMob listMob in listplayer.listMobs)
		{
			if (listMob.NameMob != "")
			{
				comboBox6.Items.Add(listMob.IDMob);
			}
		}
	}

	private void button14_Click(object sender, EventArgs e)
	{
		packet.teleportarDGNirvana123();
	}

	private void AceitarGrupoAutomatico(JogadorUI k, Memoria64 princ, List<JogadorUI> jogadores, CheckBox cb)
	{
		while (acceptrecal && k.CheckSecundario.Checked)
		{
			int idplayer = princ.ReadMultPointerInt(att.BaseAdr, att.meuid);
			long baseAccPT = att.BaseAccPT;
			long baseNumerosAccPT = att.BaseNumerosAccPT;
			if (cb.Checked)
			{
				foreach (JogadorUI item in jogadores.Where((JogadorUI j) => !j.IsPrincipal && j.CheckSecundario.Checked))
				{
					if (item.Memoria.ReadMultPointerInt(att.BaseAdr, att.countPT) <= 0 && item.Memoria.ReadInt(baseAccPT) == 1)
					{
						int numero = item.Memoria.ReadMultPointerInt(baseNumerosAccPT, att.accPTnumeros);
						item.Packet.accPT(idplayer, numero);
						Thread.Sleep(100);
					}
				}
			}
			Thread.Sleep(100);
		}
	}

	public bool ChecarDistancia(Memoria64 princ, Memoria64 sec, bool a)
	{
		long baseAdr = att.BaseAdr;
		int str = att.str;
		int charptr = att.charptr;
		float num = princ.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 72 });
		float num2 = princ.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 76 });
		float z = princ.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 80 });
		float x = sec.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 72 });
		float y = sec.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 76 });
		float z2 = sec.ReadMultPointerFloat(baseAdr, new int[3] { str, charptr, 80 });
		if (Distancia(num, num2, z, x, y, z2) <= 5f)
		{
			return true;
		}
		return false;
	}

	public float Distancia(float x, float y, float z, float x1, float y1, float z1)
	{
		return (float)Math.Sqrt((x - x1) * (x - x1) + (y - y1) * (y - y1) + (z - z1) * (z - z1));
	}

	private void FecharTelaNPC(Memoria64 sec, IntPtr ptr)
	{
		for (int i = 0; i < 10; i++)
		{
			sec.PostMessager4(ptr, Memoria64.VK.VK_ESCAPE);
			Thread.Sleep(100);
		}
	}

	private void PegarQuest1(JogadorUI j, Memoria64 princ, Memoria64 sec, PacketSender pks, IntPtr h, CheckBox cbquest)
	{
		while (secundariosAtivos && j.CheckSecundario.Checked)
		{
			if (cbquest.Checked)
			{
				int num = princ.ReadMultPointerInt(att.BaseAdrtelinhanpc, att.telinhanpc);
				if (ChecarDistancia(princ, sec, a: true))
				{
					if (princ.ReadMultPointerByte(att.BaseAdrtelinhanpc, att.telinhanpc) != 0)
					{
						List<int> lista1 = new List<int>();
						QustIDs(princ).ForEach((QustID a) =>
						{
							lista1.Add(a.ADR);
						});
						while (sec.ReadMultPointerByte(att.BaseAdrtelinhanpc, att.telinhanpc) == 0)
						{
							pks.DialogNPC(princ.ReadMultPointerInt(att.BaseAdr, att.tg));
							Thread.Sleep(200);
						}
						FecharTelaNPC(sec, h);
						while (num == 1)
						{
							num = princ.ReadMultPointerInt(att.BaseAdrtelinhanpc, att.telinhanpc);
							Thread.Sleep(200);
						}
						Thread.Sleep(300);
						List<int> lista2 = new List<int>();
						QustIDs(princ).ForEach((QustID a) =>
						{
							lista2.Add(a.ADR);
						});
						HashSet<int> hashSet = new HashSet<int>(lista1);
						HashSet<int> hashSet2 = new HashSet<int>(lista2);
						IEnumerable<int> enumerable = hashSet2.Except(hashSet);
						IEnumerable<int> enumerable2 = hashSet.Except(hashSet2);
						foreach (int item in enumerable)
						{
							pks.acceptQuest(item);
							Thread.Sleep(200);
							sec.PostMessager4(h, Memoria64.VK.VK_y);
						}
						Thread.Sleep(200);
						foreach (int item2 in enumerable2)
						{
							pks.EntregarQuest(item2);
							Thread.Sleep(200);
							sec.PostMessager4(h, Memoria64.VK.VK_y);
						}
						chekquest = false;
					}
					else
					{
						chekquest = true;
					}
				}
			}
			Thread.Sleep(100);
		}
	}

	public List<QustID> QustIDs(Memoria64 mPrincipal)
	{
		List<QustID> list = new List<QustID>();
		for (int i = 0; i < 500; i++)
		{
			QustID qustID = new QustID();
			qustID.ADR = mPrincipal.ReadMultPointer2Bytes(att.BaseAdr, new int[5]
			{
				56,
				120,
				11816,
				16,
				8 + i * 40
			});
			if (qustID.ADR != 0)
			{
				list.Add(qustID);
			}
		}
		return list;
	}

	private void comboBox7_DropDown(object sender, EventArgs e)
	{
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Auto_Target.Form1));
		this.comboBox1 = new System.Windows.Forms.ComboBox();
		this.label2 = new System.Windows.Forms.Label();
		this.checkBox1 = new System.Windows.Forms.CheckBox();
		this.button1 = new System.Windows.Forms.Button();
		this.button2 = new System.Windows.Forms.Button();
		this.comboBox2 = new System.Windows.Forms.ComboBox();
		this.textBox1 = new System.Windows.Forms.TextBox();
		this.button3 = new System.Windows.Forms.Button();
		this.button4 = new System.Windows.Forms.Button();
		this.button5 = new System.Windows.Forms.Button();
		this.comboBox3 = new System.Windows.Forms.ComboBox();
		this.button6 = new System.Windows.Forms.Button();
		this.checkBox2 = new System.Windows.Forms.CheckBox();
		this.checkBox3 = new System.Windows.Forms.CheckBox();
		this.textBox3 = new System.Windows.Forms.TextBox();
		this.textBox4 = new System.Windows.Forms.TextBox();
		this.textBox2 = new System.Windows.Forms.TextBox();
		this.button7 = new System.Windows.Forms.Button();
		this.checkBox4 = new System.Windows.Forms.CheckBox();
		this.button8 = new System.Windows.Forms.Button();
		this.textBox5 = new System.Windows.Forms.TextBox();
		this.checkBox5 = new System.Windows.Forms.CheckBox();
		this.label1 = new System.Windows.Forms.Label();
		this.checkBox6 = new System.Windows.Forms.CheckBox();
		this.comboBox4 = new System.Windows.Forms.ComboBox();
		this.comboBox5 = new System.Windows.Forms.ComboBox();
		this.checkBox7 = new System.Windows.Forms.CheckBox();
		this.checkBox8 = new System.Windows.Forms.CheckBox();
		this.textBox6 = new System.Windows.Forms.TextBox();
		this.textBox7 = new System.Windows.Forms.TextBox();
		this.checkBox9 = new System.Windows.Forms.CheckBox();
		this.tg = new System.Windows.Forms.CheckBox();
		this.button9 = new System.Windows.Forms.Button();
		this.checkBox10 = new System.Windows.Forms.CheckBox();
		this.button10 = new System.Windows.Forms.Button();
		this.comboBox6 = new System.Windows.Forms.ComboBox();
		this.cb_autopt = new System.Windows.Forms.CheckBox();
		this.cb_person2 = new System.Windows.Forms.ComboBox();
		this.cb_person1 = new System.Windows.Forms.ComboBox();
		this.checkBox12 = new System.Windows.Forms.CheckBox();
		this.cb_autotele = new System.Windows.Forms.CheckBox();
		this.button15 = new System.Windows.Forms.Button();
		this.label13 = new System.Windows.Forms.Label();
		this.checkBox22 = new System.Windows.Forms.CheckBox();
		this.cb_person6 = new System.Windows.Forms.ComboBox();
		this.cb_person4 = new System.Windows.Forms.ComboBox();
		this.cb_person3 = new System.Windows.Forms.ComboBox();
		this.button11 = new System.Windows.Forms.Button();
		this.label16 = new System.Windows.Forms.Label();
		this.label15 = new System.Windows.Forms.Label();
		this.textBox13 = new System.Windows.Forms.TextBox();
		this.label12 = new System.Windows.Forms.Label();
		this.textBox11 = new System.Windows.Forms.TextBox();
		this.checkBox18 = new System.Windows.Forms.CheckBox();
		this.checkBox17 = new System.Windows.Forms.CheckBox();
		this.checkBox16 = new System.Windows.Forms.CheckBox();
		this.checkBox15 = new System.Windows.Forms.CheckBox();
		this.checkBox14 = new System.Windows.Forms.CheckBox();
		this.checkBox13 = new System.Windows.Forms.CheckBox();
		this.checkBox23 = new System.Windows.Forms.CheckBox();
		this.label14 = new System.Windows.Forms.Label();
		this.textBox12 = new System.Windows.Forms.TextBox();
		this.checkBox21 = new System.Windows.Forms.CheckBox();
		this.cb_buff = new System.Windows.Forms.CheckBox();
		this.cb_attack = new System.Windows.Forms.CheckBox();
		this.label7 = new System.Windows.Forms.Label();
		this.textBox10 = new System.Windows.Forms.TextBox();
		this.label6 = new System.Windows.Forms.Label();
		this.textBox9 = new System.Windows.Forms.TextBox();
		this.label5 = new System.Windows.Forms.Label();
		this.textBox8 = new System.Windows.Forms.TextBox();
		this.label8 = new System.Windows.Forms.Label();
		this.panel1 = new System.Windows.Forms.Panel();
		this.panel2 = new System.Windows.Forms.Panel();
		this.panel3 = new System.Windows.Forms.Panel();
		this.label17 = new System.Windows.Forms.Label();
		this.button12 = new System.Windows.Forms.Button();
		this.textBox14 = new System.Windows.Forms.TextBox();
		this.cb_person10 = new System.Windows.Forms.ComboBox();
		this.cb_person7 = new System.Windows.Forms.ComboBox();
		this.cb_person9 = new System.Windows.Forms.ComboBox();
		this.cb_person6a = new System.Windows.Forms.ComboBox();
		this.cb_person8 = new System.Windows.Forms.ComboBox();
		this.cb_ress = new System.Windows.Forms.CheckBox();
		this.button13 = new System.Windows.Forms.Button();
		this.textBox15 = new System.Windows.Forms.TextBox();
		this.cb_autotg = new System.Windows.Forms.CheckBox();
		this.button14 = new System.Windows.Forms.Button();
		this.checkBox24 = new System.Windows.Forms.CheckBox();
		this.button16 = new System.Windows.Forms.Button();
		this.checkBox25 = new System.Windows.Forms.CheckBox();
		this.label23 = new System.Windows.Forms.Label();
		this.label24 = new System.Windows.Forms.Label();
		this.cb_seguir = new System.Windows.Forms.CheckBox();
		this.checkBox27 = new System.Windows.Forms.CheckBox();
		this.textBox16 = new System.Windows.Forms.TextBox();
		this.button17 = new System.Windows.Forms.Button();
		this.label3 = new System.Windows.Forms.Label();
		this.groupBox1 = new System.Windows.Forms.GroupBox();
		this.cb_autoquest = new System.Windows.Forms.CheckBox();
		this.panel4 = new System.Windows.Forms.Panel();
		this.label4 = new System.Windows.Forms.Label();
		this.button18 = new System.Windows.Forms.Button();
		this.button19 = new System.Windows.Forms.Button();
		this.cbx_person9 = new System.Windows.Forms.CheckBox();
		this.cbx_person8 = new System.Windows.Forms.CheckBox();
		this.cbx_person7 = new System.Windows.Forms.CheckBox();
		this.cbx_person6 = new System.Windows.Forms.CheckBox();
		this.cbx_person5 = new System.Windows.Forms.CheckBox();
		this.cbx_person4 = new System.Windows.Forms.CheckBox();
		this.cbx_person3 = new System.Windows.Forms.CheckBox();
		this.cbx_person2 = new System.Windows.Forms.CheckBox();
		this.cbx_person1 = new System.Windows.Forms.CheckBox();
		this.cb_autof12 = new System.Windows.Forms.CheckBox();
		this.txt_bufar = new System.Windows.Forms.TextBox();
		this.label33 = new System.Windows.Forms.Label();
		this.txt_atacar = new System.Windows.Forms.TextBox();
		this.label9 = new System.Windows.Forms.Label();
		this.txt_meditar = new System.Windows.Forms.TextBox();
		this.label10 = new System.Windows.Forms.Label();
		this.txt_autof12 = new System.Windows.Forms.TextBox();
		this.label11 = new System.Windows.Forms.Label();
		this.txt_cataritem = new System.Windows.Forms.TextBox();
		this.label18 = new System.Windows.Forms.Label();
		this.cb_pegaritem = new System.Windows.Forms.CheckBox();
		this.txt_autopt = new System.Windows.Forms.TextBox();
		this.label19 = new System.Windows.Forms.Label();
		this.txt_skilldaimon = new System.Windows.Forms.TextBox();
		this.label20 = new System.Windows.Forms.Label();
		this.cb_skilldaimon = new System.Windows.Forms.CheckBox();
		this.rbmodo1atkHook = new System.Windows.Forms.RadioButton();
		this.rbmodo2atkKey = new System.Windows.Forms.RadioButton();
		this.txt_teleportar = new System.Windows.Forms.TextBox();
		this.label21 = new System.Windows.Forms.Label();
		this.cbautocura = new System.Windows.Forms.CheckBox();
		this.cbfastfly = new System.Windows.Forms.CheckBox();
		this.button20 = new System.Windows.Forms.Button();
		this.button21 = new System.Windows.Forms.Button();
		this.cb_autopot = new System.Windows.Forms.CheckBox();
		this.cb_remontar = new System.Windows.Forms.CheckBox();
		this.txt_remontarpt = new System.Windows.Forms.TextBox();
		this.label25 = new System.Windows.Forms.Label();
		this.txt_seguir = new System.Windows.Forms.TextBox();
		this.label22 = new System.Windows.Forms.Label();
		this.cbstartstop = new System.Windows.Forms.CheckBox();
		this.cbataqueautomatico = new System.Windows.Forms.CheckBox();
		this.label26 = new System.Windows.Forms.Label();
		this.listBoxPrimario = new System.Windows.Forms.ListBox();
		this.listBoxSecundario = new System.Windows.Forms.ListBox();
		this.listBox1 = new System.Windows.Forms.ListBox();
		this.flpJogadores = new System.Windows.Forms.FlowLayoutPanel();
		this.label27 = new System.Windows.Forms.Label();
		this.cbteclaatalho = new System.Windows.Forms.CheckBox();
		this.cb_pular = new System.Windows.Forms.CheckBox();
		this.button22 = new System.Windows.Forms.Button();
		this.cbselectall = new System.Windows.Forms.CheckBox();
		this.txt_accressep = new System.Windows.Forms.TextBox();
		this.label28 = new System.Windows.Forms.Label();
		this.cb_autorecall = new System.Windows.Forms.CheckBox();
		this.cb_resscomep = new System.Windows.Forms.CheckBox();
		this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
		this.panel3.SuspendLayout();
		this.groupBox1.SuspendLayout();
		this.panel4.SuspendLayout();
		base.SuspendLayout();
		this.comboBox1.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.comboBox1.ForeColor = System.Drawing.Color.White;
		this.comboBox1.FormattingEnabled = true;
		this.comboBox1.Location = new System.Drawing.Point(17, 39);
		this.comboBox1.Name = "comboBox1";
		this.comboBox1.Size = new System.Drawing.Size(152, 25);
		this.comboBox1.TabIndex = 0;
		this.comboBox1.DropDown += new System.EventHandler(this.comboBox1_DropDown);
		this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
		this.label2.AutoSize = true;
		this.label2.Font = new System.Drawing.Font("Segoe UI Black", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label2.ForeColor = System.Drawing.Color.Cyan;
		this.label2.Location = new System.Drawing.Point(127, 502);
		this.label2.Name = "label2";
		this.label2.Size = new System.Drawing.Size(142, 13);
		this.label2.TabIndex = 3;
		this.label2.Text = "© Copyright | By:LUTOBI";
		this.checkBox1.AutoSize = true;
		this.checkBox1.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox1.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox1.Location = new System.Drawing.Point(1625, 260);
		this.checkBox1.Name = "checkBox1";
		this.checkBox1.Size = new System.Drawing.Size(142, 17);
		this.checkBox1.TabIndex = 4;
		this.checkBox1.Text = "Enviar Grupo para Todos";
		this.checkBox1.UseVisualStyleBackColor = false;
		this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button1.ForeColor = System.Drawing.Color.White;
		this.button1.Location = new System.Drawing.Point(883, 190);
		this.button1.Name = "button1";
		this.button1.Size = new System.Drawing.Size(129, 30);
		this.button1.TabIndex = 5;
		this.button1.Text = "Search chars";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new System.EventHandler(this.button1_Click);
		this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button2.ForeColor = System.Drawing.Color.Cyan;
		this.button2.Location = new System.Drawing.Point(1644, 254);
		this.button2.Name = "button2";
		this.button2.Size = new System.Drawing.Size(69, 23);
		this.button2.TabIndex = 7;
		this.button2.Text = "Send Group 1P";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new System.EventHandler(this.button2_Click);
		this.comboBox2.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBox2.ForeColor = System.Drawing.Color.Cyan;
		this.comboBox2.FormattingEnabled = true;
		this.comboBox2.Location = new System.Drawing.Point(1620, 256);
		this.comboBox2.Name = "comboBox2";
		this.comboBox2.Size = new System.Drawing.Size(117, 21);
		this.comboBox2.TabIndex = 8;
		this.comboBox2.DropDown += new System.EventHandler(this.comboBox2_DropDown);
		this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
		this.textBox1.Location = new System.Drawing.Point(1685, 257);
		this.textBox1.Name = "textBox1";
		this.textBox1.Size = new System.Drawing.Size(10, 20);
		this.textBox1.TabIndex = 10;
		this.textBox1.Visible = false;
		this.button3.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
		this.button3.FlatAppearance.BorderSize = 0;
		this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button3.ForeColor = System.Drawing.Color.White;
		this.button3.Location = new System.Drawing.Point(227, 0);
		this.button3.Name = "button3";
		this.button3.Size = new System.Drawing.Size(40, 28);
		this.button3.TabIndex = 19;
		this.button3.Text = "╳";
		this.button3.UseVisualStyleBackColor = false;
		this.button3.Click += new System.EventHandler(this.button3_Click);
		this.button4.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
		this.button4.FlatAppearance.BorderSize = 0;
		this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button4.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.button4.ForeColor = System.Drawing.Color.White;
		this.button4.Location = new System.Drawing.Point(189, 0);
		this.button4.Name = "button4";
		this.button4.Size = new System.Drawing.Size(40, 28);
		this.button4.TabIndex = 20;
		this.button4.Text = "―";
		this.button4.UseVisualStyleBackColor = false;
		this.button4.Click += new System.EventHandler(this.button4_Click);
		this.button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button5.ForeColor = System.Drawing.Color.Cyan;
		this.button5.Location = new System.Drawing.Point(1624, 254);
		this.button5.Name = "button5";
		this.button5.Size = new System.Drawing.Size(109, 23);
		this.button5.TabIndex = 14;
		this.button5.Text = "Search chars";
		this.button5.UseVisualStyleBackColor = true;
		this.button5.Visible = false;
		this.button5.Click += new System.EventHandler(this.button5_Click);
		this.comboBox3.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBox3.ForeColor = System.Drawing.Color.Cyan;
		this.comboBox3.FormattingEnabled = true;
		this.comboBox3.Location = new System.Drawing.Point(1624, 256);
		this.comboBox3.Name = "comboBox3";
		this.comboBox3.Size = new System.Drawing.Size(109, 21);
		this.comboBox3.TabIndex = 13;
		this.comboBox3.Visible = false;
		this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
		this.button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button6.ForeColor = System.Drawing.Color.Cyan;
		this.button6.Location = new System.Drawing.Point(1665, 254);
		this.button6.Name = "button6";
		this.button6.Size = new System.Drawing.Size(27, 23);
		this.button6.TabIndex = 15;
		this.button6.Text = "AutoPath";
		this.button6.UseVisualStyleBackColor = true;
		this.button6.Visible = false;
		this.button6.Click += new System.EventHandler(this.button6_Click);
		this.checkBox2.AutoSize = true;
		this.checkBox2.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox2.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox2.Location = new System.Drawing.Point(1608, 260);
		this.checkBox2.Name = "checkBox2";
		this.checkBox2.Size = new System.Drawing.Size(177, 17);
		this.checkBox2.TabIndex = 16;
		this.checkBox2.Text = "Expulsar Todos do Grupo (Líder)";
		this.checkBox2.UseVisualStyleBackColor = false;
		this.checkBox3.AutoSize = true;
		this.checkBox3.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox3.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox3.Location = new System.Drawing.Point(1593, 260);
		this.checkBox3.Name = "checkBox3";
		this.checkBox3.Size = new System.Drawing.Size(206, 17);
		this.checkBox3.TabIndex = 17;
		this.checkBox3.Text = "Entrar Na DG Rebeldes Celestes(BOT)";
		this.checkBox3.UseVisualStyleBackColor = false;
		this.textBox3.Location = new System.Drawing.Point(1669, 257);
		this.textBox3.Name = "textBox3";
		this.textBox3.Size = new System.Drawing.Size(20, 20);
		this.textBox3.TabIndex = 19;
		this.textBox3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox3_KeyDown);
		this.textBox4.Location = new System.Drawing.Point(1669, 257);
		this.textBox4.Name = "textBox4";
		this.textBox4.Size = new System.Drawing.Size(20, 20);
		this.textBox4.TabIndex = 20;
		this.textBox4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox4_KeyDown);
		this.textBox2.Location = new System.Drawing.Point(1669, 257);
		this.textBox2.Name = "textBox2";
		this.textBox2.Size = new System.Drawing.Size(20, 20);
		this.textBox2.TabIndex = 18;
		this.textBox2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox2_KeyDown);
		this.button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button7.ForeColor = System.Drawing.Color.Cyan;
		this.button7.Location = new System.Drawing.Point(1674, 254);
		this.button7.Name = "button7";
		this.button7.Size = new System.Drawing.Size(10, 23);
		this.button7.TabIndex = 21;
		this.button7.Text = "Expulsar All do Grupo";
		this.button7.UseVisualStyleBackColor = true;
		this.button7.Click += new System.EventHandler(this.button7_Click);
		this.checkBox4.AutoSize = true;
		this.checkBox4.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox4.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox4.Location = new System.Drawing.Point(1679, 260);
		this.checkBox4.Name = "checkBox4";
		this.checkBox4.Size = new System.Drawing.Size(34, 17);
		this.checkBox4.TabIndex = 22;
		this.checkBox4.Text = "txt";
		this.checkBox4.UseVisualStyleBackColor = false;
		this.checkBox4.CheckedChanged += new System.EventHandler(this.checkBox4_CheckedChanged);
		this.button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button8.ForeColor = System.Drawing.Color.Cyan;
		this.button8.Location = new System.Drawing.Point(1679, 254);
		this.button8.Name = "button8";
		this.button8.Size = new System.Drawing.Size(10, 23);
		this.button8.TabIndex = 23;
		this.button8.Text = "Search chars";
		this.button8.UseVisualStyleBackColor = true;
		this.button8.Click += new System.EventHandler(this.button8_Click);
		this.textBox5.Location = new System.Drawing.Point(1674, 257);
		this.textBox5.Name = "textBox5";
		this.textBox5.Size = new System.Drawing.Size(10, 20);
		this.textBox5.TabIndex = 24;
		this.checkBox5.AutoSize = true;
		this.checkBox5.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox5.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox5.Location = new System.Drawing.Point(1679, 260);
		this.checkBox5.Name = "checkBox5";
		this.checkBox5.Size = new System.Drawing.Size(34, 17);
		this.checkBox5.TabIndex = 25;
		this.checkBox5.Text = "txt";
		this.checkBox5.UseVisualStyleBackColor = false;
		this.label1.AutoSize = true;
		this.label1.ForeColor = System.Drawing.Color.Cyan;
		this.label1.Location = new System.Drawing.Point(1666, 264);
		this.label1.Name = "label1";
		this.label1.Size = new System.Drawing.Size(61, 13);
		this.label1.TabIndex = 26;
		this.label1.Text = "TargetID ->";
		this.checkBox6.AutoSize = true;
		this.checkBox6.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox6.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox6.Location = new System.Drawing.Point(1639, 260);
		this.checkBox6.Name = "checkBox6";
		this.checkBox6.Size = new System.Drawing.Size(115, 17);
		this.checkBox6.TabIndex = 27;
		this.checkBox6.Text = "Selecionar AimBOT";
		this.checkBox6.UseVisualStyleBackColor = false;
		this.comboBox4.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBox4.ForeColor = System.Drawing.Color.Cyan;
		this.comboBox4.FormattingEnabled = true;
		this.comboBox4.Items.AddRange(new object[5] { "Cabeça", "Metade do Corpo", "Pé", "Gigante", "Modo Gravação" });
		this.comboBox4.Location = new System.Drawing.Point(1633, 256);
		this.comboBox4.Name = "comboBox4";
		this.comboBox4.Size = new System.Drawing.Size(91, 21);
		this.comboBox4.TabIndex = 28;
		this.comboBox5.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBox5.ForeColor = System.Drawing.Color.Cyan;
		this.comboBox5.FormattingEnabled = true;
		this.comboBox5.Items.AddRange(new object[5] { "Cabeça", "Metade do Corpo", "Pé", "Gigante", "Modo Gravação" });
		this.comboBox5.Location = new System.Drawing.Point(1633, 256);
		this.comboBox5.Name = "comboBox5";
		this.comboBox5.Size = new System.Drawing.Size(91, 21);
		this.comboBox5.TabIndex = 30;
		this.checkBox7.AutoSize = true;
		this.checkBox7.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox7.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox7.Location = new System.Drawing.Point(1630, 260);
		this.checkBox7.Name = "checkBox7";
		this.checkBox7.Size = new System.Drawing.Size(132, 17);
		this.checkBox7.TabIndex = 29;
		this.checkBox7.Text = "Selecionar AimBOT My";
		this.checkBox7.UseVisualStyleBackColor = false;
		this.checkBox8.AutoSize = true;
		this.checkBox8.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox8.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox8.Location = new System.Drawing.Point(1671, 260);
		this.checkBox8.Name = "checkBox8";
		this.checkBox8.Size = new System.Drawing.Size(51, 17);
		this.checkBox8.TabIndex = 31;
		this.checkBox8.Text = "Name";
		this.checkBox8.UseVisualStyleBackColor = false;
		this.textBox6.Location = new System.Drawing.Point(1684, 257);
		this.textBox6.Name = "textBox6";
		this.textBox6.Size = new System.Drawing.Size(10, 20);
		this.textBox6.TabIndex = 32;
		this.textBox7.Location = new System.Drawing.Point(1646, 257);
		this.textBox7.Name = "textBox7";
		this.textBox7.Size = new System.Drawing.Size(65, 20);
		this.textBox7.TabIndex = 33;
		this.checkBox9.AutoSize = true;
		this.checkBox9.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox9.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox9.Location = new System.Drawing.Point(1673, 260);
		this.checkBox9.Name = "checkBox9";
		this.checkBox9.Size = new System.Drawing.Size(46, 17);
		this.checkBox9.TabIndex = 34;
		this.checkBox9.Text = "RGB";
		this.checkBox9.UseVisualStyleBackColor = false;
		this.checkBox9.CheckedChanged += new System.EventHandler(this.checkBox9_CheckedChanged);
		this.tg.AutoSize = true;
		this.tg.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.tg.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.tg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.tg.ForeColor = System.Drawing.Color.Cyan;
		this.tg.Location = new System.Drawing.Point(1665, 260);
		this.tg.Name = "tg";
		this.tg.Size = new System.Drawing.Size(62, 17);
		this.tg.TabIndex = 35;
		this.tg.Text = "TG Prox";
		this.tg.UseVisualStyleBackColor = false;
		this.tg.CheckedChanged += new System.EventHandler(this.tg_CheckedChanged);
		this.button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button9.ForeColor = System.Drawing.Color.Cyan;
		this.button9.Location = new System.Drawing.Point(1652, 254);
		this.button9.Name = "button9";
		this.button9.Size = new System.Drawing.Size(53, 23);
		this.button9.TabIndex = 36;
		this.button9.Text = "Search chars";
		this.button9.UseVisualStyleBackColor = true;
		this.button9.Click += new System.EventHandler(this.button9_Click);
		this.checkBox10.AutoSize = true;
		this.checkBox10.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox10.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox10.Location = new System.Drawing.Point(1670, 260);
		this.checkBox10.Name = "checkBox10";
		this.checkBox10.Size = new System.Drawing.Size(53, 17);
		this.checkBox10.TabIndex = 37;
		this.checkBox10.Text = "Follow";
		this.checkBox10.UseVisualStyleBackColor = false;
		this.button10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button10.ForeColor = System.Drawing.Color.Cyan;
		this.button10.Location = new System.Drawing.Point(1628, 247);
		this.button10.Name = "button10";
		this.button10.Size = new System.Drawing.Size(101, 30);
		this.button10.TabIndex = 38;
		this.button10.Text = "Vamos Farmar!";
		this.button10.UseVisualStyleBackColor = true;
		this.comboBox6.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.comboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBox6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.comboBox6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.comboBox6.ForeColor = System.Drawing.Color.Cyan;
		this.comboBox6.FormattingEnabled = true;
		this.comboBox6.Location = new System.Drawing.Point(1632, 256);
		this.comboBox6.Name = "comboBox6";
		this.comboBox6.Size = new System.Drawing.Size(94, 21);
		this.comboBox6.TabIndex = 39;
		this.comboBox6.DropDown += new System.EventHandler(this.comboBox6_DropDown);
		this.cb_autopt.AutoSize = true;
		this.cb_autopt.BackColor = System.Drawing.Color.Black;
		this.cb_autopt.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autopt.ForeColor = System.Drawing.Color.White;
		this.cb_autopt.Location = new System.Drawing.Point(61, 130);
		this.cb_autopt.Name = "cb_autopt";
		this.cb_autopt.Size = new System.Drawing.Size(70, 19);
		this.cb_autopt.TabIndex = 37;
		this.cb_autopt.Text = "Auto PT";
		this.cb_autopt.UseVisualStyleBackColor = false;
		this.cb_autopt.CheckedChanged += new System.EventHandler(this.checkaccptalone_CheckedChanged);
		this.cb_person2.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person2.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person2.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person2.FormattingEnabled = true;
		this.cb_person2.Location = new System.Drawing.Point(942, 156);
		this.cb_person2.Name = "cb_person2";
		this.cb_person2.Size = new System.Drawing.Size(152, 25);
		this.cb_person2.TabIndex = 42;
		this.cb_person2.DropDown += new System.EventHandler(this.cb_person2_DropDown);
		this.cb_person2.SelectedIndexChanged += new System.EventHandler(this.cb_person2_SelectedIndexChanged);
		this.cb_person1.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person1.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person1.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person1.FormattingEnabled = true;
		this.cb_person1.Location = new System.Drawing.Point(942, 109);
		this.cb_person1.Name = "cb_person1";
		this.cb_person1.Size = new System.Drawing.Size(152, 25);
		this.cb_person1.TabIndex = 40;
		this.cb_person1.DropDown += new System.EventHandler(this.cb_person1_DropDown);
		this.cb_person1.SelectedIndexChanged += new System.EventHandler(this.cb_person1_SelectedIndexChanged);
		this.checkBox12.AutoSize = true;
		this.checkBox12.ForeColor = System.Drawing.Color.White;
		this.checkBox12.Location = new System.Drawing.Point(1643, 142);
		this.checkBox12.Name = "checkBox12";
		this.checkBox12.Size = new System.Drawing.Size(69, 17);
		this.checkBox12.TabIndex = 20;
		this.checkBox12.Text = "PegarTG";
		this.checkBox12.UseVisualStyleBackColor = true;
		this.checkBox12.Visible = false;
		this.cb_autotele.AutoSize = true;
		this.cb_autotele.BackColor = System.Drawing.Color.Black;
		this.cb_autotele.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autotele.ForeColor = System.Drawing.Color.White;
		this.cb_autotele.Location = new System.Drawing.Point(61, 153);
		this.cb_autotele.Name = "cb_autotele";
		this.cb_autotele.Size = new System.Drawing.Size(103, 19);
		this.cb_autotele.TabIndex = 19;
		this.cb_autotele.Text = "Auto Teleport";
		this.cb_autotele.UseVisualStyleBackColor = false;
		this.cb_autotele.CheckedChanged += new System.EventHandler(this.checkBox11_CheckedChanged);
		this.button15.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button15.ForeColor = System.Drawing.Color.Cyan;
		this.button15.Location = new System.Drawing.Point(1760, 457);
		this.button15.Name = "button15";
		this.button15.Size = new System.Drawing.Size(25, 30);
		this.button15.TabIndex = 17;
		this.button15.Text = "S";
		this.button15.UseVisualStyleBackColor = true;
		this.button15.Click += new System.EventHandler(this.button15_Click);
		this.label13.AutoSize = true;
		this.label13.Font = new System.Drawing.Font("Segoe UI Black", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label13.ForeColor = System.Drawing.Color.White;
		this.label13.Location = new System.Drawing.Point(1692, 126);
		this.label13.Name = "label13";
		this.label13.Size = new System.Drawing.Size(77, 13);
		this.label13.TabIndex = 11;
		this.label13.Text = "Altura Atual:";
		this.checkBox22.AutoSize = true;
		this.checkBox22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox22.ForeColor = System.Drawing.Color.White;
		this.checkBox22.Location = new System.Drawing.Point(1386, 552);
		this.checkBox22.Name = "checkBox22";
		this.checkBox22.Size = new System.Drawing.Size(108, 17);
		this.checkBox22.TabIndex = 12;
		this.checkBox22.Text = "Ligar Secundarios";
		this.checkBox22.UseVisualStyleBackColor = true;
		this.checkBox22.CheckedChanged += new System.EventHandler(this.checkBox22_CheckedChanged);
		this.cb_person6.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person6.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person6.FormattingEnabled = true;
		this.cb_person6.Location = new System.Drawing.Point(942, 297);
		this.cb_person6.Name = "cb_person6";
		this.cb_person6.Size = new System.Drawing.Size(152, 25);
		this.cb_person6.TabIndex = 50;
		this.cb_person6.DropDown += new System.EventHandler(this.cb_person6_DropDown);
		this.cb_person6.SelectedIndexChanged += new System.EventHandler(this.cb_person6_SelectedIndexChanged);
		this.cb_person4.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person4.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person4.FormattingEnabled = true;
		this.cb_person4.Location = new System.Drawing.Point(942, 250);
		this.cb_person4.Name = "cb_person4";
		this.cb_person4.Size = new System.Drawing.Size(152, 25);
		this.cb_person4.TabIndex = 48;
		this.cb_person4.DropDown += new System.EventHandler(this.cb_person4_DropDown);
		this.cb_person4.SelectedIndexChanged += new System.EventHandler(this.cb_person4_SelectedIndexChanged);
		this.cb_person3.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person3.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person3.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person3.FormattingEnabled = true;
		this.cb_person3.Location = new System.Drawing.Point(942, 203);
		this.cb_person3.Name = "cb_person3";
		this.cb_person3.Size = new System.Drawing.Size(152, 25);
		this.cb_person3.TabIndex = 46;
		this.cb_person3.DropDown += new System.EventHandler(this.cb_person3_DropDown);
		this.cb_person3.SelectedIndexChanged += new System.EventHandler(this.cb_person3_SelectedIndexChanged);
		this.button11.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button11.ForeColor = System.Drawing.Color.Cyan;
		this.button11.Location = new System.Drawing.Point(274, 434);
		this.button11.Name = "button11";
		this.button11.Size = new System.Drawing.Size(113, 26);
		this.button11.TabIndex = 45;
		this.button11.Text = "Enviar Grupo (Secs)";
		this.button11.UseVisualStyleBackColor = true;
		this.button11.Click += new System.EventHandler(this.button11_Click);
		this.label16.AutoSize = true;
		this.label16.Font = new System.Drawing.Font("Segoe UI Black", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label16.ForeColor = System.Drawing.Color.Cyan;
		this.label16.Location = new System.Drawing.Point(1928, 406);
		this.label16.Name = "label16";
		this.label16.Size = new System.Drawing.Size(77, 13);
		this.label16.TabIndex = 18;
		this.label16.Text = "Altura Atual:";
		this.label15.AutoSize = true;
		this.label15.Font = new System.Drawing.Font("Segoe UI Black", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label15.ForeColor = System.Drawing.Color.Cyan;
		this.label15.Location = new System.Drawing.Point(1863, 390);
		this.label15.Name = "label15";
		this.label15.Size = new System.Drawing.Size(121, 13);
		this.label15.TabIndex = 16;
		this.label15.Text = "Distância Seguir Vôo:";
		this.textBox13.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBox13.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBox13.ForeColor = System.Drawing.Color.Cyan;
		this.textBox13.Location = new System.Drawing.Point(1866, 406);
		this.textBox13.Multiline = true;
		this.textBox13.Name = "textBox13";
		this.textBox13.Size = new System.Drawing.Size(48, 19);
		this.textBox13.TabIndex = 15;
		this.textBox13.Text = "30";
		this.label12.AutoSize = true;
		this.label12.ForeColor = System.Drawing.Color.Cyan;
		this.label12.Location = new System.Drawing.Point(1961, 318);
		this.label12.Name = "label12";
		this.label12.Size = new System.Drawing.Size(45, 13);
		this.label12.TabIndex = 7;
		this.label12.Text = "HotKey:";
		this.textBox11.Location = new System.Drawing.Point(2019, 315);
		this.textBox11.Name = "textBox11";
		this.textBox11.Size = new System.Drawing.Size(45, 20);
		this.textBox11.TabIndex = 6;
		this.textBox11.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox11_KeyDown);
		this.checkBox18.AutoSize = true;
		this.checkBox18.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox18.Location = new System.Drawing.Point(1960, 289);
		this.checkBox18.Name = "checkBox18";
		this.checkBox18.Size = new System.Drawing.Size(131, 17);
		this.checkBox18.TabIndex = 5;
		this.checkBox18.Text = "Pegar Target Principal";
		this.checkBox18.UseVisualStyleBackColor = true;
		this.checkBox18.CheckedChanged += new System.EventHandler(this.checkBox18_CheckedChanged);
		this.checkBox17.AutoSize = true;
		this.checkBox17.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox17.Location = new System.Drawing.Point(1960, 266);
		this.checkBox17.Name = "checkBox17";
		this.checkBox17.Size = new System.Drawing.Size(108, 17);
		this.checkBox17.TabIndex = 4;
		this.checkBox17.Text = "Seguir Principal 5";
		this.checkBox17.UseVisualStyleBackColor = true;
		this.checkBox16.AutoSize = true;
		this.checkBox16.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox16.Location = new System.Drawing.Point(1960, 243);
		this.checkBox16.Name = "checkBox16";
		this.checkBox16.Size = new System.Drawing.Size(108, 17);
		this.checkBox16.TabIndex = 3;
		this.checkBox16.Text = "Seguir Principal 4";
		this.checkBox16.UseVisualStyleBackColor = true;
		this.checkBox15.AutoSize = true;
		this.checkBox15.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox15.Location = new System.Drawing.Point(1960, 220);
		this.checkBox15.Name = "checkBox15";
		this.checkBox15.Size = new System.Drawing.Size(108, 17);
		this.checkBox15.TabIndex = 2;
		this.checkBox15.Text = "Seguir Principal 3";
		this.checkBox15.UseVisualStyleBackColor = true;
		this.checkBox14.AutoSize = true;
		this.checkBox14.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox14.Location = new System.Drawing.Point(1960, 197);
		this.checkBox14.Name = "checkBox14";
		this.checkBox14.Size = new System.Drawing.Size(108, 17);
		this.checkBox14.TabIndex = 1;
		this.checkBox14.Text = "Seguir Principal 2";
		this.checkBox14.UseVisualStyleBackColor = true;
		this.checkBox13.AutoSize = true;
		this.checkBox13.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox13.Location = new System.Drawing.Point(1960, 174);
		this.checkBox13.Name = "checkBox13";
		this.checkBox13.Size = new System.Drawing.Size(108, 17);
		this.checkBox13.TabIndex = 0;
		this.checkBox13.Text = "Seguir Principal 1";
		this.checkBox13.UseVisualStyleBackColor = true;
		this.checkBox23.AutoSize = true;
		this.checkBox23.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox23.Location = new System.Drawing.Point(1695, 323);
		this.checkBox23.Name = "checkBox23";
		this.checkBox23.Size = new System.Drawing.Size(54, 17);
		this.checkBox23.TabIndex = 19;
		this.checkBox23.Text = "Voar?";
		this.checkBox23.UseVisualStyleBackColor = true;
		this.label14.AutoSize = true;
		this.label14.Font = new System.Drawing.Font("Segoe UI Black", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label14.ForeColor = System.Drawing.Color.Cyan;
		this.label14.Location = new System.Drawing.Point(1607, 346);
		this.label14.Name = "label14";
		this.label14.Size = new System.Drawing.Size(45, 13);
		this.label14.TabIndex = 14;
		this.label14.Text = "Altura:";
		this.textBox12.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.textBox12.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.textBox12.ForeColor = System.Drawing.Color.Cyan;
		this.textBox12.Location = new System.Drawing.Point(1661, 347);
		this.textBox12.Multiline = true;
		this.textBox12.Name = "textBox12";
		this.textBox12.Size = new System.Drawing.Size(48, 19);
		this.textBox12.TabIndex = 13;
		this.textBox12.Text = "2";
		this.checkBox21.AutoSize = true;
		this.checkBox21.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox21.Location = new System.Drawing.Point(1624, 281);
		this.checkBox21.Name = "checkBox21";
		this.checkBox21.Size = new System.Drawing.Size(142, 17);
		this.checkBox21.TabIndex = 10;
		this.checkBox21.Text = "Proteger e Curar Sempre";
		this.checkBox21.UseVisualStyleBackColor = true;
		this.checkBox21.CheckedChanged += new System.EventHandler(this.checkBox21_CheckedChanged);
		this.cb_buff.AutoSize = true;
		this.cb_buff.ForeColor = System.Drawing.Color.Cyan;
		this.cb_buff.Location = new System.Drawing.Point(1578, 382);
		this.cb_buff.Name = "cb_buff";
		this.cb_buff.Size = new System.Drawing.Size(71, 17);
		this.cb_buff.TabIndex = 9;
		this.cb_buff.Text = "Buffar PT";
		this.cb_buff.UseVisualStyleBackColor = true;
		this.cb_buff.CheckedChanged += new System.EventHandler(this.checkBox20_CheckedChanged);
		this.cb_attack.AutoSize = true;
		this.cb_attack.ForeColor = System.Drawing.Color.Cyan;
		this.cb_attack.Location = new System.Drawing.Point(1574, 405);
		this.cb_attack.Name = "cb_attack";
		this.cb_attack.Size = new System.Drawing.Size(57, 17);
		this.cb_attack.TabIndex = 8;
		this.cb_attack.Text = "Attack";
		this.cb_attack.UseVisualStyleBackColor = true;
		this.cb_attack.CheckedChanged += new System.EventHandler(this.checkBox19_CheckedChanged);
		this.label7.AutoSize = true;
		this.label7.BackColor = System.Drawing.Color.Transparent;
		this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label7.ForeColor = System.Drawing.Color.White;
		this.label7.Location = new System.Drawing.Point(1652, 260);
		this.label7.Name = "label7";
		this.label7.Size = new System.Drawing.Size(88, 17);
		this.label7.TabIndex = 44;
		this.label7.Text = "Exit DG ms/s";
		this.textBox10.Location = new System.Drawing.Point(1673, 257);
		this.textBox10.Name = "textBox10";
		this.textBox10.Size = new System.Drawing.Size(12, 20);
		this.textBox10.TabIndex = 43;
		this.textBox10.Text = "7200";
		this.label6.AutoSize = true;
		this.label6.BackColor = System.Drawing.Color.Transparent;
		this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label6.ForeColor = System.Drawing.Color.White;
		this.label6.Location = new System.Drawing.Point(1624, 260);
		this.label6.Name = "label6";
		this.label6.Size = new System.Drawing.Size(144, 17);
		this.label6.TabIndex = 42;
		this.label6.Text = "Andar até o NPC ms/s";
		this.textBox9.Location = new System.Drawing.Point(1673, 257);
		this.textBox9.Name = "textBox9";
		this.textBox9.Size = new System.Drawing.Size(12, 20);
		this.textBox9.TabIndex = 41;
		this.textBox9.Text = "3000";
		this.label5.AutoSize = true;
		this.label5.BackColor = System.Drawing.Color.Transparent;
		this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label5.ForeColor = System.Drawing.Color.White;
		this.label5.Location = new System.Drawing.Point(1648, 260);
		this.label5.Name = "label5";
		this.label5.Size = new System.Drawing.Size(97, 17);
		this.label5.TabIndex = 40;
		this.label5.Text = "Enter DG ms/s";
		this.textBox8.Location = new System.Drawing.Point(1673, 257);
		this.textBox8.Name = "textBox8";
		this.textBox8.Size = new System.Drawing.Size(12, 20);
		this.textBox8.TabIndex = 39;
		this.textBox8.Text = "7200";
		this.label8.AutoSize = true;
		this.label8.BackColor = System.Drawing.Color.Transparent;
		this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label8.ForeColor = System.Drawing.Color.White;
		this.label8.Location = new System.Drawing.Point(55, 9);
		this.label8.Name = "label8";
		this.label8.Size = new System.Drawing.Size(62, 17);
		this.label8.TabIndex = 6;
		this.label8.Text = "Principal";
		this.panel1.BackColor = System.Drawing.Color.Blue;
		this.panel1.Location = new System.Drawing.Point(2131, 457);
		this.panel1.Name = "panel1";
		this.panel1.Size = new System.Drawing.Size(277, 6);
		this.panel1.TabIndex = 47;
		this.panel2.BackColor = System.Drawing.Color.Blue;
		this.panel2.Location = new System.Drawing.Point(978, 704);
		this.panel2.Name = "panel2";
		this.panel2.Size = new System.Drawing.Size(277, 5);
		this.panel2.TabIndex = 48;
		this.panel3.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.panel3.Controls.Add(this.label17);
		this.panel3.Controls.Add(this.button4);
		this.panel3.Controls.Add(this.button3);
		this.panel3.Location = new System.Drawing.Point(982, 79);
		this.panel3.Name = "panel3";
		this.panel3.Size = new System.Drawing.Size(277, 25);
		this.panel3.TabIndex = 49;
		this.label17.AutoSize = true;
		this.label17.BackColor = System.Drawing.Color.Transparent;
		this.label17.Font = new System.Drawing.Font("Cascadia Mono", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label17.ForeColor = System.Drawing.Color.White;
		this.label17.Location = new System.Drawing.Point(49, 5);
		this.label17.Name = "label17";
		this.label17.Size = new System.Drawing.Size(120, 17);
		this.label17.TabIndex = 21;
		this.label17.Text = "KMX Bot Combos";
		this.button12.Location = new System.Drawing.Point(2314, 66);
		this.button12.Name = "button12";
		this.button12.Size = new System.Drawing.Size(28, 23);
		this.button12.TabIndex = 50;
		this.button12.Text = " ";
		this.button12.UseVisualStyleBackColor = true;
		this.button12.Visible = false;
		this.button12.Click += new System.EventHandler(this.button12_Click_1);
		this.textBox14.Location = new System.Drawing.Point(1792, 43);
		this.textBox14.Multiline = true;
		this.textBox14.Name = "textBox14";
		this.textBox14.Size = new System.Drawing.Size(229, 134);
		this.textBox14.TabIndex = 51;
		this.cb_person10.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person10.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person10.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person10.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person10.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person10.FormattingEnabled = true;
		this.cb_person10.Location = new System.Drawing.Point(1134, 407);
		this.cb_person10.Name = "cb_person10";
		this.cb_person10.Size = new System.Drawing.Size(152, 25);
		this.cb_person10.TabIndex = 60;
		this.cb_person10.DropDown += new System.EventHandler(this.cb_person10_DropDown);
		this.cb_person7.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person7.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person7.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person7.FormattingEnabled = true;
		this.cb_person7.Location = new System.Drawing.Point(942, 391);
		this.cb_person7.Name = "cb_person7";
		this.cb_person7.Size = new System.Drawing.Size(152, 25);
		this.cb_person7.TabIndex = 54;
		this.cb_person7.DropDown += new System.EventHandler(this.cb_person7_DropDown);
		this.cb_person9.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person9.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person9.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person9.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person9.FormattingEnabled = true;
		this.cb_person9.Location = new System.Drawing.Point(942, 485);
		this.cb_person9.Name = "cb_person9";
		this.cb_person9.Size = new System.Drawing.Size(152, 25);
		this.cb_person9.TabIndex = 58;
		this.cb_person9.DropDown += new System.EventHandler(this.cb_person9_DropDown);
		this.cb_person6a.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person6a.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person6a.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person6a.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person6a.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person6a.FormattingEnabled = true;
		this.cb_person6a.Location = new System.Drawing.Point(942, 344);
		this.cb_person6a.Name = "cb_person6a";
		this.cb_person6a.Size = new System.Drawing.Size(152, 25);
		this.cb_person6a.TabIndex = 52;
		this.cb_person6a.DropDown += new System.EventHandler(this.cb_person6a_DropDown);
		this.cb_person6a.SelectedIndexChanged += new System.EventHandler(this.cb_person6a_SelectedIndexChanged);
		this.cb_person8.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);
		this.cb_person8.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cb_person8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.cb_person8.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Bold);
		this.cb_person8.ForeColor = System.Drawing.Color.Cyan;
		this.cb_person8.FormattingEnabled = true;
		this.cb_person8.Location = new System.Drawing.Point(942, 438);
		this.cb_person8.Name = "cb_person8";
		this.cb_person8.Size = new System.Drawing.Size(152, 25);
		this.cb_person8.TabIndex = 56;
		this.cb_person8.DropDown += new System.EventHandler(this.cb_person8_DropDown);
		this.cb_ress.AutoSize = true;
		this.cb_ress.BackColor = System.Drawing.Color.Black;
		this.cb_ress.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_ress.ForeColor = System.Drawing.Color.White;
		this.cb_ress.Location = new System.Drawing.Point(61, 249);
		this.cb_ress.Name = "cb_ress";
		this.cb_ress.Size = new System.Drawing.Size(81, 19);
		this.cb_ress.TabIndex = 62;
		this.cb_ress.Text = "Auto Ress";
		this.cb_ress.UseVisualStyleBackColor = false;
		this.button13.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button13.ForeColor = System.Drawing.Color.Cyan;
		this.button13.Location = new System.Drawing.Point(779, 704);
		this.button13.Name = "button13";
		this.button13.Size = new System.Drawing.Size(75, 26);
		this.button13.TabIndex = 63;
		this.button13.Text = "P, Quests";
		this.button13.UseVisualStyleBackColor = true;
		this.button13.Click += new System.EventHandler(this.button13_Click_1);
		this.textBox15.Location = new System.Drawing.Point(1606, 191);
		this.textBox15.Multiline = true;
		this.textBox15.Name = "textBox15";
		this.textBox15.Size = new System.Drawing.Size(143, 385);
		this.textBox15.TabIndex = 64;
		this.textBox15.Visible = false;
		this.cb_autotg.AutoSize = true;
		this.cb_autotg.BackColor = System.Drawing.Color.Black;
		this.cb_autotg.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autotg.ForeColor = System.Drawing.Color.White;
		this.cb_autotg.Location = new System.Drawing.Point(61, 227);
		this.cb_autotg.Name = "cb_autotg";
		this.cb_autotg.Size = new System.Drawing.Size(72, 19);
		this.cb_autotg.TabIndex = 65;
		this.cb_autotg.Text = "Auto TG";
		this.cb_autotg.UseVisualStyleBackColor = false;
		this.cb_autotg.CheckedChanged += new System.EventHandler(this.checkBox20_CheckedChanged_1);
		this.button14.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.button14.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.button14.ForeColor = System.Drawing.Color.White;
		this.button14.Location = new System.Drawing.Point(53, 466);
		this.button14.Name = "button14";
		this.button14.Size = new System.Drawing.Size(138, 30);
		this.button14.TabIndex = 66;
		this.button14.Text = "Ativar Bot";
		this.button14.UseVisualStyleBackColor = false;
		this.button14.Click += new System.EventHandler(this.button14_Click_1);
		this.checkBox24.AutoSize = true;
		this.checkBox24.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox24.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox24.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox24.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox24.Location = new System.Drawing.Point(1154, 328);
		this.checkBox24.Name = "checkBox24";
		this.checkBox24.Size = new System.Drawing.Size(80, 17);
		this.checkBox24.TabIndex = 67;
		this.checkBox24.Text = "Auto Cultivo";
		this.checkBox24.UseVisualStyleBackColor = false;
		this.checkBox24.CheckedChanged += new System.EventHandler(this.checkBox24_CheckedChanged);
		this.button16.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button16.ForeColor = System.Drawing.Color.Cyan;
		this.button16.Location = new System.Drawing.Point(1035, 520);
		this.button16.Name = "button16";
		this.button16.Size = new System.Drawing.Size(41, 26);
		this.button16.TabIndex = 68;
		this.button16.Text = "P, Quests";
		this.button16.UseVisualStyleBackColor = true;
		this.button16.Visible = false;
		this.button16.Click += new System.EventHandler(this.button16_Click);
		this.checkBox25.AutoSize = true;
		this.checkBox25.BackColor = System.Drawing.Color.Black;
		this.checkBox25.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.checkBox25.ForeColor = System.Drawing.Color.White;
		this.checkBox25.Location = new System.Drawing.Point(61, 203);
		this.checkBox25.Name = "checkBox25";
		this.checkBox25.Size = new System.Drawing.Size(116, 19);
		this.checkBox25.TabIndex = 69;
		this.checkBox25.Text = "Auto Equip Item";
		this.checkBox25.UseVisualStyleBackColor = false;
		this.checkBox25.CheckedChanged += new System.EventHandler(this.checkBox25_CheckedChanged);
		this.label23.AutoSize = true;
		this.label23.ForeColor = System.Drawing.Color.Cyan;
		this.label23.Location = new System.Drawing.Point(1123, 513);
		this.label23.Name = "label23";
		this.label23.Size = new System.Drawing.Size(28, 13);
		this.label23.TabIndex = 70;
		this.label23.Text = "Log:";
		this.label24.AutoSize = true;
		this.label24.Font = new System.Drawing.Font("Segoe UI", 18f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label24.ForeColor = System.Drawing.Color.Cyan;
		this.label24.Location = new System.Drawing.Point(3, 19);
		this.label24.Name = "label24";
		this.label24.Size = new System.Drawing.Size(31, 32);
		this.label24.TabIndex = 71;
		this.label24.Text = "≡";
		this.label24.Click += new System.EventHandler(this.label24_Click);
		this.cb_seguir.AutoSize = true;
		this.cb_seguir.BackColor = System.Drawing.Color.Black;
		this.cb_seguir.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_seguir.ForeColor = System.Drawing.Color.White;
		this.cb_seguir.Location = new System.Drawing.Point(61, 178);
		this.cb_seguir.Name = "cb_seguir";
		this.cb_seguir.Size = new System.Drawing.Size(92, 19);
		this.cb_seguir.TabIndex = 72;
		this.cb_seguir.Text = "Auto Seguir";
		this.cb_seguir.UseVisualStyleBackColor = false;
		this.cb_seguir.CheckedChanged += new System.EventHandler(this.cb_seguir_CheckedChanged);
		this.checkBox27.AutoSize = true;
		this.checkBox27.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
		this.checkBox27.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.checkBox27.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.checkBox27.ForeColor = System.Drawing.Color.Cyan;
		this.checkBox27.Location = new System.Drawing.Point(1235, 464);
		this.checkBox27.Name = "checkBox27";
		this.checkBox27.Size = new System.Drawing.Size(107, 17);
		this.checkBox27.TabIndex = 73;
		this.checkBox27.Text = "Meditar automatic";
		this.checkBox27.UseVisualStyleBackColor = false;
		this.checkBox27.CheckedChanged += new System.EventHandler(this.checkBox27_CheckedChanged);
		this.textBox16.Location = new System.Drawing.Point(2293, 118);
		this.textBox16.Name = "textBox16";
		this.textBox16.Size = new System.Drawing.Size(100, 20);
		this.textBox16.TabIndex = 74;
		this.textBox16.KeyDown += new System.Windows.Forms.KeyEventHandler(this.textBox16_KeyDown);
		this.button17.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button17.ForeColor = System.Drawing.Color.Cyan;
		this.button17.Location = new System.Drawing.Point(1035, 298);
		this.button17.Name = "button17";
		this.button17.Size = new System.Drawing.Size(75, 26);
		this.button17.TabIndex = 75;
		this.button17.Text = "Ren, Clients";
		this.button17.UseVisualStyleBackColor = true;
		this.button17.Click += new System.EventHandler(this.button17_Click);
		this.label3.AutoSize = true;
		this.label3.BackColor = System.Drawing.Color.Transparent;
		this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label3.ForeColor = System.Drawing.Color.White;
		this.label3.Location = new System.Drawing.Point(972, 90);
		this.label3.Name = "label3";
		this.label3.Size = new System.Drawing.Size(86, 16);
		this.label3.TabIndex = 76;
		this.label3.Text = "Secundario";
		this.label3.Click += new System.EventHandler(this.label3_Click);
		this.groupBox1.BackColor = System.Drawing.Color.Transparent;
		this.groupBox1.Controls.Add(this.comboBox1);
		this.groupBox1.Controls.Add(this.label8);
		this.groupBox1.Location = new System.Drawing.Point(799, 103);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new System.Drawing.Size(183, 92);
		this.groupBox1.TabIndex = 77;
		this.groupBox1.TabStop = false;
		this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter_1);
		this.cb_autoquest.AutoSize = true;
		this.cb_autoquest.BackColor = System.Drawing.Color.Black;
		this.cb_autoquest.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autoquest.ForeColor = System.Drawing.Color.White;
		this.cb_autoquest.Location = new System.Drawing.Point(61, 270);
		this.cb_autoquest.Name = "cb_autoquest";
		this.cb_autoquest.Size = new System.Drawing.Size(89, 19);
		this.cb_autoquest.TabIndex = 78;
		this.cb_autoquest.Text = "Auto Quest";
		this.cb_autoquest.UseVisualStyleBackColor = false;
		this.cb_autoquest.CheckedChanged += new System.EventHandler(this.cbautoquest_CheckedChanged);
		this.panel4.BackColor = System.Drawing.Color.Transparent;
		this.panel4.Controls.Add(this.label4);
		this.panel4.Controls.Add(this.button18);
		this.panel4.Controls.Add(this.button19);
		this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
		this.panel4.Location = new System.Drawing.Point(0, 0);
		this.panel4.Name = "panel4";
		this.panel4.Size = new System.Drawing.Size(403, 23);
		this.panel4.TabIndex = 79;
		this.label4.AutoSize = true;
		this.label4.BackColor = System.Drawing.Color.Transparent;
		this.label4.Font = new System.Drawing.Font("Segoe UI", 8.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = System.Drawing.Color.Cyan;
		this.label4.Location = new System.Drawing.Point(166, 3);
		this.label4.Name = "label4";
		this.label4.Size = new System.Drawing.Size(61, 13);
		this.label4.TabIndex = 2;
		this.label4.Text = "Onmyown";
		this.label4.Click += new System.EventHandler(this.label4_Click);
		this.button18.BackColor = System.Drawing.Color.Transparent;
		this.button18.FlatAppearance.BorderSize = 0;
		this.button18.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
		this.button18.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Aqua;
		this.button18.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Aqua;
		this.button18.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button18.ForeColor = System.Drawing.Color.White;
		this.button18.Location = new System.Drawing.Point(346, 3);
		this.button18.Name = "button18";
		this.button18.Size = new System.Drawing.Size(23, 23);
		this.button18.TabIndex = 4;
		this.button18.Text = "-";
		this.button18.UseVisualStyleBackColor = false;
		this.button18.Click += new System.EventHandler(this.button18_Click);
		this.button19.BackColor = System.Drawing.Color.Transparent;
		this.button19.FlatAppearance.BorderSize = 0;
		this.button19.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
		this.button19.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Aqua;
		this.button19.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Aqua;
		this.button19.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button19.ForeColor = System.Drawing.Color.White;
		this.button19.Location = new System.Drawing.Point(375, 3);
		this.button19.Name = "button19";
		this.button19.Size = new System.Drawing.Size(23, 23);
		this.button19.TabIndex = 3;
		this.button19.Text = "X";
		this.button19.UseVisualStyleBackColor = false;
		this.button19.Click += new System.EventHandler(this.button19_Click);
		this.cbx_person9.AutoSize = true;
		this.cbx_person9.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person9.ForeColor = System.Drawing.Color.White;
		this.cbx_person9.Location = new System.Drawing.Point(862, 480);
		this.cbx_person9.Name = "cbx_person9";
		this.cbx_person9.Size = new System.Drawing.Size(57, 17);
		this.cbx_person9.TabIndex = 88;
		this.cbx_person9.Text = "Atacar";
		this.cbx_person9.UseVisualStyleBackColor = false;
		this.cbx_person8.AutoSize = true;
		this.cbx_person8.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person8.ForeColor = System.Drawing.Color.White;
		this.cbx_person8.Location = new System.Drawing.Point(862, 433);
		this.cbx_person8.Name = "cbx_person8";
		this.cbx_person8.Size = new System.Drawing.Size(57, 17);
		this.cbx_person8.TabIndex = 87;
		this.cbx_person8.Text = "Atacar";
		this.cbx_person8.UseVisualStyleBackColor = false;
		this.cbx_person7.AutoSize = true;
		this.cbx_person7.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person7.ForeColor = System.Drawing.Color.White;
		this.cbx_person7.Location = new System.Drawing.Point(862, 386);
		this.cbx_person7.Name = "cbx_person7";
		this.cbx_person7.Size = new System.Drawing.Size(57, 17);
		this.cbx_person7.TabIndex = 86;
		this.cbx_person7.Text = "Atacar";
		this.cbx_person7.UseVisualStyleBackColor = false;
		this.cbx_person6.AutoSize = true;
		this.cbx_person6.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person6.ForeColor = System.Drawing.Color.White;
		this.cbx_person6.Location = new System.Drawing.Point(862, 339);
		this.cbx_person6.Name = "cbx_person6";
		this.cbx_person6.Size = new System.Drawing.Size(57, 17);
		this.cbx_person6.TabIndex = 85;
		this.cbx_person6.Text = "Atacar";
		this.cbx_person6.UseVisualStyleBackColor = false;
		this.cbx_person5.AutoSize = true;
		this.cbx_person5.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person5.ForeColor = System.Drawing.Color.White;
		this.cbx_person5.Location = new System.Drawing.Point(862, 292);
		this.cbx_person5.Name = "cbx_person5";
		this.cbx_person5.Size = new System.Drawing.Size(57, 17);
		this.cbx_person5.TabIndex = 84;
		this.cbx_person5.Text = "Atacar";
		this.cbx_person5.UseVisualStyleBackColor = false;
		this.cbx_person4.AutoSize = true;
		this.cbx_person4.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person4.ForeColor = System.Drawing.Color.White;
		this.cbx_person4.Location = new System.Drawing.Point(883, 401);
		this.cbx_person4.Name = "cbx_person4";
		this.cbx_person4.Size = new System.Drawing.Size(57, 17);
		this.cbx_person4.TabIndex = 83;
		this.cbx_person4.Text = "Atacar";
		this.cbx_person4.UseVisualStyleBackColor = false;
		this.cbx_person3.AutoSize = true;
		this.cbx_person3.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person3.ForeColor = System.Drawing.Color.White;
		this.cbx_person3.Location = new System.Drawing.Point(883, 354);
		this.cbx_person3.Name = "cbx_person3";
		this.cbx_person3.Size = new System.Drawing.Size(57, 17);
		this.cbx_person3.TabIndex = 82;
		this.cbx_person3.Text = "Atacar";
		this.cbx_person3.UseVisualStyleBackColor = false;
		this.cbx_person2.AutoSize = true;
		this.cbx_person2.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person2.ForeColor = System.Drawing.Color.White;
		this.cbx_person2.Location = new System.Drawing.Point(883, 307);
		this.cbx_person2.Name = "cbx_person2";
		this.cbx_person2.Size = new System.Drawing.Size(57, 17);
		this.cbx_person2.TabIndex = 81;
		this.cbx_person2.Text = "Atacar";
		this.cbx_person2.UseVisualStyleBackColor = false;
		this.cbx_person1.AutoSize = true;
		this.cbx_person1.BackColor = System.Drawing.Color.Transparent;
		this.cbx_person1.ForeColor = System.Drawing.Color.White;
		this.cbx_person1.Location = new System.Drawing.Point(883, 260);
		this.cbx_person1.Name = "cbx_person1";
		this.cbx_person1.Size = new System.Drawing.Size(57, 17);
		this.cbx_person1.TabIndex = 80;
		this.cbx_person1.Text = "Atacar";
		this.cbx_person1.UseVisualStyleBackColor = false;
		this.cb_autof12.AutoSize = true;
		this.cb_autof12.BackColor = System.Drawing.Color.Black;
		this.cb_autof12.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autof12.ForeColor = System.Drawing.Color.White;
		this.cb_autof12.Location = new System.Drawing.Point(61, 107);
		this.cb_autof12.Name = "cb_autof12";
		this.cb_autof12.Size = new System.Drawing.Size(95, 19);
		this.cb_autof12.TabIndex = 89;
		this.cb_autof12.Text = "Auto Cultivo";
		this.cb_autof12.UseVisualStyleBackColor = false;
		this.txt_bufar.Location = new System.Drawing.Point(326, 79);
		this.txt_bufar.Name = "txt_bufar";
		this.txt_bufar.ReadOnly = true;
		this.txt_bufar.Size = new System.Drawing.Size(65, 20);
		this.txt_bufar.TabIndex = 99;
		this.txt_bufar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_bufar_KeyDown);
		this.label33.AutoSize = true;
		this.label33.BackColor = System.Drawing.Color.Black;
		this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label33.ForeColor = System.Drawing.Color.White;
		this.label33.Location = new System.Drawing.Point(289, 82);
		this.label33.Name = "label33";
		this.label33.Size = new System.Drawing.Size(32, 13);
		this.label33.TabIndex = 98;
		this.label33.Text = "Bufar";
		this.txt_atacar.Location = new System.Drawing.Point(327, 108);
		this.txt_atacar.Name = "txt_atacar";
		this.txt_atacar.ReadOnly = true;
		this.txt_atacar.Size = new System.Drawing.Size(65, 20);
		this.txt_atacar.TabIndex = 95;
		this.txt_atacar.TextChanged += new System.EventHandler(this.txt_atacar_TextChanged);
		this.txt_atacar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_atacar_KeyDown);
		this.label9.AutoSize = true;
		this.label9.BackColor = System.Drawing.Color.Black;
		this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label9.ForeColor = System.Drawing.Color.White;
		this.label9.Location = new System.Drawing.Point(283, 112);
		this.label9.Name = "label9";
		this.label9.Size = new System.Drawing.Size(38, 13);
		this.label9.TabIndex = 94;
		this.label9.Text = "Atacar";
		this.txt_meditar.Location = new System.Drawing.Point(559, 106);
		this.txt_meditar.Name = "txt_meditar";
		this.txt_meditar.ReadOnly = true;
		this.txt_meditar.Size = new System.Drawing.Size(65, 20);
		this.txt_meditar.TabIndex = 93;
		this.txt_meditar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_meditar_KeyDown);
		this.label10.AutoSize = true;
		this.label10.BackColor = System.Drawing.Color.Black;
		this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label10.ForeColor = System.Drawing.Color.White;
		this.label10.Location = new System.Drawing.Point(511, 113);
		this.label10.Name = "label10";
		this.label10.Size = new System.Drawing.Size(42, 13);
		this.label10.TabIndex = 92;
		this.label10.Text = "Meditar";
		this.txt_autof12.Location = new System.Drawing.Point(326, 139);
		this.txt_autof12.Name = "txt_autof12";
		this.txt_autof12.ReadOnly = true;
		this.txt_autof12.Size = new System.Drawing.Size(65, 20);
		this.txt_autof12.TabIndex = 91;
		this.txt_autof12.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_autof12_KeyDown);
		this.label11.AutoSize = true;
		this.label11.BackColor = System.Drawing.Color.Black;
		this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label11.ForeColor = System.Drawing.Color.White;
		this.label11.Location = new System.Drawing.Point(271, 142);
		this.label11.Name = "label11";
		this.label11.Size = new System.Drawing.Size(50, 13);
		this.label11.TabIndex = 90;
		this.label11.Text = "Auto F12";
		this.txt_cataritem.Location = new System.Drawing.Point(559, 216);
		this.txt_cataritem.Name = "txt_cataritem";
		this.txt_cataritem.ReadOnly = true;
		this.txt_cataritem.Size = new System.Drawing.Size(65, 20);
		this.txt_cataritem.TabIndex = 101;
		this.txt_cataritem.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_cataritem_KeyDown);
		this.label18.AutoSize = true;
		this.label18.BackColor = System.Drawing.Color.Black;
		this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label18.ForeColor = System.Drawing.Color.White;
		this.label18.Location = new System.Drawing.Point(495, 219);
		this.label18.Name = "label18";
		this.label18.Size = new System.Drawing.Size(58, 13);
		this.label18.TabIndex = 100;
		this.label18.Text = "Pegar Item";
		this.cb_pegaritem.AutoSize = true;
		this.cb_pegaritem.BackColor = System.Drawing.Color.Black;
		this.cb_pegaritem.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_pegaritem.ForeColor = System.Drawing.Color.White;
		this.cb_pegaritem.Location = new System.Drawing.Point(61, 82);
		this.cb_pegaritem.Name = "cb_pegaritem";
		this.cb_pegaritem.Size = new System.Drawing.Size(88, 19);
		this.cb_pegaritem.TabIndex = 102;
		this.cb_pegaritem.Text = "Pegar Item";
		this.cb_pegaritem.UseVisualStyleBackColor = false;
		this.txt_autopt.Location = new System.Drawing.Point(326, 49);
		this.txt_autopt.Name = "txt_autopt";
		this.txt_autopt.ReadOnly = true;
		this.txt_autopt.Size = new System.Drawing.Size(65, 20);
		this.txt_autopt.TabIndex = 104;
		this.txt_autopt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_autopt_KeyDown);
		this.label19.AutoSize = true;
		this.label19.BackColor = System.Drawing.Color.Black;
		this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label19.ForeColor = System.Drawing.Color.White;
		this.label19.Location = new System.Drawing.Point(255, 56);
		this.label19.Name = "label19";
		this.label19.Size = new System.Drawing.Size(69, 13);
		this.label19.TabIndex = 103;
		this.label19.Text = "Enviar Grupo";
		this.txt_skilldaimon.Location = new System.Drawing.Point(589, 161);
		this.txt_skilldaimon.Name = "txt_skilldaimon";
		this.txt_skilldaimon.ReadOnly = true;
		this.txt_skilldaimon.Size = new System.Drawing.Size(65, 20);
		this.txt_skilldaimon.TabIndex = 106;
		this.txt_skilldaimon.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_skilldaimon_KeyDown);
		this.label20.AutoSize = true;
		this.label20.BackColor = System.Drawing.Color.Black;
		this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label20.ForeColor = System.Drawing.Color.White;
		this.label20.Location = new System.Drawing.Point(525, 164);
		this.label20.Name = "label20";
		this.label20.Size = new System.Drawing.Size(65, 13);
		this.label20.TabIndex = 105;
		this.label20.Text = "Skill Daimon";
		this.cb_skilldaimon.AutoSize = true;
		this.cb_skilldaimon.BackColor = System.Drawing.Color.Black;
		this.cb_skilldaimon.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_skilldaimon.ForeColor = System.Drawing.Color.White;
		this.cb_skilldaimon.Location = new System.Drawing.Point(61, 57);
		this.cb_skilldaimon.Name = "cb_skilldaimon";
		this.cb_skilldaimon.Size = new System.Drawing.Size(95, 19);
		this.cb_skilldaimon.TabIndex = 107;
		this.cb_skilldaimon.Text = "Skill Daimon";
		this.cb_skilldaimon.UseVisualStyleBackColor = false;
		this.rbmodo1atkHook.AutoSize = true;
		this.rbmodo1atkHook.BackColor = System.Drawing.Color.Transparent;
		this.rbmodo1atkHook.Checked = true;
		this.rbmodo1atkHook.ForeColor = System.Drawing.Color.White;
		this.rbmodo1atkHook.Location = new System.Drawing.Point(268, 407);
		this.rbmodo1atkHook.Name = "rbmodo1atkHook";
		this.rbmodo1atkHook.Size = new System.Drawing.Size(61, 17);
		this.rbmodo1atkHook.TabIndex = 108;
		this.rbmodo1atkHook.TabStop = true;
		this.rbmodo1atkHook.Text = "Modo 1";
		this.rbmodo1atkHook.UseVisualStyleBackColor = false;
		this.rbmodo1atkHook.CheckedChanged += new System.EventHandler(this.rbmodo1atkHook_CheckedChanged);
		this.rbmodo2atkKey.AutoSize = true;
		this.rbmodo2atkKey.BackColor = System.Drawing.Color.Transparent;
		this.rbmodo2atkKey.ForeColor = System.Drawing.Color.White;
		this.rbmodo2atkKey.Location = new System.Drawing.Point(455, 293);
		this.rbmodo2atkKey.Name = "rbmodo2atkKey";
		this.rbmodo2atkKey.Size = new System.Drawing.Size(61, 17);
		this.rbmodo2atkKey.TabIndex = 109;
		this.rbmodo2atkKey.Text = "Modo 2";
		this.rbmodo2atkKey.UseVisualStyleBackColor = false;
		this.rbmodo2atkKey.CheckedChanged += new System.EventHandler(this.rbmodo2atkKey_CheckedChanged);
		this.txt_teleportar.Location = new System.Drawing.Point(560, 330);
		this.txt_teleportar.Name = "txt_teleportar";
		this.txt_teleportar.ReadOnly = true;
		this.txt_teleportar.Size = new System.Drawing.Size(65, 20);
		this.txt_teleportar.TabIndex = 111;
		this.txt_teleportar.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_teleportar_KeyDown);
		this.label21.AutoSize = true;
		this.label21.BackColor = System.Drawing.Color.Black;
		this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label21.ForeColor = System.Drawing.Color.White;
		this.label21.Location = new System.Drawing.Point(495, 333);
		this.label21.Name = "label21";
		this.label21.Size = new System.Drawing.Size(55, 13);
		this.label21.TabIndex = 110;
		this.label21.Text = "Teleportar";
		this.cbautocura.AutoSize = true;
		this.cbautocura.BackColor = System.Drawing.Color.Black;
		this.cbautocura.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbautocura.ForeColor = System.Drawing.Color.White;
		this.cbautocura.Location = new System.Drawing.Point(61, 293);
		this.cbautocura.Name = "cbautocura";
		this.cbautocura.Size = new System.Drawing.Size(104, 19);
		this.cbautocura.TabIndex = 112;
		this.cbautocura.Text = "Auto Bot Cura";
		this.cbautocura.UseVisualStyleBackColor = false;
		this.cbfastfly.AutoSize = true;
		this.cbfastfly.BackColor = System.Drawing.Color.Black;
		this.cbfastfly.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbfastfly.ForeColor = System.Drawing.Color.White;
		this.cbfastfly.Location = new System.Drawing.Point(61, 341);
		this.cbfastfly.Name = "cbfastfly";
		this.cbfastfly.Size = new System.Drawing.Size(130, 19);
		this.cbfastfly.TabIndex = 113;
		this.cbfastfly.Text = "Voo sem Animação";
		this.cbfastfly.UseVisualStyleBackColor = false;
		this.cbfastfly.CheckedChanged += new System.EventHandler(this.cbfastfly_CheckedChanged);
		this.button20.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button20.ForeColor = System.Drawing.Color.Cyan;
		this.button20.Location = new System.Drawing.Point(606, 437);
		this.button20.Name = "button20";
		this.button20.Size = new System.Drawing.Size(113, 26);
		this.button20.TabIndex = 114;
		this.button20.Text = "Limpar Pasta Temp";
		this.button20.UseVisualStyleBackColor = true;
		this.button20.Click += new System.EventHandler(this.button20_Click_1);
		this.button21.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button21.ForeColor = System.Drawing.Color.Cyan;
		this.button21.Location = new System.Drawing.Point(274, 466);
		this.button21.Name = "button21";
		this.button21.Size = new System.Drawing.Size(113, 26);
		this.button21.TabIndex = 115;
		this.button21.Text = "Limpar Pasta Temp";
		this.button21.UseVisualStyleBackColor = true;
		this.button21.Click += new System.EventHandler(this.button21_Click);
		this.cb_autopot.AutoSize = true;
		this.cb_autopot.BackColor = System.Drawing.Color.Black;
		this.cb_autopot.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autopot.ForeColor = System.Drawing.Color.White;
		this.cb_autopot.Location = new System.Drawing.Point(61, 316);
		this.cb_autopot.Name = "cb_autopot";
		this.cb_autopot.Size = new System.Drawing.Size(75, 19);
		this.cb_autopot.TabIndex = 116;
		this.cb_autopot.Text = "Auto Pot";
		this.cb_autopot.UseVisualStyleBackColor = false;
		this.cb_remontar.AutoSize = true;
		this.cb_remontar.BackColor = System.Drawing.Color.Black;
		this.cb_remontar.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_remontar.ForeColor = System.Drawing.Color.White;
		this.cb_remontar.Location = new System.Drawing.Point(61, 391);
		this.cb_remontar.Name = "cb_remontar";
		this.cb_remontar.Size = new System.Drawing.Size(145, 19);
		this.cb_remontar.TabIndex = 123;
		this.cb_remontar.Text = "Remontar Grupo (PT)";
		this.cb_remontar.UseVisualStyleBackColor = false;
		this.txt_remontarpt.Location = new System.Drawing.Point(326, 196);
		this.txt_remontarpt.Name = "txt_remontarpt";
		this.txt_remontarpt.ReadOnly = true;
		this.txt_remontarpt.Size = new System.Drawing.Size(65, 20);
		this.txt_remontarpt.TabIndex = 125;
		this.txt_remontarpt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_remontarpt_KeyDown);
		this.label25.AutoSize = true;
		this.label25.BackColor = System.Drawing.Color.Black;
		this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label25.ForeColor = System.Drawing.Color.White;
		this.label25.Location = new System.Drawing.Point(215, 199);
		this.label25.Name = "label25";
		this.label25.Size = new System.Drawing.Size(108, 13);
		this.label25.TabIndex = 124;
		this.label25.Text = "Remontar Grupo (PT)";
		this.txt_seguir.Location = new System.Drawing.Point(326, 169);
		this.txt_seguir.Name = "txt_seguir";
		this.txt_seguir.ReadOnly = true;
		this.txt_seguir.Size = new System.Drawing.Size(65, 20);
		this.txt_seguir.TabIndex = 127;
		this.txt_seguir.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_seguir_KeyDown);
		this.label22.AutoSize = true;
		this.label22.BackColor = System.Drawing.Color.Black;
		this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label22.ForeColor = System.Drawing.Color.White;
		this.label22.Location = new System.Drawing.Point(261, 173);
		this.label22.Name = "label22";
		this.label22.Size = new System.Drawing.Size(64, 13);
		this.label22.TabIndex = 126;
		this.label22.Text = "Seguir/Stop";
		this.cbstartstop.AutoSize = true;
		this.cbstartstop.BackColor = System.Drawing.Color.Black;
		this.cbstartstop.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbstartstop.ForeColor = System.Drawing.Color.White;
		this.cbstartstop.Location = new System.Drawing.Point(61, 366);
		this.cbstartstop.Name = "cbstartstop";
		this.cbstartstop.Size = new System.Drawing.Size(85, 19);
		this.cbstartstop.TabIndex = 128;
		this.cbstartstop.Text = "Start/Stop";
		this.cbstartstop.UseVisualStyleBackColor = false;
		this.cbataqueautomatico.AutoSize = true;
		this.cbataqueautomatico.BackColor = System.Drawing.Color.Black;
		this.cbataqueautomatico.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbataqueautomatico.ForeColor = System.Drawing.Color.White;
		this.cbataqueautomatico.Location = new System.Drawing.Point(61, 416);
		this.cbataqueautomatico.Name = "cbataqueautomatico";
		this.cbataqueautomatico.Size = new System.Drawing.Size(134, 19);
		this.cbataqueautomatico.TabIndex = 129;
		this.cbataqueautomatico.Text = "Ataque Automático";
		this.cbataqueautomatico.UseVisualStyleBackColor = false;
		this.label26.AutoSize = true;
		this.label26.ForeColor = System.Drawing.Color.Cyan;
		this.label26.Location = new System.Drawing.Point(582, 386);
		this.label26.Name = "label26";
		this.label26.Size = new System.Drawing.Size(36, 13);
		this.label26.TabIndex = 130;
		this.label26.Text = "PUTA";
		this.label26.Visible = false;
		this.listBoxPrimario.FormattingEnabled = true;
		this.listBoxPrimario.Location = new System.Drawing.Point(1001, 240);
		this.listBoxPrimario.Name = "listBoxPrimario";
		this.listBoxPrimario.Size = new System.Drawing.Size(93, 56);
		this.listBoxPrimario.TabIndex = 131;
		this.listBoxPrimario.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
		this.listBoxSecundario.FormattingEnabled = true;
		this.listBoxSecundario.Location = new System.Drawing.Point(1024, 522);
		this.listBoxSecundario.Name = "listBoxSecundario";
		this.listBoxSecundario.Size = new System.Drawing.Size(70, 56);
		this.listBoxSecundario.TabIndex = 132;
		this.listBox1.FormattingEnabled = true;
		this.listBox1.Location = new System.Drawing.Point(1126, 3);
		this.listBox1.Name = "listBox1";
		this.listBox1.Size = new System.Drawing.Size(77, 550);
		this.listBox1.TabIndex = 133;
		this.flpJogadores.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
		this.flpJogadores.ForeColor = System.Drawing.Color.White;
		this.flpJogadores.Location = new System.Drawing.Point(2, 54);
		this.flpJogadores.Name = "flpJogadores";
		this.flpJogadores.Size = new System.Drawing.Size(40, 422);
		this.flpJogadores.TabIndex = 7;
		this.label27.AutoSize = true;
		this.label27.ForeColor = System.Drawing.Color.Cyan;
		this.label27.Location = new System.Drawing.Point(556, 283);
		this.label27.Name = "label27";
		this.label27.Size = new System.Drawing.Size(52, 13);
		this.label27.TabIndex = 135;
		this.label27.Text = "Seguindo";
		this.cbteclaatalho.AutoSize = true;
		this.cbteclaatalho.BackColor = System.Drawing.Color.Black;
		this.cbteclaatalho.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbteclaatalho.ForeColor = System.Drawing.Color.White;
		this.cbteclaatalho.Location = new System.Drawing.Point(61, 441);
		this.cbteclaatalho.Name = "cbteclaatalho";
		this.cbteclaatalho.Size = new System.Drawing.Size(115, 19);
		this.cbteclaatalho.TabIndex = 136;
		this.cbteclaatalho.Text = "Teclas de Atalho";
		this.cbteclaatalho.UseVisualStyleBackColor = false;
		this.cbteclaatalho.CheckedChanged += new System.EventHandler(this.cbteclaatalho_CheckedChanged);
		this.cb_pular.AutoSize = true;
		this.cb_pular.BackColor = System.Drawing.Color.Black;
		this.cb_pular.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_pular.ForeColor = System.Drawing.Color.White;
		this.cb_pular.Location = new System.Drawing.Point(159, 57);
		this.cb_pular.Name = "cb_pular";
		this.cb_pular.Size = new System.Drawing.Size(54, 19);
		this.cb_pular.TabIndex = 137;
		this.cb_pular.Text = "Pular";
		this.cb_pular.UseVisualStyleBackColor = false;
		this.button22.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.button22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f);
		this.button22.ForeColor = System.Drawing.Color.Cyan;
		this.button22.Location = new System.Drawing.Point(268, 359);
		this.button22.Name = "button22";
		this.button22.Size = new System.Drawing.Size(113, 26);
		this.button22.TabIndex = 138;
		this.button22.Text = "Enviar Grupo (Secs)";
		this.button22.UseVisualStyleBackColor = true;
		this.button22.Visible = false;
		this.button22.Click += new System.EventHandler(this.button22_Click_1);
		this.cbselectall.AutoSize = true;
		this.cbselectall.BackColor = System.Drawing.Color.Black;
		this.cbselectall.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cbselectall.ForeColor = System.Drawing.Color.White;
		this.cbselectall.Location = new System.Drawing.Point(37, 32);
		this.cbselectall.Name = "cbselectall";
		this.cbselectall.Size = new System.Drawing.Size(119, 19);
		this.cbselectall.TabIndex = 139;
		this.cbselectall.Text = "Selecionar Todos";
		this.cbselectall.UseVisualStyleBackColor = false;
		this.cbselectall.CheckedChanged += new System.EventHandler(this.cbselectall_CheckedChanged);
		this.txt_accressep.Location = new System.Drawing.Point(326, 224);
		this.txt_accressep.Name = "txt_accressep";
		this.txt_accressep.ReadOnly = true;
		this.txt_accressep.Size = new System.Drawing.Size(65, 20);
		this.txt_accressep.TabIndex = 141;
		this.txt_accressep.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txt_accressep_KeyDown);
		this.label28.AutoSize = true;
		this.label28.BackColor = System.Drawing.Color.Black;
		this.label28.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.label28.ForeColor = System.Drawing.Color.White;
		this.label28.Location = new System.Drawing.Point(222, 227);
		this.label28.Name = "label28";
		this.label28.Size = new System.Drawing.Size(98, 13);
		this.label28.TabIndex = 140;
		this.label28.Text = "Aceitar Ress Sacer";
		this.cb_autorecall.AutoSize = true;
		this.cb_autorecall.BackColor = System.Drawing.Color.Black;
		this.cb_autorecall.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_autorecall.ForeColor = System.Drawing.Color.White;
		this.cb_autorecall.Location = new System.Drawing.Point(159, 82);
		this.cb_autorecall.Name = "cb_autorecall";
		this.cb_autorecall.Size = new System.Drawing.Size(89, 19);
		this.cb_autorecall.TabIndex = 144;
		this.cb_autorecall.Text = "Auto Recall";
		this.cb_autorecall.UseVisualStyleBackColor = false;
		this.cb_resscomep.AutoSize = true;
		this.cb_resscomep.BackColor = System.Drawing.Color.Black;
		this.cb_resscomep.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
		this.cb_resscomep.ForeColor = System.Drawing.Color.White;
		this.cb_resscomep.Location = new System.Drawing.Point(159, 105);
		this.cb_resscomep.Name = "cb_resscomep";
		this.cb_resscomep.Size = new System.Drawing.Size(124, 19);
		this.cb_resscomep.TabIndex = 145;
		this.cb_resscomep.Text = "Auto Ress com EP";
		this.cb_resscomep.UseVisualStyleBackColor = false;
		this.notifyIcon1.Icon = (System.Drawing.Icon)resources.GetObject("notifyIcon1.Icon");
		this.notifyIcon1.Text = "notifyIcon1";
		this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);
		this.AllowDrop = true;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.Black;
		this.BackgroundImage = Auto_Target.Properties.Resources.f59094c87727127e30d1a4aef008da34;
		this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
		base.ClientSize = new System.Drawing.Size(403, 522);
		base.Controls.Add(this.cbselectall);
		base.Controls.Add(this.button22);
		base.Controls.Add(this.label27);
		base.Controls.Add(this.flpJogadores);
		base.Controls.Add(this.listBox1);
		base.Controls.Add(this.listBoxSecundario);
		base.Controls.Add(this.listBoxPrimario);
		base.Controls.Add(this.label26);
		base.Controls.Add(this.cbataqueautomatico);
		base.Controls.Add(this.cbstartstop);
		base.Controls.Add(this.txt_seguir);
		base.Controls.Add(this.label22);
		base.Controls.Add(this.cb_remontar);
		base.Controls.Add(this.cb_autopot);
		base.Controls.Add(this.button21);
		base.Controls.Add(this.button20);
		base.Controls.Add(this.cbfastfly);
		base.Controls.Add(this.cbautocura);
		base.Controls.Add(this.txt_teleportar);
		base.Controls.Add(this.label21);
		base.Controls.Add(this.rbmodo2atkKey);
		base.Controls.Add(this.rbmodo1atkHook);
		base.Controls.Add(this.cb_skilldaimon);
		base.Controls.Add(this.txt_skilldaimon);
		base.Controls.Add(this.label20);
		base.Controls.Add(this.txt_autopt);
		base.Controls.Add(this.label19);
		base.Controls.Add(this.cb_pegaritem);
		base.Controls.Add(this.txt_cataritem);
		base.Controls.Add(this.label18);
		base.Controls.Add(this.txt_bufar);
		base.Controls.Add(this.label33);
		base.Controls.Add(this.txt_atacar);
		base.Controls.Add(this.label9);
		base.Controls.Add(this.txt_meditar);
		base.Controls.Add(this.label10);
		base.Controls.Add(this.txt_autof12);
		base.Controls.Add(this.label11);
		base.Controls.Add(this.cb_autof12);
		base.Controls.Add(this.cbx_person9);
		base.Controls.Add(this.cbx_person8);
		base.Controls.Add(this.cbx_person7);
		base.Controls.Add(this.cbx_person6);
		base.Controls.Add(this.cbx_person5);
		base.Controls.Add(this.cbx_person4);
		base.Controls.Add(this.cbx_person3);
		base.Controls.Add(this.cbx_person2);
		base.Controls.Add(this.cbx_person1);
		base.Controls.Add(this.panel4);
		base.Controls.Add(this.cb_autoquest);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.button17);
		base.Controls.Add(this.textBox16);
		base.Controls.Add(this.checkBox27);
		base.Controls.Add(this.cb_seguir);
		base.Controls.Add(this.label24);
		base.Controls.Add(this.label23);
		base.Controls.Add(this.checkBox25);
		base.Controls.Add(this.button16);
		base.Controls.Add(this.checkBox24);
		base.Controls.Add(this.button14);
		base.Controls.Add(this.cb_autotg);
		base.Controls.Add(this.textBox15);
		base.Controls.Add(this.button13);
		base.Controls.Add(this.cb_ress);
		base.Controls.Add(this.cb_person10);
		base.Controls.Add(this.cb_person7);
		base.Controls.Add(this.cb_person9);
		base.Controls.Add(this.cb_person6a);
		base.Controls.Add(this.cb_person8);
		base.Controls.Add(this.checkBox12);
		base.Controls.Add(this.textBox14);
		base.Controls.Add(this.button15);
		base.Controls.Add(this.label13);
		base.Controls.Add(this.cb_autotele);
		base.Controls.Add(this.cb_person6);
		base.Controls.Add(this.button12);
		base.Controls.Add(this.button11);
		base.Controls.Add(this.checkBox22);
		base.Controls.Add(this.cb_person2);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.cb_person4);
		base.Controls.Add(this.cb_autopt);
		base.Controls.Add(this.panel1);
		base.Controls.Add(this.checkBox23);
		base.Controls.Add(this.cb_person1);
		base.Controls.Add(this.label16);
		base.Controls.Add(this.cb_person3);
		base.Controls.Add(this.label7);
		base.Controls.Add(this.label15);
		base.Controls.Add(this.textBox10);
		base.Controls.Add(this.textBox13);
		base.Controls.Add(this.textBox12);
		base.Controls.Add(this.cb_attack);
		base.Controls.Add(this.label12);
		base.Controls.Add(this.cb_buff);
		base.Controls.Add(this.textBox11);
		base.Controls.Add(this.label14);
		base.Controls.Add(this.checkBox18);
		base.Controls.Add(this.checkBox17);
		base.Controls.Add(this.label6);
		base.Controls.Add(this.checkBox16);
		base.Controls.Add(this.comboBox6);
		base.Controls.Add(this.checkBox15);
		base.Controls.Add(this.textBox9);
		base.Controls.Add(this.checkBox14);
		base.Controls.Add(this.checkBox10);
		base.Controls.Add(this.checkBox13);
		base.Controls.Add(this.label5);
		base.Controls.Add(this.checkBox21);
		base.Controls.Add(this.textBox8);
		base.Controls.Add(this.button9);
		base.Controls.Add(this.button10);
		base.Controls.Add(this.tg);
		base.Controls.Add(this.checkBox9);
		base.Controls.Add(this.textBox7);
		base.Controls.Add(this.textBox6);
		base.Controls.Add(this.checkBox8);
		base.Controls.Add(this.comboBox5);
		base.Controls.Add(this.checkBox7);
		base.Controls.Add(this.comboBox4);
		base.Controls.Add(this.checkBox6);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.checkBox5);
		base.Controls.Add(this.textBox5);
		base.Controls.Add(this.button8);
		base.Controls.Add(this.checkBox4);
		base.Controls.Add(this.button7);
		base.Controls.Add(this.textBox4);
		base.Controls.Add(this.textBox3);
		base.Controls.Add(this.textBox2);
		base.Controls.Add(this.checkBox3);
		base.Controls.Add(this.checkBox2);
		base.Controls.Add(this.button6);
		base.Controls.Add(this.button5);
		base.Controls.Add(this.comboBox3);
		base.Controls.Add(this.textBox1);
		base.Controls.Add(this.comboBox2);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.checkBox1);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.panel3);
		base.Controls.Add(this.cbteclaatalho);
		base.Controls.Add(this.cb_pular);
		base.Controls.Add(this.cb_autorecall);
		base.Controls.Add(this.txt_accressep);
		base.Controls.Add(this.label28);
		base.Controls.Add(this.txt_remontarpt);
		base.Controls.Add(this.label25);
		base.Controls.Add(this.cb_resscomep);
		base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "Form1";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "''''''''''''''''''''''''''";
		base.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
		base.Load += new System.EventHandler(this.Form1_Load);
		base.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseDown);
		base.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Form1_MouseMove);
		base.Resize += new System.EventHandler(this.Form1_Resize);
		this.panel3.ResumeLayout(false);
		this.panel3.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		this.panel4.ResumeLayout(false);
		this.panel4.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}
}
