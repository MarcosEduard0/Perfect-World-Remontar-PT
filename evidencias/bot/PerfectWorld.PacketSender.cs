using System;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using Auto_Target;

namespace PerfectWorld;

public class PacketSender
{
	private IntPtr pr_processHandle;

	private const int PIPE_MAX_PACKET_SIZE = 8192;

	private Thread pipeReceiverThread;

	private NamedPipeServerStream pipeServer;

	private volatile bool pipeReceiverRunning;

	private volatile bool receivingPipePackets;

	private int pipeReceiverPid;

	private long RBA = att.BaseAdr;

	private long pacall = att.packet;

	private int aceptrecal;

	private byte[] aceptrecalrev;

	private byte[] aceptrecalpkt = new byte[8] { 130, 0, 0, 1, 0, 0, 0, 0 };

	private int convertermoedas;

	private byte[] convertermoedasrev;

	private byte[] convertermoedaspkt = new byte[7] { 234, 0, 1, 12, 0, 0, 0 };

	private int voar;

	private byte[] voarrev;

	private byte[] voarPKT = new byte[10] { 40, 0, 1, 1, 12, 0, 215, 200, 0, 0 };

	private int UparDaimon;

	private byte[] UparDaimonrev;

	private byte[] UparDaimonpkt = new byte[7] { 113, 0, 0, 0, 0, 0, 1 };

	private int canceltgAddress;

	private byte[] canceltgAddressRev;

	private byte[] canceltgPkt = new byte[2] { 8, 0 };

	private int entregarQuest;

	private byte[] entregarQuestrev;

	private byte[] entregarQuestPKT = new byte[18]
	{
		37, 0, 6, 0, 0, 0, 8, 0, 0, 0,
		217, 34, 0, 0, 0, 0, 0, 0
	};

	private int teleportar1234;

	private byte[] teleportar1234rev;

	private byte[] teleportar1234pkt = new byte[14]
	{
		109, 0, 0, 1, 1, 0, 18, 232, 0, 0,
		50, 28, 0, 0
	};

	private int teletele;

	private byte[] teletelerev;

	private byte[] teletelepkt = new byte[17]
	{
		109, 0, 0, 5, 0, 1, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0
	};

	private int teleportar123;

	private byte[] teleportar123rev;

	private byte[] teleportar123pkt = new byte[14]
	{
		109, 0, 0, 1, 16, 0, 15, 56, 0, 0,
		141, 10, 0, 0
	};

	private int accpt;

	private byte[] accptrev;

	private byte[] accptpkt = new byte[10] { 28, 0, 176, 20, 1, 0, 3, 126, 24, 103 };

	private int missaovelhomisterioso;

	private byte[] missaovelhomisteriosorev;

	private byte[] missaovelhomisteriosopkt = new byte[22]
	{
		37, 0, 7, 0, 0, 0, 12, 0, 0, 0,
		234, 80, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	private int forjarbolsaNPCAjudaDG;

	private byte[] forjarbolsaNPCAjudaDGrev;

	private byte[] forjarbolsaNPCAjudaDGpkt = new byte[21]
	{
		37, 0, 12, 0, 0, 0, 12, 0, 0, 0,
		0, 0, 0, 0, 116, 213, 0, 0, 1, 0,
		0
	};

	private int teleportarDGNIRVANA;

	private byte[] teleportarDGNIRVANArev;

	private byte[] teleportarDGNIRVANApkt = new byte[22]
	{
		37, 0, 7, 0, 0, 0, 12, 0, 0, 0,
		54, 81, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	private int acceptGroup;

	private byte[] acceptGrouprev;

	private byte[] acceptGrouppkt = new byte[10] { 28, 0, 225, 64, 0, 0, 193, 82, 196, 98 };

	private int sairdapt;

	private byte[] sairdaptrev;

	private byte[] sairdaptpkt = new byte[2] { 30, 0 };

	private int entregarlider;

	private byte[] entregarliderrev;

	private byte[] entregarliderpkt = new byte[6] { 72, 0, 0, 0, 0, 0 };

	private int colcpedravoo;

	private byte[] colpedravooarrev;

	private byte[] colpedravoopkt = new byte[4] { 43, 0, 0, 0 };

	private int pegartg;

	private byte[] pegartgrev;

	private byte[] pegartgpkt = new byte[7] { 2, 0, 0, 0, 0, 0, 161 };

	private int pegartg1;

	private byte[] pegartgrev1;

	private byte[] pegartgpkt1 = new byte[7] { 2, 0, 128, 12, 0, 0, 161 };

	private int teleportResidencia;

	private byte[] teleportResidenciarev;

	private byte[] teleportResidenciapkt = new byte[22]
	{
		37, 0, 7, 0, 0, 0, 12, 0, 0, 0,
		209, 246, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	private int teleportResidenciaDentro;

	private byte[] teleportResidenciaDentrorev;

	private byte[] teleportResidenciaDentropkt = new byte[22]
	{
		37, 0, 7, 0, 0, 0, 12, 0, 0, 0,
		126, 227, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0
	};

	private int teleportarDG;

	private byte[] teleportarDGrev;

	private byte[] teleportarDGpkt = new byte[14]
	{
		109, 0, 0, 1, 31, 0, 15, 56, 0, 0,
		219, 14, 0, 0
	};

	private int kilarplayergroup;

	private byte[] kilarplayergrouprev;

	private byte[] kilarplayergrouppkt = new byte[6] { 31, 0, 0, 0, 0, 0 };

	private int sendgroup;

	private byte[] sendgrouprev;

	private byte[] sendgrouppkt = new byte[6] { 27, 0, 0, 0, 0, 0 };

	private int atakauxiliar;

	private byte[] ataatakauxiliarrev;

	private byte[] atakauxiliarpkt = new byte[2] { 50, 0 };

	private int cancelskill;

	private byte[] cancelskilladr;

	private byte[] cancelskillpkt = new byte[2] { 42, 0 };

	private int merdaaddr;

	private byte[] merdaadrred;

	private byte[] merdapkt = new byte[2] { 51, 0 };

	private int dropitemsAddress;

	private byte[] dropitemsddressRev;

	private byte[] dropOutPkt = new byte[7] { 14, 0, 0, 0, 0, 0, 0 };

	private int logOutAddress;

	private byte[] logOutAddressRev;

	private byte[] logOutPkt = new byte[6] { 1, 0, 0, 0, 0, 0 };

	private int selectAddress;

	private byte[] selectAddressRev;

	private byte[] selectPkt = new byte[6] { 2, 0, 0, 0, 0, 0 };

	private int regularAttackAddress;

	private byte[] regularAttackAddressRev;

	private byte[] regularAttackPkt = new byte[3] { 3, 0, 0 };

	private int resurrectToTownAddress;

	private byte[] resurrectToTownAddressRev;

	private byte[] resurrectToTownPkt = new byte[2] { 4, 0 };

	private int resurrectWithScrollAddress;

	private byte[] resurrectWithScrollAddressRev;

	private byte[] resurrectWithScrollPkt = new byte[2] { 5, 0 };

	private int pickUpItemAddress;

	private byte[] pickUpItemAddressRev;

	private byte[] pickUpItemPkt = new byte[10] { 6, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int updateInvPositionAddress;

	private byte[] updateInvPositionAddressRev;

	private byte[] updateInvPositionPkt = new byte[3] { 9, 0, 0 };

	private int swapItemInInvAddress;

	private byte[] swapItemInInvAddressRev;

	private byte[] swapItemInInvPkt = new byte[4] { 12, 0, 0, 0 };

	private int splitStackItemInInvAddress;

	private byte[] splitStackItemInInvAddressRev;

	private byte[] splitStackItemInInvPkt = new byte[6] { 13, 0, 0, 0, 0, 0 };

	private int dropItemAddress;

	private byte[] dropItemAddressRev;

	private byte[] dropItemPkt = new byte[5] { 14, 0, 0, 0, 0 };

	private int swapItemInEquipAddress;

	private byte[] swapItemInEquipAddressRev;

	private byte[] swapItemInEquipPkt = new byte[4] { 16, 0, 0, 0 };

	private int swapEquipWithInvAddress;

	private byte[] swapEquipWithInvAddressRev;

	private byte[] swapEquipWithInvPkt = new byte[4] { 17, 0, 0, 0 };

	private int dropGoldAddress;

	private byte[] dropGoldAddressRev;

	private byte[] dropGoldPkt = new byte[6] { 20, 0, 0, 0, 0, 0 };

	private int updateStatsAddress;

	private byte[] updateStatsAddressRev;

	private byte[] updateStatsPkt = new byte[2] { 21, 0 };

	private int increaseStatsByAddress;

	private byte[] increaseStatsByAddressRev;

	private byte[] increaseStatsByPkt = new byte[18]
	{
		22, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0
	};

	private int invitePartyAddress;

	private byte[] invitePartyAddressRev;

	private byte[] invitePartyPkt = new byte[6] { 27, 0, 0, 0, 0, 0 };

	private int acceptPartyInviteAddress;

	private byte[] acceptPartyInviteAddressRev;

	private byte[] acceptPartyInvitePkt = new byte[10] { 28, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int refusePartyInviteAddress;

	private byte[] refusePartyInviteAddressRev;

	private byte[] refusePartyInvitePkt = new byte[6] { 29, 0, 0, 0, 0, 0 };

	private int leavePartyAddress;

	private byte[] leavePartyAddressRev;

	private byte[] leavePartyPkt = new byte[2] { 30, 0 };

	private int evictFromPartyAddress;

	private byte[] evictFromPartyAddressRev;

	private byte[] evictFromPartyPkt = new byte[6] { 31, 0, 0, 0, 0, 0 };

	private int startNpcDialogueAddress;

	private byte[] startNpcDialogueAddressRev;

	private byte[] startNpcDialoguePkt = new byte[6] { 35, 0, 0, 0, 0, 0 };

	private int useItemAddress;

	private byte[] useItemAddressRev;

	private byte[] useItemPkt = new byte[10] { 40, 0, 0, 0, 0, 0, 27, 183, 0, 0 };

	private int useSkillddress;

	private byte[] useSkillAddressRev;

	private byte[] useSkillPkt = new byte[16]
	{
		41, 0, 27, 5, 0, 0, 7, 1, 109, 139,
		16, 128, 220, 255, 63, 1
	};

	private int moveddress;

	private byte[] moveAddressRev;

	private byte[] movePkt = new byte[2] { 37, 0 };

	private int cancelActionAddress;

	private byte[] cancelActionAddressRev;

	private byte[] cancelActionPkt = new byte[2] { 42, 0 };

	private int startMeditatingAddress;

	private byte[] startMeditatingAddressRev;

	private byte[] startMeditatingPkt = new byte[2] { 46, 0 };

	private int stopMeditatingAddress;

	private byte[] stopMeditatingAddressRev;

	private byte[] stopMeditatingPkt = new byte[2] { 47, 0 };

	private int useEmotionAddress;

	private byte[] useEmotionAddressRev;

	private byte[] useEmotionPkt = new byte[4] { 48, 0, 0, 0 };

	private int beIntimateAddress;

	private byte[] beIntimateAddressRev;

	private byte[] beIntimatePkt = new byte[4] { 48, 0, 29, 0 };

	private int harvestResourceAddress;

	private byte[] harvestResourceAddressRev;

	private byte[] harvestResourcePkt = new byte[18]
	{
		54, 0, 0, 0, 0, 0, 0, 0, 30, 0,
		1, 12, 0, 0, 0, 0, 0, 0
	};

	private int swapItemInBankAddress;

	private byte[] swapItemInBankAddressRev;

	private byte[] swapItemInBankPkt = new byte[5] { 56, 0, 3, 0, 0 };

	private int splitStackItemInBankAddress;

	private byte[] splitStackItemInBankAddressRev;

	private byte[] splitStackItemInBankPkt = new byte[7] { 57, 0, 3, 0, 0, 0, 0 };

	private int swapItemBankAndInvAddress;

	private byte[] swapItemBankAndInvAddressRev;

	private byte[] swapItemBankAndInvPkt = new byte[5] { 58, 0, 3, 0, 0 };

	private int splitStackItemInBankToInvAddress;

	private byte[] splitStackItemInBankToInvAddressRev;

	private byte[] splitStackItemInBankToInvPkt = new byte[7] { 59, 0, 0, 0, 0, 0, 0 };

	private int splitStackItemInInvToBankAddress;

	private byte[] splitStackItemInInvToBankAddressRev;

	private byte[] splitStackItemInInvToBankPkt = new byte[7] { 60, 0, 0, 0, 0, 0, 0 };

	private int setPartySearchSettingsAddress;

	private byte[] setPartySearchSettingsAddressRev;

	private byte[] setPartySearchSettingsPkt = new byte[10] { 63, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int shiftPartyCaptainAddress;

	private byte[] shiftPartyCaptainAddressRev;

	private byte[] shiftPartyCaptainPkt = new byte[6] { 72, 0, 0, 0, 0, 0 };

	private int useSkillWithoutCastTimeAddress;

	private byte[] useSkillWithoutCastTimeAddressRev;

	private byte[] useSkillWithoutCastTimePkt = new byte[12]
	{
		80, 0, 0, 0, 0, 0, 0, 1, 0, 0,
		0, 0
	};

	private int initiateSettingUpCatShopAddress;

	private byte[] initiateSettingUpCatShopAddressRev;

	private byte[] initiateSettingUpCatShopPkt = new byte[2] { 84, 0 };

	private int toggleFashionDisplayAddress;

	private byte[] toggleFashionDisplayAddressRev;

	private byte[] toggleFashionDisplayPkt = new byte[2] { 85, 0 };

	private int acceptRessurectByClericAddress;

	private byte[] acceptRessurectByClericAddressRev;

	private byte[] acceptRessurectByClericPkt = new byte[2] { 87, 0 };

	private int increaseFlySpeedAddress;

	private byte[] increaseFlySpeedAddressRev;

	private byte[] increaseFlySpeedPkt = new byte[13]
	{
		90, 0, 1, 0, 0, 0, 226, 255, 63, 1,
		96, 16, 4
	};

	private int inviteToDuelAddress;

	private byte[] inviteToDuelAddressRev;

	private byte[] inviteToDuelPkt = new byte[6] { 92, 0, 0, 0, 0, 0 };

	private int acceptDuelAddress;

	private byte[] acceptDuelAddressRev;

	private byte[] acceptDuelPkt = new byte[6] { 93, 0, 0, 0, 0, 0 };

	private int askMaleToCarryAddress;

	private byte[] askMaleToCarryAddressRev;

	private byte[] askMaleToCarryPkt = new byte[6] { 94, 0, 0, 0, 0, 0 };

	private int askFemaleToBeCarriedAddress;

	private byte[] askFemaleToBeCarriedAddressRev;

	private byte[] askFemaleToBeCarriedPkt = new byte[6] { 95, 0, 0, 0, 0, 0 };

	private int acceptRequestByFemaleToBeCarriedAddress;

	private byte[] acceptRequestByFemaleToBeCarriedAddressRev;

	private byte[] acceptRequestByFemaleToBeCarriedPkt = new byte[10] { 96, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int acceptRequestByMaleToCarryYouAddress;

	private byte[] acceptRequestByMaleToCarryYouAddressRev;

	private byte[] acceptRequestByMaleToCarryYouPkt = new byte[10] { 97, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

	private int releaseCarryModeAddress;

	private byte[] releaseCarryModeAddressRev;

	private byte[] releaseCarryModePkt = new byte[2] { 98, 0 };

	private int viewPlayerEquipAddress;

	private byte[] viewPlayerEquipAddressRev;

	private byte[] viewPlayerEquipPkt = new byte[6] { 99, 0, 0, 0, 0, 0 };

	private int summonPetAddress;

	private byte[] summonPetAddressRev;

	private byte[] summonPetPkt = new byte[6] { 100, 0, 0, 0, 0, 0 };

	private int recallPetAddress;

	private byte[] recallPetAddressRev;

	private byte[] recallPetPkt = new byte[2] { 101, 0 };

	private int setPetModeAddress;

	private byte[] setPetModeAddressRev;

	private byte[] setPetModePkt = new byte[14]
	{
		103, 0, 0, 0, 0, 0, 3, 0, 0, 0,
		0, 0, 0, 0
	};

	private int setPetFollowAddress;

	private byte[] setPetFollowAddressRev;

	private byte[] setPetFollowPkt = new byte[14]
	{
		103, 0, 0, 0, 0, 0, 2, 0, 0, 0,
		0, 0, 0, 0
	};

	private int setPetStopAddress;

	private byte[] setPetStopAddressRev;

	private byte[] setPetStopPkt = new byte[14]
	{
		103, 0, 0, 0, 0, 0, 2, 0, 0, 0,
		1, 0, 0, 0
	};

	private int setPetAttackAddress;

	private byte[] setPetAttackAddressRev;

	private byte[] setPetAttackPkt = new byte[11]
	{
		103, 0, 0, 0, 0, 0, 1, 0, 0, 0,
		0
	};

	private int setPetUseSkillAddress;

	private byte[] setPetUseSkillAddressRev;

	private byte[] setPetUseSkillPkt = new byte[15]
	{
		103, 0, 0, 0, 0, 0, 4, 0, 0, 0,
		0, 0, 0, 0, 0
	};

	private int setPetStandardSkillAddress;

	private byte[] setPetStandardSkillAddressRev;

	private byte[] setPetStandardSkillPkt = new byte[14]
	{
		103, 0, 0, 0, 0, 0, 5, 0, 0, 0,
		0, 0, 0, 0
	};

	private int useGenieSkillAddress;

	private byte[] useGenieSkillAddressRev;

	private byte[] useGenieSkillPkt = new byte[10] { 116, 0, 0, 0, 0, 1, 0, 0, 0, 0 };

	private int feedEquippedGenieAddress;

	private byte[] feedEquippedGenieAddressRev;

	private byte[] feedEquippedGeniePkt = new byte[7] { 117, 0, 0, 0, 0, 0, 0 };

	private int acceptQuestAddress;

	private byte[] acceptQuestAddressRev;

	private byte[] acceptQuestPkt = new byte[26]
	{
		37, 0, 7, 0, 0, 0, 16, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0
	};

	private int handInQuestAddress;

	private byte[] handInQuestAddressRev;

	private byte[] handInQuestPkt = new byte[18]
	{
		37, 0, 6, 0, 0, 0, 8, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0
	};

	private int sellSingleItemAddress;

	private byte[] sellSingleItemAddressRev;

	private byte[] sellSingleItemPkt = new byte[30]
	{
		37, 0, 2, 0, 0, 0, 20, 0, 0, 0,
		1, 0, 0, 0, 137, 7, 0, 0, 0, 0,
		0, 0, 1, 0, 0, 0, 0, 0, 0, 0
	};

	private int sillAddress;

	private byte[] skillAddressRev;

	private byte[] skill = new byte[14]
	{
		41, 0, 0, 0, 0, 0, 0, 1, 64, 11,
		25, 0, 220, 255
	};

	private int buySingleItemAddress;

	private byte[] buySingleItemAddressRev;

	private byte[] buySingleItemPkt = new byte[50]
	{
		37, 0, 1, 0, 0, 0, 40, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 1, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 0, 0
	};

	private int repairAllAddress;

	private byte[] repairAllAddressRev;

	private byte[] repairAllPkt = new byte[16]
	{
		37, 0, 3, 0, 0, 0, 6, 0, 0, 0,
		255, 255, 255, 255, 0, 0
	};

	private int repairItemAddress;

	private byte[] repairItemAddressRev;

	private byte[] repairItemPkt = new byte[16]
	{
		37, 0, 3, 0, 0, 0, 6, 0, 0, 0,
		255, 255, 255, 255, 0, 0
	};

	private int upgradeSkillAddress;

	private byte[] upgradeSkillAddressRev;

	private byte[] upgradeSkillPkt = new byte[14]
	{
		37, 0, 9, 0, 0, 0, 4, 0, 0, 0,
		0, 0, 0, 0
	};

	private byte[] sendPacketOpcode = new byte[65]
	{
		80, 83, 81, 82, 65, 80, 72, 187, 0, 0,
		0, 0, 0, 0, 0, 0, 73, 184, 0, 0,
		0, 0, 0, 0, 0, 0, 72, 184, 0, 0,
		0, 0, 0, 0, 0, 0, 72, 185, 0, 0,
		0, 0, 0, 0, 0, 0, 72, 139, 9, 72,
		139, 73, 64, 72, 139, 211, 255, 208, 65, 88,
		90, 89, 91, 88, 195
	};

	private int packetAddressLocation;

	private int packetSizeAddress;

	private int sendPacketOpcodeAddress;

	private int deselectTargetAddress;

	private byte[] deselectTargetAddressRev;

	private byte[] deselectTargetPkt = new byte[2] { 8, 0 };

	private int forjargetAddress;

	private byte[] forjargetAddressRev;

	private byte[] reforjarPkt = new byte[22]
	{
		37, 0, 12, 0, 0, 0, 12, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 1, 0, 0, 0,
		0, 0
	};

	private int ress;

	private byte[] ressrev;

	private byte[] resspkt = new byte[8] { 4, 0, 0, 0, 0, 0, 0, 207 };

	private int AceitarRessComSacer;

	private byte[] AceitarRessComSacerrev;

	private byte[] AceitarRessComSacerpkt = new byte[6] { 87, 0, 0, 0, 0, 0 };

	private int dialogAddress;

	private byte[] dialogtagetAddressRev;

	private byte[] dialogPkt = new byte[6] { 35, 0, 80, 139, 16, 128 };

	private int forjaraneladdress;

	private byte[] forjaraneladdressrev;

	private byte[] forjaranelpkt = new byte[14]
	{
		37, 0, 69, 0, 0, 0, 8, 0, 0, 0,
		253, 2, 1, 0
	};

	private int forjar_Dragao_Errante_address;

	private byte[] forjar_Dragao_Errante_addressrev;

	private byte[] Forjar_Dragao_Errante_Pkt = new byte[22]
	{
		37, 0, 12, 0, 0, 0, 12, 0, 0, 0,
		160, 0, 0, 0, 27, 4, 0, 0, 1, 0,
		0, 0
	};

	private int fornalhaddress;

	private byte[] fornalhaddressrev;

	private byte[] fornalhaptk = new byte[4] { 37, 0, 74, 0 };

	public Action<byte[], int> OnPipePacketReceived { get; set; }

	[DllImport("kernel32.dll", SetLastError = true)]
	private static extern int GetProcessId(IntPtr processHandle);

	public void AceptRecal(int playerID)
	{
		if (aceptrecal == 0)
		{
			loadPacket(aceptrecalpkt, ref aceptrecal, ref aceptrecalrev);
		}
		byte[] bytes = BitConverter.GetBytes(playerID);
		MemFunctions.MemWriteBytes(pr_processHandle, aceptrecal + 4, bytes);
		sendPacket(aceptrecalrev, 8);
	}

	public void Voar(int idvoar)
	{
		if (voar == 0)
		{
			loadPacket(voarPKT, ref voar, ref voarrev);
		}
		byte[] bytes = BitConverter.GetBytes(idvoar);
		MemFunctions.MemWriteBytes(pr_processHandle, voar + 6, bytes);
		sendPacket(voarrev, 10);
	}

	public void Convertermoedas(int quantidade)
	{
		if (convertermoedas == 0)
		{
			loadPacket(convertermoedaspkt, ref convertermoedas, ref convertermoedasrev);
		}
		byte[] bytes = BitConverter.GetBytes(quantidade);
		MemFunctions.MemWriteBytes(pr_processHandle, convertermoedas + 3, bytes);
		sendPacket(convertermoedasrev, 7);
	}

	public void UparDaimonzinha(int xp)
	{
		if (UparDaimon == 0)
		{
			loadPacket(UparDaimonpkt, ref UparDaimon, ref UparDaimonrev);
		}
		byte[] bytes = BitConverter.GetBytes(xp);
		MemFunctions.MemWriteBytes(pr_processHandle, UparDaimon + 2, bytes);
		sendPacket(UparDaimonrev, 7);
	}

	public void cancelTG()
	{
		int packetSize = canceltgPkt.Length;
		if (canceltgAddress == 0)
		{
			loadPacket(canceltgPkt, ref canceltgAddress, ref canceltgAddressRev);
		}
		sendPacket(canceltgAddressRev, packetSize);
	}

	public void EntregarQuest(int count)
	{
		if (entregarQuest == 0)
		{
			loadPacket(entregarQuestPKT, ref entregarQuest, ref entregarQuestrev);
		}
		byte[] bytes = BitConverter.GetBytes(count);
		MemFunctions.MemWriteBytes(pr_processHandle, entregarQuest + 10, bytes);
		sendPacket(entregarQuestrev, 18);
	}

	public void TeleportMapWithPedraTeleporteTempestuoso(int indexInventory, int IDItem, int IDTeleportMap)
	{
		if (teleportar1234 == 0)
		{
			loadPacket(teleportar1234pkt, ref teleportar1234, ref teleportar1234rev);
		}
		byte[] bytes = BitConverter.GetBytes(indexInventory);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar1234 + 4, bytes);
		byte[] bytes2 = BitConverter.GetBytes(IDItem);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar1234 + 6, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(IDTeleportMap);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar1234 + 10, bytes3);
		sendPacket(teleportar1234rev, teleportar1234pkt.Length);
	}

	public void TeleporteTele(byte indexInventory, int IDItem, int IDTeleportMap)
	{
		if (teletele == 0)
		{
			loadPacket(teletelepkt, ref teletele, ref teletelerev);
		}
		byte[] bytes = BitConverter.GetBytes(indexInventory);
		MemFunctions.MemWriteBytes(pr_processHandle, teletele + 3, bytes);
		byte[] bytes2 = BitConverter.GetBytes(IDItem);
		MemFunctions.MemWriteBytes(pr_processHandle, teletele + 9, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(IDTeleportMap);
		MemFunctions.MemWriteBytes(pr_processHandle, teletele + 13, bytes3);
		sendPacket(teletelerev, teletelepkt.Length);
	}

	public void TeleportMap(int indexInventory, int IDItem, int IDTeleportMap)
	{
		if (teleportar123 == 0)
		{
			loadPacket(teleportar123pkt, ref teleportar123, ref teleportar123rev);
		}
		byte[] bytes = BitConverter.GetBytes(indexInventory);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar123 + 4, bytes);
		byte[] bytes2 = BitConverter.GetBytes(IDItem);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar123 + 6, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(IDTeleportMap);
		MemFunctions.MemWriteBytes(pr_processHandle, teleportar123 + 10, bytes3);
		sendPacket(teleportar123rev, teleportar123pkt.Length);
	}

	public void accPT(int idplayer, int numero)
	{
		if (accpt == 0)
		{
			loadPacket(accptpkt, ref accpt, ref accptrev);
		}
		byte[] bytes = BitConverter.GetBytes(idplayer);
		MemFunctions.MemWriteBytes(pr_processHandle, accpt + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(numero);
		MemFunctions.MemWriteBytes(pr_processHandle, accpt + 6, bytes2);
		sendPacket(accptrev, 10);
	}

	public void Missaovelhomisterioso()
	{
		if (missaovelhomisterioso == 0)
		{
			loadPacket(missaovelhomisteriosopkt, ref missaovelhomisterioso, ref missaovelhomisteriosorev);
		}
		sendPacket(missaovelhomisteriosorev, 22);
	}

	public void ForjarbolsaNPCAjudaDG()
	{
		if (forjarbolsaNPCAjudaDG == 0)
		{
			loadPacket(forjarbolsaNPCAjudaDGpkt, ref forjarbolsaNPCAjudaDG, ref forjarbolsaNPCAjudaDGrev);
		}
		sendPacket(forjarbolsaNPCAjudaDGrev, 22);
	}

	public void teleportarDGNirvana123()
	{
		if (teleportarDGNIRVANA == 0)
		{
			loadPacket(teleportarDGNIRVANApkt, ref teleportarDGNIRVANA, ref teleportarDGNIRVANArev);
		}
		sendPacket(teleportarDGNIRVANArev, teleportarDGNIRVANApkt.Length);
	}

	public void AcceptGroup()
	{
		if (acceptGroup == 0)
		{
			loadPacket(acceptGrouppkt, ref acceptGroup, ref acceptGrouprev);
		}
		sendPacket(acceptGrouprev, acceptGrouppkt.Length);
	}

	public void SairDoGrupo()
	{
		if (sairdapt == 0)
		{
			loadPacket(sairdaptpkt, ref sairdapt, ref sairdaptrev);
		}
		sendPacket(sairdaptrev, sairdaptpkt.Length);
	}

	public void Entregarlider(int IDplayer)
	{
		if (entregarlider == 0)
		{
			loadPacket(entregarliderpkt, ref entregarlider, ref entregarliderrev);
		}
		byte[] bytes = BitConverter.GetBytes(IDplayer);
		MemFunctions.MemWriteBytes(pr_processHandle, entregarlider + 2, bytes);
		sendPacket(entregarliderrev, entregarliderpkt.Length);
	}

	public void PegarTG(int pegartgID)
	{
		if (pegartg == 0)
		{
			loadPacket(pegartgpkt, ref pegartg, ref pegartgrev);
		}
		byte[] bytes = BitConverter.GetBytes(pegartgID);
		MemFunctions.MemWriteBytes(pr_processHandle, pegartg + 2, bytes);
		sendPacket(pegartgrev, 6);
	}

	public void PegarTGMore(int pegartgID, int pegartgID2, int pegartgID3)
	{
		if (pegartg1 == 0)
		{
			loadPacket(pegartgpkt1, ref pegartg1, ref pegartgrev1);
		}
		byte[] bytes = BitConverter.GetBytes(pegartgID);
		MemFunctions.MemWriteBytes(pr_processHandle, pegartg1 + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(pegartgID2);
		MemFunctions.MemWriteBytes(pr_processHandle, pegartg1 + 2, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(pegartgID3);
		MemFunctions.MemWriteBytes(pr_processHandle, pegartg1 + 2, bytes3);
		sendPacket(pegartgrev1, 6);
	}

	public void Colcpedravoo(int index, int count)
	{
		if (colcpedravoo == 0)
		{
			loadPacket(colpedravoopkt, ref colcpedravoo, ref colpedravooarrev);
		}
		byte[] bytes = BitConverter.GetBytes(index);
		byte[] bytes2 = BitConverter.GetBytes(count);
		MemFunctions.MemWriteBytes(pr_processHandle, colcpedravoo + 2, bytes);
		MemFunctions.MemWriteBytes(pr_processHandle, colcpedravoo + 3, bytes2);
		sendPacket(colpedravooarrev, 7);
	}

	public void teleportResidenciaCelestesDGEntrada()
	{
		if (teleportResidencia == 0)
		{
			loadPacket(teleportResidenciapkt, ref teleportResidencia, ref teleportResidenciarev);
		}
		sendPacket(teleportResidenciarev, teleportResidenciapkt.Length);
	}

	public void teleportResidenciaDGDentro()
	{
		if (teleportResidenciaDentro == 0)
		{
			loadPacket(teleportResidenciaDentropkt, ref teleportResidenciaDentro, ref teleportResidenciaDentrorev);
		}
		sendPacket(teleportResidenciaDentrorev, teleportResidenciaDentropkt.Length);
	}

	public void teleportCDO()
	{
		if (teleportarDG == 0)
		{
			loadPacket(teleportarDGpkt, ref teleportarDG, ref teleportarDGrev);
		}
		sendPacket(teleportarDGrev, teleportarDGpkt.Length);
	}

	public void ExpulsarDoGrupo(int IDplayer)
	{
		if (kilarplayergroup == 0)
		{
			loadPacket(kilarplayergrouppkt, ref kilarplayergroup, ref kilarplayergrouprev);
		}
		byte[] bytes = BitConverter.GetBytes(IDplayer);
		MemFunctions.MemWriteBytes(pr_processHandle, kilarplayergroup + 2, bytes);
		sendPacket(kilarplayergrouprev, kilarplayergrouppkt.Length);
	}

	public void SendGroup(int IDplayer)
	{
		if (sendgroup == 0)
		{
			loadPacket(sendgrouppkt, ref sendgroup, ref sendgrouprev);
		}
		byte[] bytes = BitConverter.GetBytes(IDplayer);
		MemFunctions.MemWriteBytes(pr_processHandle, sendgroup + 2, bytes);
		sendPacket(sendgrouprev, sendgrouppkt.Length);
	}

	public void Atakauxiliar(int AA)
	{
		if (atakauxiliar == 0)
		{
			loadPacket(atakauxiliarpkt, ref atakauxiliar, ref ataatakauxiliarrev);
		}
		byte[] bytes = BitConverter.GetBytes(AA);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, atakauxiliar + 2, bytes);
		sendPacket(ataatakauxiliarrev, 6);
	}

	public void CancelSkill()
	{
		if (cancelskill == 0)
		{
			loadPacket(cancelskillpkt, ref cancelskill, ref cancelskilladr);
		}
		sendPacket(cancelskilladr, 2);
	}

	public void segundoclik()
	{
		if (merdaaddr == 0)
		{
			loadPacket(merdapkt, ref merdaaddr, ref merdaadrred);
		}
		sendPacket(merdaadrred, 2);
	}

	public void dropitens(int indexinventario, int quantidade)
	{
		_ = dropOutPkt.Length;
		if (dropitemsAddress == 0)
		{
			loadPacket(dropOutPkt, ref dropitemsAddress, ref dropitemsddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(indexinventario);
		MemFunctions.MemWriteBytes(pr_processHandle, dropitemsAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(quantidade);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, dropitemsAddress + 3, bytes2);
		sendPacket(dropitemsddressRev, 7);
	}

	public void logOut(int toAccount)
	{
		int packetSize = logOutPkt.Length;
		if (logOutAddress == 0)
		{
			loadPacket(logOutPkt, ref logOutAddress, ref logOutAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(toAccount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, logOutAddress + 2, bytes);
		sendPacket(logOutAddressRev, packetSize);
	}

	public void select(uint objectId)
	{
		_ = selectPkt.Length;
		if (logOutAddress == 0)
		{
			loadPacket(selectPkt, ref selectAddress, ref selectAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(objectId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, selectAddress + 2, bytes);
		sendPacket(selectAddressRev, 6);
	}

	public void regularAttack(byte afterSkill)
	{
		int packetSize = regularAttackPkt.Length;
		if (regularAttackAddress == 0)
		{
			loadPacket(regularAttackPkt, ref regularAttackAddress, ref regularAttackAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, regularAttackAddress + 2, afterSkill);
		sendPacket(regularAttackAddressRev, packetSize);
	}

	public void resurrectToTown()
	{
		int packetSize = resurrectToTownPkt.Length;
		if (resurrectToTownAddress == 0)
		{
			loadPacket(resurrectToTownPkt, ref resurrectToTownAddress, ref resurrectToTownAddressRev);
		}
		sendPacket(resurrectToTownAddressRev, packetSize);
	}

	public void resurrectWithScroll()
	{
		int packetSize = resurrectWithScrollPkt.Length;
		if (resurrectWithScrollAddress == 0)
		{
			loadPacket(resurrectWithScrollPkt, ref resurrectWithScrollAddress, ref resurrectWithScrollAddressRev);
		}
		sendPacket(resurrectWithScrollAddressRev, packetSize);
	}

	public void pickUpItem(int uniqueId, int typeId)
	{
		int packetSize = pickUpItemPkt.Length;
		if (pickUpItemAddress == 0)
		{
			loadPacket(pickUpItemPkt, ref pickUpItemAddress, ref pickUpItemAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(uniqueId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, pickUpItemAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(typeId);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, pickUpItemAddress + 6, bytes2);
		sendPacket(pickUpItemAddressRev, packetSize);
	}

	public void updateInvPosition(byte invIndex)
	{
		int packetSize = updateInvPositionPkt.Length;
		if (updateInvPositionAddress == 0)
		{
			loadPacket(updateInvPositionPkt, ref updateInvPositionAddress, ref updateInvPositionAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, updateInvPositionAddress + 2, invIndex);
		sendPacket(updateInvPositionAddressRev, packetSize);
	}

	public void swapItemInInv(byte invIndex1, byte invIndex2)
	{
		int packetSize = swapItemInInvPkt.Length;
		if (swapItemInInvAddress == 0)
		{
			loadPacket(swapItemInInvPkt, ref swapItemInInvAddress, ref swapItemInInvAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, swapItemInInvAddress + 2, invIndex1);
		MemFunctions.MemWriteByte(pr_processHandle, swapItemInInvAddress + 3, invIndex2);
		sendPacket(swapItemInInvAddressRev, packetSize);
	}

	public void splitStackInInventory(byte invIndexSource, byte invIndexDestination, short amount)
	{
		_ = splitStackItemInInvPkt.Length;
		if (splitStackItemInInvAddress == 0)
		{
			loadPacket(splitStackItemInInvPkt, ref splitStackItemInInvAddress, ref splitStackItemInInvAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInInvAddress + 2, invIndexSource);
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInInvAddress + 3, invIndexDestination);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, splitStackItemInInvAddress + 4, bytes);
		sendPacket(splitStackItemInInvAddressRev, 8);
	}

	public void dropItem(byte invIndex, short amount)
	{
		_ = dropItemPkt.Length;
		if (dropItemAddress == 0)
		{
			loadPacket(dropItemPkt, ref dropItemAddress, ref dropItemAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, dropItemAddress + 2, invIndex);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, dropItemAddress + 3, bytes);
		sendPacket(dropItemAddressRev, 7);
	}

	public void swapItemInEquip(byte equipIndex1, byte equipIndex2)
	{
		int packetSize = swapItemInEquipPkt.Length;
		if (swapItemInEquipAddress == 0)
		{
			loadPacket(swapItemInEquipPkt, ref swapItemInEquipAddress, ref swapItemInEquipAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, swapItemInEquipAddress + 2, equipIndex1);
		MemFunctions.MemWriteByte(pr_processHandle, swapItemInEquipAddress + 3, equipIndex2);
		sendPacket(swapItemInEquipAddressRev, packetSize);
	}

	public void swapEquipWithInv(byte invIndex, byte equipIndex)
	{
		int packetSize = swapEquipWithInvPkt.Length;
		if (swapEquipWithInvAddress == 0)
		{
			loadPacket(swapEquipWithInvPkt, ref swapEquipWithInvAddress, ref swapEquipWithInvAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, swapEquipWithInvAddress + 2, invIndex);
		MemFunctions.MemWriteByte(pr_processHandle, swapEquipWithInvAddress + 3, equipIndex);
		sendPacket(swapEquipWithInvAddressRev, packetSize);
	}

	public void dropGold(int amount)
	{
		int packetSize = dropGoldPkt.Length;
		if (dropGoldAddress == 0)
		{
			loadPacket(dropGoldPkt, ref dropGoldAddress, ref dropGoldAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, dropGoldAddress + 2, bytes);
		sendPacket(dropGoldAddressRev, packetSize);
	}

	public void updateStats()
	{
		int packetSize = updateStatsPkt.Length;
		if (updateStatsAddress == 0)
		{
			loadPacket(updateStatsPkt, ref updateStatsAddress, ref updateStatsAddressRev);
		}
		sendPacket(updateStatsAddressRev, packetSize);
	}

	public void increaseStatsBy(int constitution, int intelligence, int strength, int agility)
	{
		int packetSize = increaseStatsByPkt.Length;
		if (increaseStatsByAddress == 0)
		{
			loadPacket(increaseStatsByPkt, ref increaseStatsByAddress, ref increaseStatsByAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(constitution);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, increaseStatsByAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(intelligence);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, increaseStatsByAddress + 6, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(strength);
		bytes3.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, increaseStatsByAddress + 10, bytes3);
		byte[] bytes4 = BitConverter.GetBytes(agility);
		bytes4.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, increaseStatsByAddress + 14, bytes4);
		sendPacket(increaseStatsByAddressRev, packetSize);
	}

	public void inviteParty(int playerId)
	{
		int packetSize = invitePartyPkt.Length;
		if (invitePartyAddress == 0)
		{
			loadPacket(invitePartyPkt, ref invitePartyAddress, ref invitePartyAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, invitePartyAddress + 2, bytes);
		sendPacket(invitePartyAddressRev, packetSize);
	}

	public void acceptPartyInvite(int playerId, uint partyInviteCounter)
	{
		int packetSize = acceptPartyInvitePkt.Length;
		if (acceptPartyInviteAddress == 0)
		{
			loadPacket(acceptPartyInvitePkt, ref acceptPartyInviteAddress, ref acceptPartyInviteAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, acceptPartyInviteAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(partyInviteCounter);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, acceptPartyInviteAddress + 6, bytes2);
		sendPacket(acceptPartyInviteAddressRev, packetSize);
	}

	public void refusePartyInvite(int playerId)
	{
		int packetSize = refusePartyInvitePkt.Length;
		if (refusePartyInviteAddress == 0)
		{
			loadPacket(refusePartyInvitePkt, ref refusePartyInviteAddress, ref refusePartyInviteAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, refusePartyInviteAddress + 2, bytes);
		sendPacket(refusePartyInviteAddressRev, packetSize);
	}

	public void leaveParty()
	{
		int packetSize = leavePartyPkt.Length;
		if (leavePartyAddress == 0)
		{
			loadPacket(leavePartyPkt, ref leavePartyAddress, ref leavePartyAddressRev);
		}
		sendPacket(leavePartyAddressRev, packetSize);
	}

	public void evictFromParty(int playerId)
	{
		int packetSize = evictFromPartyPkt.Length;
		if (evictFromPartyAddress == 0)
		{
			loadPacket(evictFromPartyPkt, ref evictFromPartyAddress, ref evictFromPartyAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, evictFromPartyAddress + 2, bytes);
		sendPacket(evictFromPartyAddressRev, packetSize);
	}

	public void startNpcDialogue(int npcId)
	{
		int packetSize = startNpcDialoguePkt.Length;
		if (startNpcDialogueAddress == 0)
		{
			loadPacket(startNpcDialoguePkt, ref startNpcDialogueAddress, ref startNpcDialogueAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(npcId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, startNpcDialogueAddress + 2, bytes);
		sendPacket(startNpcDialogueAddressRev, packetSize);
	}

	public void useItem(byte isEquip, byte itemIndex, int typeId)
	{
		_ = useItemPkt.Length;
		if (useItemAddress == 0)
		{
			loadPacket(useItemPkt, ref useItemAddress, ref useItemAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, useItemAddress + 3, isEquip);
		MemFunctions.MemWriteByte(pr_processHandle, useItemAddress + 4, itemIndex);
		byte[] bytes = BitConverter.GetBytes(typeId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useItemAddress + 6, bytes);
		sendPacket(useItemAddressRev, 10);
	}

	public void useSkill(int skillId, uint targetId)
	{
		_ = useSkillPkt.Length;
		if (useSkillddress == 0)
		{
			loadPacket(useSkillPkt, ref useSkillddress, ref useSkillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(skillId);
		MemFunctions.MemWriteBytes(pr_processHandle, useSkillddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(targetId);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useSkillddress + 8, bytes2);
		sendPacket(useSkillAddressRev, 12);
	}

	public void move()
	{
		_ = useSkillPkt.Length;
		if (useSkillddress == 0)
		{
			loadPacket(movePkt, ref moveddress, ref moveAddressRev);
		}
		sendPacket(moveAddressRev, 33);
	}

	public void cancelAction()
	{
		int packetSize = cancelActionPkt.Length;
		if (cancelActionAddress == 0)
		{
			loadPacket(cancelActionPkt, ref cancelActionAddress, ref cancelActionAddressRev);
		}
		sendPacket(cancelActionAddressRev, packetSize);
	}

	public void Meditar()
	{
		int packetSize = startMeditatingPkt.Length;
		if (startMeditatingAddress == 0)
		{
			loadPacket(startMeditatingPkt, ref startMeditatingAddress, ref startMeditatingAddressRev);
		}
		sendPacket(startMeditatingAddressRev, packetSize);
	}

	public void SairDoMeditar()
	{
		int packetSize = stopMeditatingPkt.Length;
		if (stopMeditatingAddress == 0)
		{
			loadPacket(stopMeditatingPkt, ref stopMeditatingAddress, ref stopMeditatingAddressRev);
		}
		sendPacket(stopMeditatingAddressRev, packetSize);
	}

	public void useEmotion(short emoteId)
	{
		int packetSize = useEmotionPkt.Length;
		if (useEmotionAddress == 0)
		{
			loadPacket(useEmotionPkt, ref useEmotionAddress, ref useEmotionAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(emoteId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useEmotionAddress, bytes);
		sendPacket(useEmotionAddressRev, packetSize);
	}

	public void beIntimate()
	{
		int packetSize = beIntimatePkt.Length;
		if (beIntimateAddress == 0)
		{
			loadPacket(beIntimatePkt, ref beIntimateAddress, ref beIntimateAddressRev);
		}
		sendPacket(beIntimateAddressRev, packetSize);
	}

	public void harvestResource(int uniqueId)
	{
		int packetSize = harvestResourcePkt.Length;
		if (harvestResourceAddress == 0)
		{
			loadPacket(harvestResourcePkt, ref harvestResourceAddress, ref harvestResourceAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(uniqueId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, harvestResourceAddress + 2, bytes);
		sendPacket(harvestResourceAddressRev, packetSize);
	}

	public void swapItemInBank(byte bankIndex1, byte bankIndex2)
	{
		int packetSize = swapItemInBankPkt.Length;
		if (swapItemInBankAddress == 0)
		{
			loadPacket(swapItemInBankPkt, ref swapItemInBankAddress, ref swapItemInBankAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, swapEquipWithInvAddress + 3, bankIndex1);
		MemFunctions.MemWriteByte(pr_processHandle, swapEquipWithInvAddress + 4, bankIndex2);
		sendPacket(swapItemInBankAddressRev, packetSize);
	}

	public void splitStackItemInBank(byte bankIndexSource, byte bankIndexDestination, short amount)
	{
		int packetSize = splitStackItemInBankPkt.Length;
		if (splitStackItemInBankAddress == 0)
		{
			loadPacket(splitStackItemInBankPkt, ref splitStackItemInBankAddress, ref splitStackItemInBankAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInBankAddress + 3, bankIndexSource);
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInBankAddress + 4, bankIndexSource);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, splitStackItemInBankAddress + 5, bytes);
		sendPacket(splitStackItemInBankAddressRev, packetSize);
	}

	public void swapItemBankAndInv(byte bankIndex, byte invIndex)
	{
		int packetSize = swapItemBankAndInvPkt.Length;
		if (swapItemBankAndInvAddress == 0)
		{
			loadPacket(swapItemBankAndInvPkt, ref swapItemBankAndInvAddress, ref swapItemBankAndInvAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, swapItemBankAndInvAddress + 3, bankIndex);
		MemFunctions.MemWriteByte(pr_processHandle, swapItemBankAndInvAddress + 4, invIndex);
		sendPacket(swapItemBankAndInvAddressRev, packetSize);
	}

	public void splitStackItemInBankToInv(byte bankIndex, byte invIndex, short amount)
	{
		int packetSize = splitStackItemInBankToInvPkt.Length;
		if (splitStackItemInBankToInvAddress == 0)
		{
			loadPacket(splitStackItemInBankToInvPkt, ref splitStackItemInBankToInvAddress, ref splitStackItemInBankToInvAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInBankToInvAddress + 3, bankIndex);
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInBankToInvAddress + 4, invIndex);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, splitStackItemInBankToInvAddress + 5, bytes);
		sendPacket(splitStackItemInBankToInvAddressRev, packetSize);
	}

	public void splitStackItemInInvToBank(byte invIndex, byte bankIndex, short amount)
	{
		int packetSize = splitStackItemInInvToBankPkt.Length;
		if (splitStackItemInInvToBankAddress == 0)
		{
			loadPacket(splitStackItemInInvToBankPkt, ref splitStackItemInInvToBankAddress, ref splitStackItemInInvToBankAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInInvToBankAddress + 3, invIndex);
		MemFunctions.MemWriteByte(pr_processHandle, splitStackItemInInvToBankAddress + 4, bankIndex);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, splitStackItemInInvToBankAddress + 5, bytes);
		sendPacket(splitStackItemInInvToBankAddressRev, packetSize);
	}

	public void setPartySearchSettings(byte jobId, byte lvl, byte recruit, byte slogan)
	{
		int packetSize = setPartySearchSettingsPkt.Length;
		if (setPartySearchSettingsAddress == 0)
		{
			loadPacket(setPartySearchSettingsPkt, ref setPartySearchSettingsAddress, ref setPartySearchSettingsAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, setPartySearchSettingsAddress + 2, jobId);
		MemFunctions.MemWriteByte(pr_processHandle, setPartySearchSettingsAddress + 3, lvl);
		MemFunctions.MemWriteByte(pr_processHandle, setPartySearchSettingsAddress + 4, recruit);
		MemFunctions.MemWriteByte(pr_processHandle, setPartySearchSettingsAddress + 5, slogan);
		sendPacket(setPartySearchSettingsAddressRev, packetSize);
	}

	public void shiftPartyCaptain(int playerId)
	{
		int packetSize = shiftPartyCaptainPkt.Length;
		if (shiftPartyCaptainAddress == 0)
		{
			loadPacket(shiftPartyCaptainPkt, ref shiftPartyCaptainAddress, ref shiftPartyCaptainAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, shiftPartyCaptainAddress + 2, bytes);
		sendPacket(shiftPartyCaptainAddressRev, packetSize);
	}

	public void useSkillWithoutCastTime(int skillId, int targetId)
	{
		int packetSize = useSkillWithoutCastTimePkt.Length;
		if (useSkillWithoutCastTimeAddress == 0)
		{
			loadPacket(useSkillWithoutCastTimePkt, ref useSkillWithoutCastTimeAddress, ref useSkillWithoutCastTimeAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(skillId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useSkillWithoutCastTimeAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(targetId);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useSkillWithoutCastTimeAddress + 8, bytes2);
		sendPacket(useSkillWithoutCastTimeAddressRev, packetSize);
	}

	public void initiateSettingUpCatShop()
	{
		int packetSize = initiateSettingUpCatShopPkt.Length;
		if (initiateSettingUpCatShopAddress == 0)
		{
			loadPacket(initiateSettingUpCatShopPkt, ref initiateSettingUpCatShopAddress, ref initiateSettingUpCatShopAddressRev);
		}
		sendPacket(initiateSettingUpCatShopAddressRev, packetSize);
	}

	public void toggleFashionDisplay()
	{
		int packetSize = toggleFashionDisplayPkt.Length;
		if (toggleFashionDisplayAddress == 0)
		{
			loadPacket(toggleFashionDisplayPkt, ref toggleFashionDisplayAddress, ref toggleFashionDisplayAddressRev);
		}
		sendPacket(toggleFashionDisplayAddressRev, packetSize);
	}

	public void acceptRessurectByCleric()
	{
		int packetSize = acceptRessurectByClericPkt.Length;
		if (acceptRessurectByClericAddress == 0)
		{
			loadPacket(acceptRessurectByClericPkt, ref acceptRessurectByClericAddress, ref acceptRessurectByClericAddressRev);
		}
		sendPacket(acceptRessurectByClericAddressRev, packetSize);
	}

	public void increaseFlySpeed()
	{
		_ = increaseFlySpeedPkt.Length;
		if (increaseFlySpeedAddress == 0)
		{
			loadPacket(increaseFlySpeedPkt, ref increaseFlySpeedAddress, ref increaseFlySpeedAddressRev);
		}
		sendPacket(increaseFlySpeedAddressRev, 6);
	}

	public void inviteToDuel(int playerId)
	{
		int packetSize = inviteToDuelPkt.Length;
		if (inviteToDuelAddress == 0)
		{
			loadPacket(inviteToDuelPkt, ref inviteToDuelAddress, ref inviteToDuelAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, inviteToDuelAddress + 2, bytes);
		sendPacket(inviteToDuelAddressRev, packetSize);
	}

	public void acceptDuel(int playerId)
	{
		int packetSize = acceptDuelPkt.Length;
		if (acceptDuelAddress == 0)
		{
			loadPacket(acceptDuelPkt, ref acceptDuelAddress, ref acceptDuelAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, acceptDuelAddress + 2, bytes);
		sendPacket(acceptDuelAddressRev, packetSize);
	}

	public void askMaleToCarry(int playerId)
	{
		int packetSize = askMaleToCarryPkt.Length;
		if (askMaleToCarryAddress == 0)
		{
			loadPacket(askMaleToCarryPkt, ref askMaleToCarryAddress, ref askMaleToCarryAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, askMaleToCarryAddress + 2, bytes);
		sendPacket(askMaleToCarryAddressRev, packetSize);
	}

	public void askFemaleToBeCarried(int playerId)
	{
		int packetSize = askFemaleToBeCarriedPkt.Length;
		if (askFemaleToBeCarriedAddress == 0)
		{
			loadPacket(askFemaleToBeCarriedPkt, ref askFemaleToBeCarriedAddress, ref askFemaleToBeCarriedAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, askFemaleToBeCarriedAddress + 2, bytes);
		sendPacket(askFemaleToBeCarriedAddressRev, packetSize);
	}

	public void acceptRequestByFemaleToBeCarried(int playerId)
	{
		int packetSize = acceptRequestByFemaleToBeCarriedPkt.Length;
		if (acceptRequestByFemaleToBeCarriedAddress == 0)
		{
			loadPacket(acceptRequestByFemaleToBeCarriedPkt, ref acceptRequestByFemaleToBeCarriedAddress, ref acceptRequestByFemaleToBeCarriedAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, acceptRequestByFemaleToBeCarriedAddress + 2, bytes);
		sendPacket(acceptRequestByFemaleToBeCarriedAddressRev, packetSize);
	}

	public void acceptRequestByMaleToCarryYou(int playerId)
	{
		int packetSize = acceptRequestByMaleToCarryYouPkt.Length;
		if (acceptRequestByMaleToCarryYouAddress == 0)
		{
			loadPacket(acceptRequestByMaleToCarryYouPkt, ref acceptRequestByMaleToCarryYouAddress, ref acceptRequestByMaleToCarryYouAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, acceptRequestByMaleToCarryYouAddress + 2, bytes);
		sendPacket(acceptRequestByMaleToCarryYouAddressRev, packetSize);
	}

	public void releaseCarryMode()
	{
		int packetSize = releaseCarryModePkt.Length;
		if (releaseCarryModeAddress == 0)
		{
			loadPacket(releaseCarryModePkt, ref releaseCarryModeAddress, ref releaseCarryModeAddressRev);
		}
		sendPacket(releaseCarryModeAddressRev, packetSize);
	}

	public void viewPlayerEquip(int playerId)
	{
		int packetSize = viewPlayerEquipPkt.Length;
		if (viewPlayerEquipAddress == 0)
		{
			loadPacket(viewPlayerEquipPkt, ref viewPlayerEquipAddress, ref viewPlayerEquipAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(playerId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, viewPlayerEquipAddress + 2, bytes);
		sendPacket(viewPlayerEquipAddressRev, packetSize);
	}

	public void summonPet(int petIndex)
	{
		int packetSize = summonPetPkt.Length;
		if (summonPetAddress == 0)
		{
			loadPacket(summonPetPkt, ref summonPetAddress, ref summonPetAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(petIndex);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, summonPetAddress + 2, bytes);
		sendPacket(summonPetAddressRev, packetSize);
	}

	public void recallPet()
	{
		int packetSize = recallPetPkt.Length;
		if (recallPetAddress == 0)
		{
			loadPacket(recallPetPkt, ref recallPetAddress, ref recallPetAddressRev);
		}
		sendPacket(recallPetAddressRev, packetSize);
	}

	public void setPetMode(int petMode)
	{
		int packetSize = setPetModePkt.Length;
		if (setPetModeAddress == 0)
		{
			loadPacket(setPetModePkt, ref setPetModeAddress, ref setPetModeAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(petMode);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, setPetModeAddress + 10, bytes);
		sendPacket(setPetModeAddressRev, packetSize);
	}

	public void setPetFollow()
	{
		int packetSize = setPetFollowPkt.Length;
		if (setPetFollowAddress == 0)
		{
			loadPacket(setPetFollowPkt, ref setPetFollowAddress, ref setPetFollowAddressRev);
		}
		sendPacket(setPetFollowAddressRev, packetSize);
	}

	public void setPetStop()
	{
		int packetSize = setPetStopPkt.Length;
		if (setPetStopAddress == 0)
		{
			loadPacket(setPetStopPkt, ref setPetStopAddress, ref setPetStopAddressRev);
		}
		sendPacket(setPetStopAddressRev, packetSize);
	}

	public void setPetAttack(int targetId)
	{
		int packetSize = setPetAttackPkt.Length;
		if (setPetAttackAddress == 0)
		{
			loadPacket(setPetAttackPkt, ref setPetAttackAddress, ref setPetAttackAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(targetId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, setPetAttackAddress + 2, bytes);
		sendPacket(setPetAttackAddressRev, packetSize);
	}

	public void setPetUseSkill(int targetId, int skillId)
	{
		int packetSize = setPetUseSkillPkt.Length;
		if (setPetUseSkillAddress == 0)
		{
			loadPacket(setPetUseSkillPkt, ref setPetUseSkillAddress, ref setPetUseSkillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(targetId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, setPetUseSkillAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(skillId);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, setPetUseSkillAddress + 10, bytes2);
		sendPacket(setPetUseSkillAddressRev, packetSize);
	}

	public void setPetStandardSkill(int skillId)
	{
		int packetSize = setPetStandardSkillPkt.Length;
		if (setPetStandardSkillAddress == 0)
		{
			loadPacket(setPetStandardSkillPkt, ref setPetStandardSkillAddress, ref setPetStandardSkillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(skillId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, setPetStandardSkillAddress + 10, bytes);
		sendPacket(setPetStandardSkillAddressRev, packetSize);
	}

	public void useGenieSkill(short skillId, int targetId)
	{
		int packetSize = useGenieSkillPkt.Length;
		if (useGenieSkillAddress == 0)
		{
			loadPacket(useGenieSkillPkt, ref useGenieSkillAddress, ref useGenieSkillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(skillId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useGenieSkillAddress + 2, bytes);
		byte[] bytes2 = BitConverter.GetBytes(targetId);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, useGenieSkillAddress + 6, bytes2);
		sendPacket(useGenieSkillAddressRev, packetSize);
	}

	public void feedEquippedGenie(byte invIndex, int amount)
	{
		int packetSize = feedEquippedGeniePkt.Length;
		if (feedEquippedGenieAddress == 0)
		{
			loadPacket(feedEquippedGeniePkt, ref feedEquippedGenieAddress, ref feedEquippedGenieAddressRev);
		}
		MemFunctions.MemWriteByte(pr_processHandle, feedEquippedGenieAddress + 2, invIndex);
		byte[] bytes = BitConverter.GetBytes(amount);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, feedEquippedGenieAddress + 3, bytes);
		sendPacket(feedEquippedGenieAddressRev, packetSize);
	}

	public void acceptQuest(int questId)
	{
		_ = acceptQuestPkt.Length;
		if (acceptQuestAddress == 0)
		{
			loadPacket(acceptQuestPkt, ref acceptQuestAddress, ref acceptQuestAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(questId);
		MemFunctions.MemWriteBytes(pr_processHandle, acceptQuestAddress + 10, bytes);
		sendPacket(acceptQuestAddressRev, 26);
	}

	public void handInQuest(int questId, int optionIndex)
	{
		int packetSize = handInQuestPkt.Length;
		if (handInQuestAddress == 0)
		{
			loadPacket(handInQuestPkt, ref handInQuestAddress, ref handInQuestAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(questId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, handInQuestAddress + 10, bytes);
		byte[] bytes2 = BitConverter.GetBytes(optionIndex);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, handInQuestAddress + 14, bytes2);
		sendPacket(handInQuestAddressRev, packetSize);
	}

	public void sellSingleItem(int typeId, int invIndex, int amount, int preco)
	{
		_ = sellSingleItemPkt.Length;
		if (sellSingleItemAddress == 0)
		{
			loadPacket(sellSingleItemPkt, ref sellSingleItemAddress, ref sellSingleItemAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(typeId);
		MemFunctions.MemWriteBytes(pr_processHandle, sellSingleItemAddress + 14, bytes);
		byte[] bytes2 = BitConverter.GetBytes(invIndex);
		MemFunctions.MemWriteBytes(pr_processHandle, sellSingleItemAddress + 18, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(amount);
		MemFunctions.MemWriteBytes(pr_processHandle, sellSingleItemAddress + 22, bytes3);
		byte[] bytes4 = BitConverter.GetBytes(preco);
		MemFunctions.MemWriteBytes(pr_processHandle, sellSingleItemAddress + 26, bytes4);
		sendPacket(sellSingleItemAddressRev, 30);
	}

	public void usarskill(int typeId)
	{
		_ = skill.Length;
		if (sillAddress == 0)
		{
			loadPacket(skill, ref sillAddress, ref skillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(typeId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, sillAddress + 2, bytes);
		sendPacket(skillAddressRev, 12);
	}

	public void buySingleItem(int typeId, int shopIndex, int amount)
	{
		_ = buySingleItemPkt.Length;
		if (buySingleItemAddress == 0)
		{
			loadPacket(buySingleItemPkt, ref buySingleItemAddress, ref buySingleItemAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(typeId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, buySingleItemAddress + 38, bytes);
		byte[] bytes2 = BitConverter.GetBytes(shopIndex);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, buySingleItemAddress + 42, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(amount);
		bytes3.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, buySingleItemAddress + 46, bytes3);
		sendPacket(buySingleItemAddressRev, 50);
	}

	public void repairAll()
	{
		int packetSize = repairAllPkt.Length;
		if (repairAllAddress == 0)
		{
			loadPacket(repairAllPkt, ref repairAllAddress, ref repairAllAddressRev);
		}
		sendPacket(repairAllAddressRev, packetSize);
	}

	public void repairItem(int typeId, byte isEquipped, byte locationIndex)
	{
		int packetSize = repairItemPkt.Length;
		if (repairItemAddress == 0)
		{
			loadPacket(repairItemPkt, ref repairItemAddress, ref repairItemAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(typeId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, repairItemAddress + 10, bytes);
		MemFunctions.MemWriteByte(pr_processHandle, repairItemAddress + 14, isEquipped);
		MemFunctions.MemWriteByte(pr_processHandle, repairItemAddress + 15, locationIndex);
		sendPacket(repairItemAddressRev, packetSize);
	}

	public void upgradeSkill(int skillId)
	{
		int packetSize = upgradeSkillPkt.Length;
		if (upgradeSkillAddress == 0)
		{
			loadPacket(upgradeSkillPkt, ref upgradeSkillAddress, ref upgradeSkillAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(skillId);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, upgradeSkillAddress + 10, bytes);
		sendPacket(upgradeSkillAddressRev, packetSize);
	}

	public PacketSender(IntPtr hHandle)
	{
		pr_processHandle = hHandle;
	}

	public void deselectTarget()
	{
		int packetSize = deselectTargetPkt.Length;
		if (deselectTargetAddress == 0)
		{
			loadPacket(deselectTargetPkt, ref deselectTargetAddress, ref deselectTargetAddressRev);
		}
		sendPacket(deselectTargetAddressRev, packetSize);
	}

	public void Forjar(int id, int quantidade)
	{
		if (forjargetAddress == 0)
		{
			loadPacket(reforjarPkt, ref forjargetAddress, ref forjargetAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(id);
		bytes.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, forjargetAddress + 14, bytes);
		byte[] bytes2 = BitConverter.GetBytes(1);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, forjargetAddress + 16, bytes2);
		byte[] bytes3 = BitConverter.GetBytes(quantidade);
		MemFunctions.MemWriteBytes(pr_processHandle, forjargetAddress + 18, bytes3);
		sendPacket(forjargetAddressRev, 22);
	}

	public void Ress()
	{
		if (ress == 0)
		{
			loadPacket(resspkt, ref ress, ref ressrev);
		}
		sendPacket(ressrev, 6);
	}

	public void AceitarRessComEP()
	{
		if (AceitarRessComSacer == 0)
		{
			loadPacket(AceitarRessComSacerpkt, ref AceitarRessComSacer, ref AceitarRessComSacerrev);
		}
		sendPacket(AceitarRessComSacerrev, 6);
	}

	public void DialogNPC(int npcID)
	{
		if (dialogAddress == 0)
		{
			loadPacket(dialogPkt, ref dialogAddress, ref dialogtagetAddressRev);
		}
		byte[] bytes = BitConverter.GetBytes(npcID);
		MemFunctions.MemWriteBytes(pr_processHandle, dialogAddress + 2, bytes);
		sendPacket(dialogtagetAddressRev, 6);
	}

	public void adicionarAddAnel()
	{
		if (forjaraneladdress == 0)
		{
			loadPacket(forjaranelpkt, ref forjaraneladdress, ref forjaraneladdressrev);
		}
		sendPacket(forjaraneladdressrev, 18);
	}

	private void loadSendPacketOpcode()
	{
		sendPacketOpcodeAddress = MemFunctions.AllocateMemory1(pr_processHandle, sendPacketOpcode.Length);
		MemFunctions.MemWriteBytes(pr_processHandle, sendPacketOpcodeAddress, sendPacketOpcode);
		byte[] bytes = BitConverter.GetBytes(pacall);
		bytes.Reverse();
		byte[] bytes2 = BitConverter.GetBytes(RBA);
		bytes2.Reverse();
		MemFunctions.MemWriteBytes(pr_processHandle, sendPacketOpcodeAddress + 28, bytes);
		MemFunctions.MemWriteBytes(pr_processHandle, sendPacketOpcodeAddress + 38, bytes2);
		packetAddressLocation = sendPacketOpcodeAddress + 8;
		packetSizeAddress = sendPacketOpcodeAddress + 18;
	}

	public void Forjar_Dragao_Errante()
	{
		if (forjar_Dragao_Errante_address == 0)
		{
			loadPacket(Forjar_Dragao_Errante_Pkt, ref forjar_Dragao_Errante_address, ref forjar_Dragao_Errante_addressrev);
		}
		sendPacket(forjar_Dragao_Errante_addressrev, 22);
	}

	public void ForjarFornalha(byte botao)
	{
		if (fornalhaddress == 0)
		{
			loadPacket(fornalhaptk, ref fornalhaddress, ref fornalhaddressrev);
		}
		BitConverter.GetBytes(botao).Reverse();
		sendPacket(fornalhaddressrev, fornalhaptk.Length);
	}

	public void sendPacket(byte[] packetLocation, int packetSize)
	{
		if (sendPacketOpcodeAddress == 0)
		{
			loadSendPacketOpcode();
		}
		MemFunctions.MemWriteBytes(pr_processHandle, packetAddressLocation, packetLocation);
		MemFunctions.MemWriteByte(pr_processHandle, packetSizeAddress, (byte)packetSize);
		MemFunctions.WaitForSingleObject(MemFunctions.CreateRemoteThread(pr_processHandle, sendPacketOpcodeAddress));
	}

	private void loadPacket(byte[] packet, ref int packetAddress, ref byte[] packetAddressRev)
	{
		packetAddress = MemFunctions.AllocateMemory1(pr_processHandle, packet.Length);
		if (packetAddress == 0)
		{
			packetAddressRev = null;
			return;
		}
		MemFunctions.MemWriteBytes(pr_processHandle, packetAddress, packet);
		packetAddressRev = BitConverter.GetBytes(packetAddress);
		packetAddressRev.Reverse();
	}

	private void loadPacketx64(byte[] packet, ref long packetAddress, ref byte[] packetAddressRev)
	{
		packetAddress = MemFunctions.AllocateMemory(pr_processHandle, packet.Length);
		MemFunctions.MemWriteBytes(pr_processHandle, packetAddress, packet);
		packetAddressRev = BitConverter.GetBytes(packetAddress);
		packetAddressRev.Reverse();
	}

	public bool StartPipeReceiver()
	{
		int processId = GetProcessId(pr_processHandle);
		return StartPipeReceiver(processId);
	}

	public bool StartPipeReceiver(int targetPid)
	{
		if (pipeReceiverThread != null && pipeReceiverThread.IsAlive)
		{
			return true;
		}
		if (targetPid <= 0)
		{
			return false;
		}
		pipeReceiverPid = targetPid;
		pipeReceiverRunning = true;
		receivingPipePackets = false;
		pipeReceiverThread = new Thread(PipeReceiverThread);
		pipeReceiverThread.IsBackground = true;
		pipeReceiverThread.Start();
		return true;
	}

	public void StopPipeReceiver()
	{
		pipeReceiverRunning = false;
		receivingPipePackets = false;
		try
		{
			if (pipeServer != null)
			{
				pipeServer.Close();
				pipeServer.Dispose();
				pipeServer = null;
			}
		}
		catch
		{
		}
		try
		{
			if (pipeReceiverThread != null && pipeReceiverThread.IsAlive)
			{
				pipeReceiverThread.Join(1000);
			}
		}
		catch
		{
		}
	}

	public void ReceivePipePacket(byte[] packet)
	{
		if (packet != null)
		{
			ReceivePipePacket(packet, packet.Length);
		}
	}

	public void ReceivePipePacket(byte[] packet, int size)
	{
		ProcessReceivedPipePacket(packet, size);
	}

	private void PipeReceiverThread()
	{
		string pipeName = "LogolisClientPipe_" + pipeReceiverPid;
		while (pipeReceiverRunning)
		{
			try
			{
				using NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.None, 8196, 8196);
				pipeServer = namedPipeServerStream;
				namedPipeServerStream.WaitForConnection();
				receivingPipePackets = true;
				while (pipeReceiverRunning && namedPipeServerStream.IsConnected)
				{
					byte[] array = new byte[4];
					if (!ReadExact(namedPipeServerStream, array, array.Length))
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
						ProcessReceivedPipePacket(array2, num);
					}
				}
			}
			catch (ObjectDisposedException)
			{
			}
			catch (IOException)
			{
			}
			catch
			{
			}
			finally
			{
				receivingPipePackets = false;
				pipeServer = null;
			}
			if (pipeReceiverRunning)
			{
				Thread.Sleep(300);
			}
		}
		receivingPipePackets = false;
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

	private void ProcessReceivedPipePacket(byte[] packet, int size)
	{
		if (packet == null || size <= 0)
		{
			return;
		}
		if (OnPipePacketReceived != null)
		{
			OnPipePacketReceived(packet, size);
			return;
		}
		byte[] array = new byte[size];
		Buffer.BlockCopy(packet, 0, array, 0, size);
		long packetAddress = 0L;
		byte[] packetAddressRev = null;
		loadPacketx64(array, ref packetAddress, ref packetAddressRev);
		if (packetAddress != 0L && packetAddressRev != null)
		{
			sendPacket(packetAddressRev, size);
		}
	}

	~PacketSender()
	{
		if (fornalhaddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, fornalhaddress);
		}
		if (forjar_Dragao_Errante_address != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, forjar_Dragao_Errante_address);
		}
		if (forjaraneladdress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, forjaraneladdress);
		}
		if (forjargetAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, forjargetAddress);
		}
		if (packetAddressLocation != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, packetAddressLocation);
		}
		if (packetSizeAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, packetSizeAddress);
		}
		if (sendPacketOpcodeAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, sendPacketOpcodeAddress);
		}
		if (deselectTargetAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, deselectTargetAddress);
		}
		if (acceptDuelAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptDuelAddress);
		}
		if (acceptPartyInviteAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptPartyInviteAddress);
		}
		if (acceptQuestAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptQuestAddress);
		}
		if (acceptRequestByFemaleToBeCarriedAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptRequestByFemaleToBeCarriedAddress);
		}
		if (acceptRequestByMaleToCarryYouAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptRequestByMaleToCarryYouAddress);
		}
		if (acceptRessurectByClericAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, acceptRessurectByClericAddress);
		}
		if (askFemaleToBeCarriedAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, askFemaleToBeCarriedAddress);
		}
		if (askMaleToCarryAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, askMaleToCarryAddress);
		}
		if (beIntimateAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, beIntimateAddress);
		}
		if (buySingleItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, buySingleItemAddress);
		}
		if (cancelActionAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, cancelActionAddress);
		}
		if (dropGoldAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, dropGoldAddress);
		}
		if (dropItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, dropItemAddress);
		}
		if (evictFromPartyAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, evictFromPartyAddress);
		}
		if (feedEquippedGenieAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, feedEquippedGenieAddress);
		}
		if (handInQuestAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, handInQuestAddress);
		}
		if (harvestResourceAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, harvestResourceAddress);
		}
		if (increaseFlySpeedAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, increaseFlySpeedAddress);
		}
		if (increaseStatsByAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, increaseStatsByAddress);
		}
		if (increaseStatsByAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, increaseStatsByAddress);
		}
		if (initiateSettingUpCatShopAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, initiateSettingUpCatShopAddress);
		}
		if (invitePartyAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, invitePartyAddress);
		}
		if (inviteToDuelAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, inviteToDuelAddress);
		}
		if (leavePartyAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, leavePartyAddress);
		}
		if (logOutAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, logOutAddress);
		}
		if (pickUpItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, pickUpItemAddress);
		}
		if (recallPetAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, recallPetAddress);
		}
		if (refusePartyInviteAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, refusePartyInviteAddress);
		}
		if (regularAttackAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, regularAttackAddress);
		}
		if (releaseCarryModeAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, releaseCarryModeAddress);
		}
		if (repairAllAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, repairAllAddress);
		}
		if (repairItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, repairItemAddress);
		}
		if (resurrectToTownAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, resurrectToTownAddress);
		}
		if (resurrectWithScrollAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, resurrectWithScrollAddress);
		}
		if (selectAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, selectAddress);
		}
		if (sellSingleItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, sellSingleItemAddress);
		}
		if (setPartySearchSettingsAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPartySearchSettingsAddress);
		}
		if (setPetAttackAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetAttackAddress);
		}
		if (setPetFollowAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetFollowAddress);
		}
		if (setPetModeAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetModeAddress);
		}
		if (setPetStandardSkillAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetStandardSkillAddress);
		}
		if (setPetStopAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetStopAddress);
		}
		if (setPetUseSkillAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, setPetUseSkillAddress);
		}
		if (shiftPartyCaptainAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, shiftPartyCaptainAddress);
		}
		if (splitStackItemInBankAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, splitStackItemInBankAddress);
		}
		if (splitStackItemInBankToInvAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, splitStackItemInBankToInvAddress);
		}
		if (splitStackItemInInvAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, splitStackItemInInvAddress);
		}
		if (splitStackItemInInvToBankAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, splitStackItemInInvToBankAddress);
		}
		if (startMeditatingAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, startMeditatingAddress);
		}
		if (startNpcDialogueAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, startNpcDialogueAddress);
		}
		if (stopMeditatingAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, stopMeditatingAddress);
		}
		if (summonPetAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, summonPetAddress);
		}
		if (swapEquipWithInvAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, swapEquipWithInvAddress);
		}
		if (swapItemBankAndInvAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, swapItemBankAndInvAddress);
		}
		if (swapItemInBankAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, swapItemInBankAddress);
		}
		if (swapItemInEquipAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, swapItemInEquipAddress);
		}
		if (swapItemInInvAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, swapItemInInvAddress);
		}
		if (toggleFashionDisplayAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, toggleFashionDisplayAddress);
		}
		if (updateInvPositionAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, updateInvPositionAddress);
		}
		if (updateStatsAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, updateStatsAddress);
		}
		if (upgradeSkillAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, upgradeSkillAddress);
		}
		if (useEmotionAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, useEmotionAddress);
		}
		if (useGenieSkillAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, useGenieSkillAddress);
		}
		if (useItemAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, useItemAddress);
		}
		if (useSkillddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, useSkillddress);
		}
		if (useSkillWithoutCastTimeAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, useSkillWithoutCastTimeAddress);
		}
		if (viewPlayerEquipAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, viewPlayerEquipAddress);
		}
		if (sillAddress != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, sillAddress);
		}
		if (atakauxiliar != 0)
		{
			MemFunctions.FreeMemory(pr_processHandle, atakauxiliar);
		}
	}
}
