using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Auto_Target;
using Flay_Haker;
using PerfectWorld;
using Pet_Auto_MS;
using Read_Write_ProcessMemory;

public class JogadorUI
{
	public ClientWindow Client;

	public Memoria64 Memoria;

	public ArrayInventory inv;

	public PacketSender Packet;

	public IntPtr CharSec;

	public Process ProcessoId;

	public Panel PainelUI;

	public CheckBox CheckSecundario;

	public RadioButton RadioPrincipal;

	public CheckBox CheckPrimario;

	public Label LabelNome;

	public string NomePersonagem;

	public string ClasseSigla;

	private const uint PROCESS_ALL_ACCESS = 2035711u;

	public IntPtr HandleProcesso { get; set; }

	public bool IsPrincipal => RadioPrincipal.Checked;

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern bool CloseHandle(IntPtr hObject);

	public JogadorUI(ClientWindow client, Action<JogadorUI> onSelecionadoPrincipal, int larguraPainel)
	{
		JogadorUI jogadorUI = this;
		Client = client;
		ProcessoId = Process.GetProcessById(client.ProcessId);
		IntPtr intPtr = OpenProcess(2035711u, bInheritHandle: false, client.ProcessId);
		if (intPtr == IntPtr.Zero)
		{
			int lastWin32Error = Marshal.GetLastWin32Error();
			MessageBox.Show($"Falha ao abrir processo com PROCESS_ALL_ACCESS.\nErro: {lastWin32Error}\nTentando com permissões padrão...");
			intPtr = MemFunctions.OpenProcess(client.ProcessId);
			if (intPtr == IntPtr.Zero)
			{
				MessageBox.Show($"Falha crítica ao abrir processo PID {client.ProcessId}.\nExecute como administrador!");
			}
		}
		HandleProcesso = intPtr;
		Memoria = new Memoria64(client.ProcessId, ProcessoId);
		inv = new ArrayInventory(Memoria, client.ProcessId, client.hwnd, ProcessoId);
		Packet = new PacketSender(intPtr);
		CharSec = ProcessoId.MainWindowHandle;
		NomePersonagem = LerNomeDoPersonagem();
		ClasseSigla = LerClasseDoPersonagem();
		RenomearJanela(ClasseSigla + " | " + NomePersonagem);
		PainelUI = new Panel
		{
			Width = larguraPainel - 5,
			Height = 25,
			BackColor = Color.FromArgb(60, 60, 60),
			Margin = new Padding(0),
			BorderStyle = BorderStyle.None
		};
		CheckSecundario = new CheckBox
		{
			Text = ClasseSigla + " " + NomePersonagem,
			Location = new Point(0, 8),
			ForeColor = Color.LimeGreen,
			BackColor = Color.Transparent,
			AutoSize = true,
			Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular)
		};
		RadioPrincipal = new RadioButton
		{
			Text = "Principal",
			AutoSize = true,
			ForeColor = Color.Orange,
			BackColor = Color.Transparent,
			Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular),
			Anchor = (AnchorStyles.Top | AnchorStyles.Right)
		};
		PainelUI.Controls.Add(CheckSecundario);
		PainelUI.Controls.Add(RadioPrincipal);
		RadioPrincipal.CheckedChanged += (object s, EventArgs e) =>
		{
			if (jogadorUI.RadioPrincipal.Checked)
			{
				onSelecionadoPrincipal?.Invoke(jogadorUI);
			}
		};
		RadioPrincipal.Location = new Point(PainelUI.ClientSize.Width - RadioPrincipal.Width, 8);
	}

	private string LerNomeDoPersonagem()
	{
		try
		{
			long baseAdr = att.BaseAdr;
			int[] offsetlist = new int[4]
			{
				att.str,
				att.charptr,
				att.offname1,
				0
			};
			return Memoria.ReadMultPointerString(baseAdr, 30, offsetlist).Split(new char[1])[0];
		}
		catch
		{
			return "Desconhecido";
		}
	}

	private string LerClasseDoPersonagem()
	{
		try
		{
			int classeID = Memoria.ReadMultPointerInt(att.BaseAdr, att.classeid);
			return ClasseID(classeID);
		}
		catch
		{
			return "??";
		}
	}

	private void RenomearJanela(string nomeJanela)
	{
		try
		{
			if (nomeJanela.Length > 20)
			{
				nomeJanela = nomeJanela.Substring(0, 20) + "...";
			}
			Memoria.MudarNomeJanela(nomeJanela);
		}
		catch (Exception ex)
		{
			Console.WriteLine("Erro ao renomear janela: " + ex.Message);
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
			result = "DF";
			break;
		}
		return result;
	}
}
