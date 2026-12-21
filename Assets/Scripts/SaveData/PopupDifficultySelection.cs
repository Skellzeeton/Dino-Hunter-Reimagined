using UnityEngine;

public class PopupDifficultySelection : MonoBehaviour
{
    private System.Action<int> onSelected;

    public GameObject nightmareLockedObject;

    private bool nightmareLocked = false;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    public void Show(System.Action<int> callback)
    {
        onSelected = callback;
        iDataCenter dc = iGameApp.GetInstance().m_GameData.GetDataCenter();
        bool unlocked = false;
        if (dc != null)
        {
            unlocked = dc.UpdateNightmareUnlockFromSlots();
        }
        else
        {
            unlocked = SettingsManager.Instance.NightmareUnlocked;
        }
        nightmareLocked = !unlocked;
        if (nightmareLockedObject != null)
            nightmareLockedObject.SetActive(nightmareLocked);
        gameObject.SetActive(true);
        base.GetComponent<Animation>().Play();
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        onSelected = null;
    }

    public void SelectEasy()
    {
        if (onSelected != null)
            onSelected(0);
        Hide();
    }

    public void SelectNormal()
    {
        if (onSelected != null)
            onSelected(1);
        Hide();
    }

    public void SelectHard()
    {
        if (onSelected != null)
            onSelected(2);
        Hide();
    }

    public void SelectElite()
    {
        if (onSelected != null)
            onSelected(3);
        Hide();
    }

    public void SelectNightmare()
    {
        if (nightmareLocked)
            return;
        if (onSelected != null)
            onSelected(4);
        Hide();
    }
}