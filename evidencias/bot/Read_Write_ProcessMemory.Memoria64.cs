using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace Read_Write_ProcessMemory;

public class Memoria64
{
	private delegate bool EnumWindowsProc(IntPtr hWnd, int lParam);

	public enum WMessages
	{
		WM_LBUTTONDOWN = 513,
		WM_LBUTTONUP = 514,
		WM_RBUTTONDOWN = 516,
		WM_RBUTTONUP = 517
	}

	public enum VK
	{
		VK_LBUTTON = 1,
		VK_RBUTTON = 2,
		VK_CANCEL = 3,
		VK_MBUTTON = 4,
		VK_XBUTTON1 = 5,
		VK_XBUTTON2 = 6,
		VK_BACK = 8,
		VK_TAB = 9,
		VK_CLEAR = 12,
		VK_RETURN = 13,
		VK_SHIFT = 16,
		VK_CONTROL = 17,
		VK_MENU = 18,
		VK_PAUSE = 19,
		VK_CAPITAL = 20,
		VK_KANA = 21,
		VK_HANGEUL = VK_KANA,
		VK_HANGUL = VK_KANA,
		VK_JUNJA = 23,
		VK_FINAL = 24,
		VK_HANJA = 25,
		VK_KANJI = VK_HANJA,
		VK_ESCAPE = 27,
		VK_CONVERT = 28,
		VK_NONCONVERT = 29,
		VK_ACCEPT = 30,
		VK_MODECHANGE = 31,
		VK_SPACE = 32,
		VK_PRIOR = 33,
		VK_NEXT = 34,
		VK_END = 35,
		VK_HOME = 36,
		VK_LEFT = 37,
		VK_UP = 38,
		VK_RIGHT = 39,
		VK_DOWN = 40,
		VK_SELECT = 41,
		VK_PRINT = 42,
		VK_EXECUTE = 43,
		VK_SNAPSHOT = 44,
		VK_INSERT = 45,
		VK_DELETE = 46,
		VK_HELP = 47,
		VK_LWIN = 91,
		VK_RWIN = 92,
		VK_APPS = 93,
		VK_SLEEP = 95,
		VK_NUMPAD0 = 96,
		VK_NUMPAD1 = 97,
		VK_NUMPAD2 = 98,
		VK_NUMPAD3 = 99,
		VK_NUMPAD4 = 100,
		VK_NUMPAD5 = 101,
		VK_NUMPAD6 = 102,
		VK_NUMPAD7 = 103,
		VK_NUMPAD8 = 104,
		VK_NUMPAD9 = 105,
		VK_MULTIPLY = 106,
		VK_0 = 48,
		VK_1 = 49,
		VK_2 = 50,
		VK_3 = 51,
		VK_4 = 52,
		VK_5 = 53,
		VK_6 = 54,
		VK_7 = 55,
		VK_8 = 56,
		VK_9 = 57,
		VK_a = 65,
		VK_b = 66,
		VK_c = 67,
		VK_d = 68,
		VK_e = 69,
		VK_f = 70,
		VK_g = 71,
		VK_h = 72,
		VK_i = 73,
		VK_j = 74,
		VK_k = 75,
		VK_l = 76,
		VK_m = 77,
		VK_n = 78,
		VK_o = 79,
		VK_p = 80,
		VK_q = 81,
		VK_r = 82,
		VK_s = 83,
		VK_t = 84,
		VK_u = 85,
		VK_v = 86,
		VK_w = 87,
		VK_x = 88,
		VK_y = 89,
		VK_z = 90,
		VK_ADD = 107,
		VK_SEPARATOR = 108,
		VK_SUBTRACT = 109,
		VK_DECIMAL = 110,
		VK_DIVIDE = 111,
		VK_F1 = 112,
		VK_F2 = 113,
		VK_F3 = 114,
		VK_F4 = 115,
		VK_F5 = 116,
		VK_F6 = 117,
		VK_F7 = 118,
		VK_F8 = 119,
		VK_F9 = 120,
		VK_F10 = 121,
		VK_F11 = 122,
		VK_F12 = 123,
		VK_F13 = 124,
		VK_F14 = 125,
		VK_F15 = 126,
		VK_F16 = 127,
		VK_F17 = 128,
		VK_F18 = 129,
		VK_F19 = 130,
		VK_F20 = 131,
		VK_F21 = 132,
		VK_F22 = 133,
		VK_F23 = 134,
		VK_F24 = 135,
		VK_NUMLOCK = 144,
		VK_SCROLL = 145,
		VK_OEM_NEC_EQUAL = 146,
		VK_OEM_FJ_JISHO = VK_OEM_NEC_EQUAL,
		VK_OEM_FJ_MASSHOU = 147,
		VK_OEM_FJ_TOUROKU = 148,
		VK_OEM_FJ_LOYA = 149,
		VK_OEM_FJ_ROYA = 150,
		VK_LSHIFT = 160,
		VK_RSHIFT = 161,
		VK_LCONTROL = 162,
		VK_RCONTROL = 163,
		VK_LMENU = 164,
		VK_RMENU = 165,
		VK_BROWSER_BACK = 166,
		VK_BROWSER_FORWARD = 167,
		VK_BROWSER_REFRESH = 168,
		VK_BROWSER_STOP = 169,
		VK_BROWSER_SEARCH = 170,
		VK_BROWSER_FAVORITES = 171,
		VK_BROWSER_HOME = 172,
		VK_VOLUME_MUTE = 173,
		VK_VOLUME_DOWN = 174,
		VK_VOLUME_UP = 175,
		VK_MEDIA_NEXT_TRACK = 176,
		VK_MEDIA_PREV_TRACK = 177,
		VK_MEDIA_STOP = 178,
		VK_MEDIA_PLAY_PAUSE = 179,
		VK_LAUNCH_MAIL = 180,
		VK_LAUNCH_MEDIA_SELECT = 181,
		VK_LAUNCH_APP1 = 182,
		VK_LAUNCH_APP2 = 183,
		VK_OEM_1 = 186,
		VK_OEM_PLUS = 187,
		VK_OEM_COMMA = 188,
		VK_OEM_MINUS = 189,
		VK_OEM_PERIOD = 190,
		VK_OEM_2 = 191,
		VK_OEM_3 = 192,
		VK_OEM_4 = 219,
		VK_OEM_5 = 220,
		VK_OEM_6 = 221,
		VK_OEM_7 = 222,
		VK_OEM_8 = 223,
		VK_OEM_AX = 225,
		VK_OEM_102 = 226,
		VK_ICO_HELP = 227,
		VK_ICO_00 = 228,
		VK_PROCESSKEY = 229,
		VK_ICO_CLEAR = 230,
		VK_PACKET = 231,
		VK_OEM_RESET = 233,
		VK_OEM_JUMP = 234,
		VK_OEM_PA1 = 235,
		VK_OEM_PA2 = 236,
		VK_OEM_PA3 = 237,
		VK_OEM_WSCTRL = 238,
		VK_OEM_CUSEL = 239,
		VK_OEM_ATTN = 240,
		VK_OEM_FINISH = 241,
		VK_OEM_COPY = 242,
		VK_OEM_AUTO = 243,
		VK_OEM_ENLW = 244,
		VK_OEM_BACKTAB = 245,
		VK_ATTN = 246,
		VK_CRSEL = 247,
		VK_EXSEL = 248,
		VK_EREOF = 249,
		VK_PLAY = 250,
		VK_ZOOM = 251,
		VK_NONAME = 252,
		VK_PA1 = 253,
		VK_OEM_CLEAR = 254
	}

	private int PROCESS_ALL_ACCESS = 2035711;

	private int ProcID;

	public Process Proc;

	private const VK VK_CONTROL = VK.VK_CONTROL;

	private const VK VK_MENU = VK.VK_MENU;

	private const VK VK_SHIFT = VK.VK_SHIFT;

	private const uint WM_KEYDOWN = 256u;

	private const uint WM_KEYUP = 257u;

	public const int KEYEVENTF_KEYDOWN = 0;

	public const int KEYEVENTF_EXTENDEDKEY = 1;

	public const int KEYEVENTF_KEYUP = 2;

	public const int VK_LCONTROL = 162;

	private const int MOUSEEVENTF_LEFTDOWN = 2;

	private const int MOUSEEVENTF_LEFTUP = 4;

	private const int MOUSEEVENTF_RIGHTDOWN = 8;

	private const int MOUSEEVENTF_RIGHTUP = 16;

	private const uint MAPVK_VK_TO_VSC = 0u;

	[DllImport("USER32.DLL")]
	private static extern bool EnumWindows(EnumWindowsProc enumFunc, int lParam);

	[DllImport("USER32.DLL")]
	private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

	[DllImport("USER32.DLL")]
	private static extern int GetWindowTextLength(IntPtr hWnd);

	[DllImport("USER32.DLL")]
	private static extern bool IsWindowVisible(IntPtr hWnd);

	[DllImport("USER32.DLL")]
	private static extern IntPtr GetShellWindow();

	[DllImport("user32.dll")]
	private static extern bool SetWindowText(IntPtr hwnd, string windowname);

	[DllImport("Kernel32.dll")]
	private static extern int CloseHandle(IntPtr hwnd);

	[DllImport("Kernel32.dll")]
	private static extern IntPtr OpenProcess(int acc, int hw, int processID);

	[DllImport("Kernel32.dll")]
	private static extern int ReadProcessMemory(IntPtr hwnd, long adr, [In][Out] byte[] buf, int size, out int ptreturn);

	[DllImport("Kernel32.dll")]
	private static extern int WriteProcessMemory(IntPtr hwnd, long adr, [In][Out] byte[] buf, int size, out int ptreturn);

	[DllImport("user32.dll")]
	private static extern bool GetKeyState(VK key);

	[DllImport("user32.dll")]
	private static extern bool GetAsyncKeyState(Keys key);

	[DllImport("user32.dll", SetLastError = true)]
	private static extern bool keybd_event(Keys bVk, byte bScan, int dwFlags, int dwExtraInfo);

	[DllImport("user32.dll")]
	private static extern bool PostMessage(IntPtr hWnd, uint Msg, VK wParam, int lParam);

	[DllImport("user32.dll", CharSet = CharSet.Auto)]
	private static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr w, IntPtr l);

	[DllImport("user32.dll")]
	private static extern void mouse_event(int dwFlags, int dx, int dy, int dwData, int dwExtraInfo);

	public Memoria64(int ProcessID, Process proc)
	{
		try
		{
			ProcID = ProcessID;
			Proc = proc;
		}
		catch (Exception)
		{
			MessageBox.Show("Por Favor Abra O Game Primeiro!", "Atencao");
		}
		Proc = proc;
	}

	public long BaseModule(string Moduledll)
	{
		long result = 0L;
		Process processById = Process.GetProcessById(ProcID);
		if (ProcID != 0)
		{
			foreach (ProcessModule module in processById.Modules)
			{
				if (module.ModuleName.Equals(Moduledll))
				{
					result = (long)module.BaseAddress;
				}
			}
		}
		return result;
	}

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);

	public void MemWriteBytes(long address, byte[] value)
	{
		WriteProcessMemory(OpenProcesso(), address, value, value.Length, out var _);
	}

	private IntPtr OpenProcesso()
	{
		return OpenProcess(PROCESS_ALL_ACCESS, 1, ProcID);
	}

	public long AllocateMemoryNear(long nearAddress, int size)
	{
		IntPtr intPtr = OpenProcesso();
		if (intPtr == IntPtr.Zero)
		{
			return 0L;
		}
		long num = nearAddress - 1879048192;
		long num2 = nearAddress + 1879048192;
		for (long num3 = num; num3 < num2; num3 += 65536)
		{
			IntPtr intPtr2 = VirtualAllocEx(intPtr, (IntPtr)num3, (uint)size, 12288u, 64u);
			if (intPtr2 != IntPtr.Zero)
			{
				return (long)intPtr2;
			}
		}
		return 0L;
	}

	private int ReadMam(long adr, int size, out byte[] buf)
	{
		IntPtr hwnd = IntPtr.Zero;
		if (ProcID != 0)
		{
			hwnd = OpenProcess(PROCESS_ALL_ACCESS, 1, ProcID);
		}
		buf = new byte[size];
		ReadProcessMemory(hwnd, adr, buf, size, out var ptreturn);
		CloseHandle(hwnd);
		return ptreturn;
	}

	public long ReadMultPointAddres(long adr, params int[] offsetList)
	{
		long num = adr;
		for (int i = 0; i < offsetList.Length; i++)
		{
			ReadMam(num, 8, out var buf);
			num = BitConverter.ToInt64(buf, 0) + offsetList[i];
		}
		return num;
	}

	public int ReadInt(long adr)
	{
		ReadMam(adr, 4, out var buf);
		return BitConverter.ToInt32(buf, 0);
	}

	public float ReadFloat(long adr)
	{
		ReadMam(adr, 4, out var buf);
		return BitConverter.ToSingle(buf, 0);
	}

	public double ReadDouble(int adr)
	{
		ReadMam(adr, 8, out var buf);
		return BitConverter.ToDouble(buf, 0);
	}

	public byte[] ReadBytes(long adr, int size)
	{
		ReadMam(adr, size, out var buf);
		return buf;
	}

	public byte ReadByte(long adr)
	{
		ReadMam(adr, 1, out var buf);
		return buf[0];
	}

	public uint ReadByte2b(long adr)
	{
		ReadMam(adr, 4, out var buf);
		return BitConverter.ToUInt16(buf, 0);
	}

	public string ReadString(long adr, int stringize)
	{
		ReadMam(adr, stringize, out var buf);
		return Encoding.Unicode.GetString(buf, 0, stringize);
	}

	public int ReadMultPointerInt(long adr, params int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadInt(adr2);
	}

	public uint ReadMultPointerInt2b(long adr, params int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadByte2b(adr2);
	}

	public float ReadMultPointerFloat(long adr, int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadFloat(adr2);
	}

	public float ReadMultPointerDouble(long adr, int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadFloat(adr2);
	}

	public byte ReadMultPointerByte(long adr, int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadByte(adr2);
	}

	public string ReadMultPointerString(long adr, int stringsize, int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return ReadString(adr2, stringsize);
	}

	public int ReadMultPointer2Bytes(long adr, int[] offsetlist)
	{
		long adr2 = ReadMultPointAddres(adr, offsetlist);
		return (int)ReadByte2b(adr2);
	}

	public byte[] ReadMultPointerBytes(long adr, int size, params int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		return ReadBytes(adr2, size);
	}

	private void WriteMam(long adr, int size, byte[] buf)
	{
		IntPtr hwnd = IntPtr.Zero;
		if (ProcID != 0)
		{
			hwnd = OpenProcess(PROCESS_ALL_ACCESS, 1, ProcID);
		}
		WriteProcessMemory(hwnd, adr, buf, size, out var _);
		CloseHandle(hwnd);
	}

	public void WriteBytes(long adr, byte[] valor)
	{
		WriteMam(adr, valor.Length, valor);
	}

	public void WriteInt(long adr, int valor)
	{
		byte[] bytes = BitConverter.GetBytes(valor);
		WriteMam(adr, 4, bytes);
	}

	public void WriteFloat(long adr, float valor)
	{
		byte[] bytes = BitConverter.GetBytes(valor);
		WriteMam(adr, 8, bytes);
	}

	public void WriteDouble(long adr, double valor)
	{
		byte[] bytes = BitConverter.GetBytes(valor);
		WriteMam(adr, 8, bytes);
	}

	public void WriteByte(long adr, byte valor)
	{
		byte[] bytes = BitConverter.GetBytes(valor);
		WriteMam(adr, 1, bytes);
	}

	public void WriteByte2b(long adr, byte valor)
	{
		byte[] bytes = BitConverter.GetBytes(valor);
		WriteMam(adr, 2, bytes);
	}

	public void WriteString(long adr, string valor)
	{
		byte[] bytes = Encoding.Default.GetBytes(valor);
		WriteMam(adr, 100, bytes);
	}

	public void WriteMultPointerBytes(long adr, byte[] valor, params int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteBytes(adr2, valor);
	}

	public void WriteMultPointerInt(long adr, int valor, params int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteInt(adr2, valor);
	}

	public void WriteMultPointerInt2b(long adr, byte valor, params int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteByte2b(adr2, valor);
	}

	public void WriteMultPointerFloat(long adr, float valor, int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteFloat(adr2, valor);
	}

	public void WriteMultPointerDouble(long adr, double valor, int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteDouble(adr2, valor);
	}

	public void WriteMultPointerByte(long adr, byte valor, int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteByte(adr2, valor);
	}

	public void WriteMultPointerString(long adr, string valor, int[] offsetList)
	{
		long adr2 = ReadMultPointAddres(adr, offsetList);
		WriteString(adr2, valor);
	}

	private static IDictionary<IntPtr, string> GetOpenWindows()
	{
		IntPtr shellWindow = GetShellWindow();
		Dictionary<IntPtr, string> windows = new Dictionary<IntPtr, string>();
		EnumWindows((IntPtr hWnd, int lParam) =>
		{
			if (hWnd == shellWindow)
			{
				return true;
			}
			if (!IsWindowVisible(hWnd))
			{
				return true;
			}
			int windowTextLength = GetWindowTextLength(hWnd);
			if (windowTextLength == 0)
			{
				return true;
			}
			StringBuilder stringBuilder = new StringBuilder(windowTextLength);
			GetWindowText(hWnd, stringBuilder, windowTextLength + 1);
			windows[hWnd] = stringBuilder.ToString();
			return true;
		}, 0);
		return windows;
	}

	public int WindowsOpnenCount(string windowstitle)
	{
		int num = 0;
		foreach (KeyValuePair<IntPtr, string> openWindow in GetOpenWindows())
		{
			_ = openWindow.Key;
			if (openWindow.Value.Contains(windowstitle))
			{
				num++;
			}
		}
		return num;
	}

	public void SetState(ProgressBar pBar, int state)
	{
		SendMessage(pBar.Handle, 1040u, (IntPtr)state, IntPtr.Zero);
	}

	public bool KeyPress(VK key)
	{
		return GetKeyState(key);
	}

	public bool KeyPressAsyc(Keys key)
	{
		return GetAsyncKeyState(key);
	}

	public void KeyBordEvent(Keys key, int time)
	{
		keybd_event(key, 0, 1, 0);
		keybd_event(key, 0, 2, 0);
	}

	public void KeyBordEvent(Keys key, bool dd)
	{
		keybd_event(key, 0, 1, 0);
		keybd_event(key, 0, 2, 0);
	}

	public void MudarNomeJanela(string name)
	{
		SetWindowText(Proc.MainWindowHandle, name);
	}

	public void PostMessager4(IntPtr ptr, VK key)
	{
		PostMessage(ptr, 256u, key, 0);
		Thread.Sleep(1);
		PostMessage(ptr, 257u, key, 0);
	}

	[DllImport("user32.dll")]
	private static extern uint MapVirtualKey(uint uCode, uint uMapType);

	public void PostMessager(VK key)
	{
		IntPtr mainWindowHandle = Process.GetProcessById(ProcID).MainWindowHandle;
		int num = (int)MapVirtualKey((uint)key, 0u);
		int lParam = 1 | (num << 16);
		int lParam2 = 1 | (num << 16) | 0x40000000 | int.MinValue;
		PostMessage(mainWindowHandle, 257u, VK.VK_CONTROL, 0);
		PostMessage(mainWindowHandle, 257u, VK.VK_MENU, 0);
		PostMessage(mainWindowHandle, 257u, VK.VK_SHIFT, 0);
		PostMessage(mainWindowHandle, 256u, key, lParam);
		Thread.Sleep(30);
		PostMessage(mainWindowHandle, 257u, key, lParam2);
	}

	public void MouserClickLeft(int time)
	{
		mouse_event(2, 0, 0, 0, 0);
		Thread.Sleep(time);
		mouse_event(4, 0, 0, 0, 0);
	}

	public void MouserClickLeft()
	{
		mouse_event(2, 0, 0, 0, 0);
	}

	public void MouserClickRight()
	{
		mouse_event(8, 0, 0, 0, 0);
		Thread.Sleep(40);
		mouse_event(16, 0, 0, 0, 0);
	}

	[DllImport("user32.dll", CharSet = CharSet.Unicode, EntryPoint = "PostMessage")]
	private static extern bool PtMgPeitos(IntPtr hWnd, uint Msg, int wParam, int lParam);

	public void ControlClickEquerdo(int px, int py)
	{
		int lParam = MakeLParam(px, py);
		PtMgPeitos(Proc.MainWindowHandle, 513u, 0, lParam);
		Thread.Sleep(1);
		PtMgPeitos(Proc.MainWindowHandle, 514u, 0, lParam);
	}

	public void ControlClickDireito(int px, int py)
	{
		int lParam = MakeLParam(px, py);
		PtMgPeitos(Proc.MainWindowHandle, 516u, 0, lParam);
		PtMgPeitos(Proc.MainWindowHandle, 517u, 0, lParam);
	}

	public static int MakeLParam(int x, int y)
	{
		return (y << 16) | (x & 0xFFFF);
	}

	public IntPtr OpenHamdle(int id)
	{
		return OpenProcess(PROCESS_ALL_ACCESS, 0, id);
	}
}
