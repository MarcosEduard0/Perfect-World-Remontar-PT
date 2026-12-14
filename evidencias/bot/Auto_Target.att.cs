namespace Auto_Target;

public static class att
{
	public static long BaseAdr = 5398563528L;

	public static long packet = 5383874096L;

	public static long BaseNumerosAccPT = 5398417440L;

	public static long BaseAdrtelinhagrupo = 5399964144L;

	public static long BaseAdrTelinhamap = 5397472288L;

	public static long BaseAdrTelinhamap1 = 5399789680L;

	public static long BaseAdrTelinhamap2 = 5393021584L;

	public static long BaseAdrTelinhamap3 = 5396936368L;

	public static long BaseAdrtelinhaabrirmapaonoff = 5399789680L;

	public static long BaseUnfreeze = 5399967904L;

	public static long BaseAdrtelinhanpc = 5399964144L;

	public static long BaseAdrTelinhamaponoff = 5397472288L;

	public static long BaseAccPT = 5398417464L;

	public static long BaseRecall = 5397472288L;

	public static long vibeinfinita = 5386409857L;

	public static int[] telinharecallonoff = new int[4] { 832, 928, 1176, 32 };

	public static int[] slotvoo = new int[6] { 56, 120, 7568, 24, 96, 12 };

	public static int[] countPT = new int[4] { 56, 120, 3656, 40 };

	public static int[] tp = new int[3] { 2584, 1880, 3904 };

	public static int[] hp = new int[3] { 56, 120, 2412 };

	public static int[] nome = new int[4] { 56, 120, 3432, 0 };

	public static int[] vooOffOn = new int[3] { 56, 120, 3460 };

	public static int[] tg = new int[3] { 56, 120, 2852 };

	public static int[] idlider = new int[4] { 56, 120, 3656, 8 };

	public static int[] meuid = new int[3] { 56, 120, 2392 };

	public static int[] skillid = new int[4] { 56, 120, 3696, 16 };

	public static int[] AttackStatus = new int[3] { 56, 120, 5621 };

	public static int[] telinhagrupo = new int[2] { 1456, 216 };

	public static int[] telinhagrupox = new int[2] { 1456, 224 };

	public static int[] telinhagrupoy = new int[2] { 1456, 228 };

	public static int[] telinhamaponoff = new int[5] { 1496, 520, 32, 40, 72 };

	public static int[] telinhamaponoff2 = new int[4] { 440, 16, 8, 32 };

	public static int[] idtelinha = new int[2] { 1456, 384 };

	public static int[] idpedrateleport = new int[6] { 56, 120, 7016, 24, 8, 12 };

	public static int[] mapatelinhaid = new int[5] { 1120, 2408, 928, 944, 320 };

	public static int[] mapatelinhaid1 = new int[5] { 440, 16, 8, 944, 320 };

	public static int[] mapatelinhaid2 = new int[3] { 1496, 936, 320 };

	public static int[] actionstructmoveMode = new int[4] { 56, 120, 11800, 112 };

	public static int[] actionstructmove = new int[6] { 56, 120, 11800, 48, 0, 52 };

	public static int[] telinhaabrirmapaonoff = new int[6] { 440, 80, 8, 696, 16, 276 };

	public static int[] x = new int[3] { 56, 120, 72 };

	public static int[] y = new int[3] { 56, 120, 76 };

	public static int[] z = new int[3] { 56, 120, 80 };

	public static int[] classeid = new int[3] { 56, 120, 3448 };

	public static int[] telinhanpc = new int[3] { 800, 936, 276 };

	public static int[] questcount = new int[5] { 56, 120, 11736, 16, 0 };

	public static int[] questadr = new int[5] { 56, 120, 11472, 16, 8 };

	public static int[] accPTnumeros = new int[1] { 32 };

	public static int[] coutArrayinvetory = new int[4] { 56, 120, 7560, 32 };

	public static int[] moedadebosta = new int[3] { 56, 120, 2780 };

	public static int[] moedademerda = new int[3] { 56, 120, 2784 };

	public static int[] meditaronoff = new int[3] { 56, 120, 1304 };

	public static int str = 56;

	public static int charptr = 120;

	public static int myid = 2392;

	public static int offname1 = 3432;

	public static int[] AddOffset(int[] originalOffsets, int additionalOffset)
	{
		int[] array = new int[originalOffsets.Length + 1];
		originalOffsets.CopyTo(array, 0);
		array[array.Length - 1] = additionalOffset;
		return array;
	}
}
