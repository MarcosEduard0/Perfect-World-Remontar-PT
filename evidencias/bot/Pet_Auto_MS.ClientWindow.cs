using System;
using System.Diagnostics;

namespace Pet_Auto_MS;

public class ClientWindow
{
	public string Name { get; set; }

	public string windowname { get; set; }

	public int ProcessId { get; set; }

	public IntPtr hwnd { get; set; }

	public Process Process => Process.GetProcessById(ProcessId);

	public ClientWindow(string name, int process_id, IntPtr hwnd)
	{
		Name = name;
		ProcessId = process_id;
		this.hwnd = hwnd;
	}

	public ClientWindow(string windowname)
	{
		this.windowname = windowname;
	}

	public override string ToString()
	{
		return Name;
	}
}
