using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Auto_Target;
using Read_Write_ProcessMemory;

namespace Flay_Haker;

public class ArrayInventory
{
	public List<InvetArray> ItemsArrayInventory = new List<InvetArray>();

	public List<Mats> ListMats = new List<Mats>();

	public List<ArrayPT> ListPT = new List<ArrayPT>();

	private Memoria64 mam;

	public List<int> ItemsForEquip = new List<int>();

	public ArrayInventory(Memoria64 mam, int ProcessID, IntPtr hHandle, Process p)
	{
		this.mam = mam;
		this.mam = new Memoria64(ProcessID, p);
	}

	public List<ArrayPT> ArrayPT(Memoria64 mam)
	{
		ListPT.Clear();
		int num = mam.ReadMultPointerInt(att.BaseAdr, att.countPT);
		for (int i = 0; i < num; i++)
		{
			ArrayPT arrayPT = new ArrayPT();
			arrayPT.ba = mam.ReadMultPointAddres(att.BaseAdr, 56, 120, 3656, 32, 0) + i * 8;
			arrayPT.id = mam.ReadMultPointerInt(arrayPT.ba, 24);
			ListPT.Add(arrayPT);
		}
		return ListPT;
	}

	public void FindAutoPot(Memoria64 mam, int idProcurado, int valorParaEscrever)
	{
		Inventoriarray(mam);
		foreach (InvetArray item in ItemsArrayInventory)
		{
			if (item.StoneID == idProcurado)
			{
				mam.WriteMultPointerInt(item.BaseAdr, valorParaEscrever, 12);
				break;
			}
		}
	}

	public List<InvetArray> Inventoriarray(Memoria64 mam)
	{
		ItemsArrayInventory.Clear();
		int num = mam.ReadMultPointerInt(att.BaseAdr, att.coutArrayinvetory);
		for (int i = 0; i < num; i++)
		{
			InvetArray invetArray = new InvetArray();
			invetArray.BaseAdr = mam.ReadMultPointAddres(att.BaseAdr, 56, 120, 7560, 24, 0) + i * 8;
			invetArray.StoneID = mam.ReadMultPointerInt(invetArray.BaseAdr, 12);
			invetArray.Caunt = mam.ReadMultPointerInt(invetArray.BaseAdr, 24);
			ItemsArrayInventory.Add(invetArray);
		}
		return ItemsArrayInventory;
	}

	private float GetDistance(float[] mycord, float[] enemycord)
	{
		return (float)Math.Sqrt((mycord[0] - enemycord[0]) * (mycord[0] - enemycord[0]) + (mycord[1] - enemycord[1]) * (mycord[1] - enemycord[1]) + (mycord[2] - enemycord[2]) * (mycord[2] - enemycord[2]));
	}

	public int FindItemByID(int itemID, Memoria64 mam)
	{
		return Inventoriarray(mam).FindIndex((InvetArray a) => a.StoneID == itemID);
	}

	public void LoadItemsForEquip(string configFilePath)
	{
		if (File.Exists(configFilePath))
		{
			ItemsForEquip = (from line in File.ReadAllLines(configFilePath)
				where !string.IsNullOrWhiteSpace(line)
				select line).Select(int.Parse).ToList();
		}
	}

	public void SaveFoundItemsToFile(List<int> foundItems, string filePath)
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

	public List<int> FindItemsInInventory(Memoria64 mam)
	{
		Inventoriarray(mam);
		return ItemsForEquip.Where((int itemID) => FindItemByID(itemID, mam) != -1).ToList();
	}
}
