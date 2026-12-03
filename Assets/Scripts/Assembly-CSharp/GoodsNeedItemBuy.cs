using UnityEngine;

public class GoodsNeedItemBuy : MonoBehaviour
{
	public int m_nIndex = -1;
	public TUILabel label_price_normal;
	public TUILabel label_price_press;
	public TUIMeshSprite img_price_unit_normal;
	public TUIMeshSprite img_price_unit_press;
	public GameObject img_lock;
	public TUILabel label_lock_requirement;

	private Vector3 m_position = Vector3.zero;
	private string gold_texture = "title_jingbi";
	private string crystal_texture = "title_shuijing";
	private bool m_bLocked = false;

	private void Start()
	{
		m_position = base.gameObject.transform.localPosition;
	}

	public void SetInfo(TUIPriceInfo price)
	{
		base.gameObject.transform.localPosition = m_position;
		m_bLocked = false;
		SetVisualLocked(false);
		SetRequirementText(-1);
		label_price_normal.Text = price.price.ToString();
		label_price_press.Text = "...";
		if (price.unit_type == UnitType.Gold)
		{
			img_price_unit_normal.texture = gold_texture;
			img_price_unit_press.texture = gold_texture;
		}
		else if (price.unit_type == UnitType.Crystal)
		{
			img_price_unit_normal.texture = crystal_texture;
			img_price_unit_press.texture = crystal_texture;
		}
	}

	public void SetLocked(bool locked, int requiredLevelID = -1)
	{
		m_bLocked = locked;
		SetVisualLocked(locked);
		if (locked)
			SetRequirementText(requiredLevelID);
		else
			SetRequirementText(-1);
	}

	public bool IsLocked()
	{
		return m_bLocked;
	}

	private void SetRequirementText(int requiredLevelID)
	{
		if (label_lock_requirement == null) return;
		if (!m_bLocked || requiredLevelID <= 0)
		{
			label_lock_requirement.Text = string.Empty;
			label_lock_requirement.gameObject.SetActive(false);
			return;
		}
		string displayName = string.Empty;
		var gameData = iGameApp.GetInstance() != null ? iGameApp.GetInstance().m_GameData : null;
		if (gameData != null)
		{
			var levelCenter = gameData.GetGameLevelCenter();
			if (levelCenter != null)
				displayName = levelCenter.GetLevelDisplayName(requiredLevelID);
		}
		if (string.IsNullOrEmpty(displayName))
		{
			label_lock_requirement.Text = string.Empty;
			label_lock_requirement.gameObject.SetActive(false);
			return;
		}
		label_lock_requirement.Text = "Pass " + displayName + " to buy";
		label_lock_requirement.gameObject.SetActive(true);
	}

	private void SetVisualLocked(bool locked)
	{
		if (img_lock != null) img_lock.SetActive(locked);
		if (!locked) return;
		if (label_price_normal != null) label_price_normal.Text = string.Empty;
		if (label_price_press != null) label_price_press.Text = string.Empty;
		if (img_price_unit_normal != null) img_price_unit_normal.texture = string.Empty;
		if (img_price_unit_press != null) img_price_unit_press.texture = string.Empty;
	}

	public void HideInfo()
	{
		label_price_normal.Text = string.Empty;
		label_price_press.Text = string.Empty;
		img_price_unit_normal.texture = string.Empty;
		img_price_unit_press.texture = string.Empty;
		if (img_lock != null) img_lock.SetActive(false);
		if (label_lock_requirement != null)
		{
			label_lock_requirement.Text = string.Empty;
			label_lock_requirement.gameObject.SetActive(false);
		}
		base.gameObject.transform.localPosition = m_position + new Vector3(0f, -1000f, 0f);
	}
}