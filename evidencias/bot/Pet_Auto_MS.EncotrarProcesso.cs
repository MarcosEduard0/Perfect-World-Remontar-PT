using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Auto_Target;
using PWFrameWork;
using Read_Write_ProcessMemory;

namespace Pet_Auto_MS;

internal class EncotrarProcesso
{
	public IEnumerable<ClientWindow> ClientWindows
	{
		get
		{
			IntPtr hwnd = IntPtr.Zero;
			while (true)
			{
				hwnd = WinApi.FindWindowEx(IntPtr.Zero, hwnd, "ElementClient Window", null);
				if (!(hwnd == IntPtr.Zero))
				{
					WinApi.GetWindowThreadProcessId(hwnd, out var lpdwProcessId);
					IntPtr hwnd2 = OpenProcess(WinApi.ProcessAccessFlags.All, bInheritHandle: false, lpdwProcessId);
					string text = new Memoria64(lpdwProcessId, null).ReadMultPointerString(att.BaseAdr, 30, att.nome);
					if (text != "")
					{
						string name = $"Nome: {text} ";
						yield return new ClientWindow(name, lpdwProcessId, hwnd2);
					}
					else
					{
						yield return new ClientWindow(WinApi.GetWindowText(hwnd), lpdwProcessId, hwnd2);
					}
					continue;
				}
				break;
			}
		}
	}

	[DllImport("kernel32.dll")]
	private static extern IntPtr OpenProcess(WinApi.ProcessAccessFlags dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, int dwProcessId);
}
