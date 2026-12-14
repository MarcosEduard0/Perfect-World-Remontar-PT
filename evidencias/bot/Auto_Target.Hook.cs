using System;
using System.Diagnostics;
using Read_Write_ProcessMemory;

namespace Auto_Target;

public class Hook
{
	private static Memoria64 mam;

	private static long allocMem;

	public static void Init(Process proc)
	{
		if (mam == null)
		{
			mam = new Memoria64(proc.Id, proc);
		}
	}

	public static void AtivarOpcode(long addr)
	{
		byte[] array = new byte[12]
		{
			198, 129, 170, 0, 0, 0, 1, 233, 0, 0,
			0, 0
		};
		allocMem = mam.AllocateMemoryNear(addr, 2048);
		if (allocMem != 0L)
		{
			BitConverter.GetBytes((int)(addr + 7 - (allocMem + array.Length))).CopyTo(array, 8);
			mam.MemWriteBytes(allocMem, array);
			byte[] array2 = new byte[5] { 233, 0, 0, 0, 0 };
			BitConverter.GetBytes((int)(allocMem - (addr + 5))).CopyTo(array2, 1);
			mam.MemWriteBytes(addr, array2);
			mam.MemWriteBytes(addr + 5, new byte[1] { 144 });
		}
	}

	public static void DesativarOpcode(long addr)
	{
		byte[] value = new byte[7] { 64, 56, 185, 170, 0, 0, 0 };
		mam.MemWriteBytes(addr, value);
	}
}
