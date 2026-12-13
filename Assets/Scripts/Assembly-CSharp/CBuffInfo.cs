public class CBuffInfo
{
	public int nID;

	public int nType;

	public int nSlot;

	public int nPriority;

	public int[] arrEffHold;

	public int[] arrEffAdd;

	public int[] arrEffDel;

	public string sAudioEffHold = string.Empty;

	public string sAudioEffAdd = string.Empty;

	public string sAudioEffDel = string.Empty;

	public float fEffectTime;

	public int[] arrFunc;

	public int[] arrValueX;

	public int[] arrValueY;

	public CBuffInfo()
	{
		arrEffHold = new int[10];
		arrEffAdd = new int[10];
		arrEffDel = new int[10];
		arrFunc = new int[10];
		arrValueX = new int[10];
		arrValueY = new int[10];
	}
}
