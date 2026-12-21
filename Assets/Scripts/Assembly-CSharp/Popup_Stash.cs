using System.Collections.Generic;
using UnityEngine;

public class Popup_Stash : MonoBehaviour
{
	public Top_Bar top_bar;

	public Popup_Capacity_Stash go_capacity_add;

	public TUILabel label_capacity;

	public PageFrame_Stash page_frame;

	public TUILabel label_name;

	public TUILabel label_lock_reason;

	public TUILabel label_price;

	public TUIMeshSprite img_price;

	public Buy_Stash go_buy;

	public Sell_Stash go_sell;

	public Btn_Search_Sell btn_search;

	public TUIButtonClick btn_add;

	public Btn_Search_Sell btn_sell;

	public Btn_Search_Sell btn_buy_mat;

	public TUIButtonClick btn_sell_mat;

	public TUIButtonClick btn_select_all;

	private Btn_Select_Stash goods_control;

	private bool btn_sell_enable = true;
	
	private bool btn_search_enable = true;

	private TUIStashInfo stash_info;

	private string gold_texture = "title_jingbi";

	private string crystal_texture = "title_shuijing";

	public PopupGoldToCrystal popup_gold_to_crystal;

	public PopupCrystalNoEnough popup_crystal_no_enough;

	private void Start()
	{
		SetPriceTextNull();
		SetSellBtnEnableEx(false);
		SetSellButtonLayout(false);
	}


	public void ShowCapacityAdd()
	{
		if (stash_info == null || stash_info.stash_update_info == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		int level = stash_info.level;
		int num = stash_info.stash_update_info.Length;
		int nowCapacity = stash_info.GetNowCapacity();
		TUIStashUpdateInfo stashLevelInfo = stash_info.GetStashLevelInfo();
		int max_capacity = stashLevelInfo.max_capacity;
		TUIPriceInfo price_info = stashLevelInfo.price_info;
		if (price_info == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		string introduce = stashLevelInfo.introduce;
		go_capacity_add.SetInfo(nowCapacity, max_capacity, price_info, introduce);
		go_capacity_add.transform.localPosition = new Vector3(0f, 0f, go_capacity_add.transform.localPosition.z);
		go_capacity_add.GetComponent<Animation>().Play();
	}

	public void CloseCapacityAdd()
	{
		go_capacity_add.transform.localPosition = new Vector3(0f, -1000f, go_capacity_add.transform.localPosition.z);
	}

	public void ShowBuy()
	{
		if (stash_info == null || goods_control == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		TUIGoodsInfo info = goods_control.GetGoodsInfo();
		if (info == null) return;
		iGameData gameData = iGameApp.GetInstance().m_GameData;
		if (gameData == null) return;
		iDataCenter dataCenter = gameData.GetDataCenter();
		if (dataCenter == null) return;
		if (!dataCenter.IsMaterialUnlockedForPurchase(info.id)) return;
		CItemInfoLevel itemInfo = gameData.GetItemInfo(info.id, 1);
		if (itemInfo == null) return;
		TUIPriceInfo buyPrice = new TUIPriceInfo(
				itemInfo.nPurchasePrice,
				itemInfo.isCrystalPurchase ? UnitType.Crystal : UnitType.Gold);
		int maxBuyable = CalcMaxBuyable(buyPrice, dataCenter, info.id);
		if (maxBuyable < 1) return;
		go_buy.SetParam(maxBuyable, buyPrice);
		go_buy.transform.localPosition = new Vector3(0f, 0f, go_buy.transform.localPosition.z);
		go_buy.GetComponent<Animation>().Play();
	}

	public void HideBuy()
	{
		go_buy.transform.localPosition = new Vector3(0f, -2000f, go_buy.transform.localPosition.z);
		go_buy.SetParamNull();
		RefreshBuyBtnState();
	}

	public void ShowSell()
	{
		if (btn_sell_enable)
		{
			go_sell.transform.localPosition = new Vector3(0f, 0f, go_sell.transform.localPosition.z);
			go_sell.GetComponent<Animation>().Play();
		}
	}

	public void HideSell()
	{
		go_sell.transform.localPosition = new Vector3(0f, -2000f, go_sell.transform.localPosition.z);
		ResetSellUI();
	}

	private void SetSellButtonLayout(bool selectAllActive)
	{
		if (btn_sell_mat == null) return;

		if (selectAllActive)
		{
			btn_sell_mat.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
			btn_sell_mat.transform.localPosition = new Vector3(-45f, btn_sell_mat.transform.localPosition.y, btn_sell_mat.transform.localPosition.z);
		}
		else
		{
			btn_sell_mat.transform.localScale = Vector3.one;
			btn_sell_mat.transform.localPosition = new Vector3(0f, btn_sell_mat.transform.localPosition.y, btn_sell_mat.transform.localPosition.z);
		}
	}

	private void ResetSellUI()
	{
		if (btn_select_all != null)
			btn_select_all.gameObject.SetActive(false);
		SetSellButtonLayout(false);
	}

	public void SetInfo(TUIStashInfo m_stash_info, GameObject go_invoke)
	{
		if (m_stash_info == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		stash_info = m_stash_info;
		int level = m_stash_info.level;
		int nowCapacity = m_stash_info.GetNowCapacity();
		TUIStashUpdateInfo stashLevelInfo = m_stash_info.GetStashLevelInfo();
		if (stashLevelInfo == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		int max_capacity = stashLevelInfo.max_capacity;
		SetCapacityInfo(nowCapacity, max_capacity);
		AddPage(m_stash_info.goods_info_list, go_invoke);
	}

	public void SetCapacityInfo(int m_now_count, int m_max_count)
	{
		if (label_capacity == null)
		{
			Debug.LogWarning("error!");
		}
		else if (m_now_count > m_max_count)
		{
			label_capacity.Text = "{color:FF0000FF}" + m_now_count + "{color}/" + m_max_count;
		}
		else
		{
			label_capacity.Text = "{color:FFFFFFFF}" + m_now_count + "{color}/" + m_max_count;
		}
	}

	public void AddCapacity(bool m_sfx_open)
	{
		if (stash_info == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		TUIStashUpdateInfo stashLevelInfo = stash_info.GetStashLevelInfo();
		if (stashLevelInfo == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		TUIPriceInfo price_info = stashLevelInfo.price_info;
		if (price_info == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		int level = stashLevelInfo.level;
		int price = price_info.price;
		UnitType unit_type = price_info.unit_type;
		int num = 0;
		switch (unit_type)
		{
		case UnitType.Gold:
			num = top_bar.GetGoldValue();
			num -= price;
			top_bar.SetGoldValue(num);
			if (m_sfx_open)
			{
				CUISound.GetInstance().Play("UI_Trade");
			}
			break;
		case UnitType.Crystal:
			num = top_bar.GetCrystalValue();
			num -= price;
			top_bar.SetCrystalValue(num);
			if (m_sfx_open)
			{
				CUISound.GetInstance().Play("UI_Crystal");
			}
			break;
		}
		stash_info.level++;
		int nowCapacity = stash_info.GetNowCapacity();
		int max_capacity = stash_info.GetStashLevelInfo().max_capacity;
		bool flag = stash_info.IsStashLevelMax();
		if (btn_add != null && flag)
		{
			btn_add.gameObject.SetActiveRecursive(false);
		}
		SetCapacityInfo(nowCapacity, max_capacity);
	}

	public int GetAddCapacityPrice()
	{
		return 0;
	}

	public void AddPage(List<TUIGoodsInfo> goods_info_list, GameObject go_invoke)
	{
		page_frame.AddPage(goods_info_list, go_invoke);
	}

	public void SetPriceText(string m_name, TUIPriceInfo m_price)
	{
		if (m_price == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		label_name.Text = m_name;
		label_price.Text = m_price.price.ToString();
		if (m_price.unit_type == UnitType.Gold)
		{
			img_price.texture = gold_texture;
		}
		else if (m_price.unit_type == UnitType.Crystal)
		{
			img_price.texture = crystal_texture;
		}
	}

	public void SetPriceTextNull()
	{
		label_name.Text = string.Empty;
		label_price.Text = string.Empty;
		img_price.texture = string.Empty;
	}

	public int GetBuyCount()
	{
		return go_buy.GetCountNow();
	}

	public void SetBuyParamPlus(int m_plus)
	{
		go_buy.SetCountPlus(m_plus);
	}

	public void SetBuyParamSubstract(int m_sub)
	{
		go_buy.SetCountSubstract(m_sub);
	}

	public void SetSellParam(int m_count, TUIPriceInfo m_price)
	{
		go_sell.SetParam(m_count, m_price);
	}

	public void SetSellParamNull()
	{
		go_sell.SetParamNull();
	}

	public void SetSellParamPlus(int m_plus)
	{
		go_sell.SetCountPlus(m_plus);
	}

	public void SetSellParamSubstract(int m_substract)
	{
		go_sell.SetCountSubstract(m_substract);
	}

	public Btn_Select_Stash GetGoodsControl()
	{
		return goods_control;
	}

	public int GetSellCount()
	{
		return go_sell.GetCountNow();
	}

	public void SetSellParamMax()
	{
		if (go_sell != null)
			go_sell.SetCountMax();
	}

	public void SetGoodsControl(Btn_Select_Stash control)
	{
		if (control != null)
		{
			if (goods_control != control)
			{
				goods_control = control;
				TUIGoodsInfo goodsInfo = goods_control.GetGoodsInfo();
				if (goodsInfo != null && goodsInfo.count != 0)
				{
					SetPriceText(goodsInfo.name, goodsInfo.price_info);
					SetSellParam(goodsInfo.count, goodsInfo.price_info);
					SetSellBtnEnableEx(true);
					bool showSelectAll = goodsInfo.count >= 3;
					if (btn_select_all != null)
						btn_select_all.gameObject.SetActive(showSelectAll);
					SetSellButtonLayout(showSelectAll);
					RefreshBuyBtnState();
				}
				else
				{
					SetPriceTextNull();
					SetSellParamNull();
					SetSellBtnEnableEx(false);
					if (btn_select_all != null)
						btn_select_all.gameObject.SetActive(false);
					SetSellButtonLayout(false);
					RefreshBuyBtnState();
				}
			}
		}
		else
		{
			goods_control = null;
			SetPriceTextNull();
			SetSellParamNull();
			SetSellBtnEnableEx(false);
			if (btn_select_all != null)
				btn_select_all.gameObject.SetActive(false);
			SetSellButtonLayout(false);
		}
	}

	public void UpdateBuyGoods(bool m_open_sfx)
	{
		if (go_buy == null || goods_control == null || stash_info == null) return;
		int totalPrice = go_buy.GetTotalPrice();
		UnitType unitType = go_buy.GetUnitType();
		int num = 0;
		switch (unitType)
		{
			case UnitType.Gold:
				num = top_bar.GetGoldValue();
				num -= totalPrice;
				top_bar.SetGoldValue(num);
				if (m_open_sfx) CUISound.GetInstance().Play("UI_Trade");
				break;
			case UnitType.Crystal:
				num = top_bar.GetCrystalValue();
				num -= totalPrice;
				top_bar.SetCrystalValue(num);
				if (m_open_sfx) CUISound.GetInstance().Play("UI_Crystal");
				break;
		}
		TUIGoodsInfo goodsInfo = goods_control.GetGoodsInfo();
		if (goodsInfo == null) return;
		int newCount = goodsInfo.count + GetBuyCount();
		goods_control.SetSellInfo(newCount);
		if (newCount > 0)
		{
			SetPriceText(goodsInfo.name, goodsInfo.price_info);
			SetSellParam(newCount, goodsInfo.price_info);
			SetSellBtnEnableEx(true);
			bool showSelectAll = newCount >= 3;
			if (btn_select_all != null) btn_select_all.gameObject.SetActive(showSelectAll);
			SetSellButtonLayout(showSelectAll);
		}
		int nowCapacity = stash_info.GetNowCapacity();
		int max_capacity = stash_info.GetStashLevelInfo().max_capacity;
		SetCapacityInfo(nowCapacity, max_capacity);
	}

	public void RefreshBuyBtnState() {
		if (btn_buy_mat == null) return;
		bool showLockReason = false;
		string lockReason = string.Empty;
		if (goods_control == null || goods_control.GetGoodsInfo() == null)
		{
			btn_buy_mat.SetStateDisable();
		}
		else
		{
			TUIGoodsInfo info = goods_control.GetGoodsInfo();
			if (info == null)
			{
				btn_buy_mat.SetStateDisable();
			}
			else
			{
				iGameData gameData = iGameApp.GetInstance().m_GameData;
				iDataCenter dataCenter = gameData != null ? gameData.GetDataCenter() : null;
				if (dataCenter != null && dataCenter.IsMaterialUnlockedForPurchase(info.id))
				{
					if (dataCenter.GetMaterialRoom(info.id) <= 0)
						btn_buy_mat.SetStateDisable();
					else
						btn_buy_mat.SetStateNormal();
				}
				else
				{
					btn_buy_mat.SetStateDisable();
					showLockReason = true;
					int levelID = dataCenter != null ? dataCenter.GetFirstLevelForMaterial(info.id) : -1;
					if (levelID > 0 && gameData != null)
					{
						var levelCenter = gameData.GetGameLevelCenter();
						if (levelCenter != null)
						{
							string display = levelCenter.GetLevelDisplayName(levelID);
							if (!string.IsNullOrEmpty(display))
								lockReason = display;
						}
					}
				}
			}
		}
		if (label_lock_reason != null)
		{
			label_lock_reason.Text = lockReason;
			label_lock_reason.gameObject.SetActive(showLockReason && !string.IsNullOrEmpty(lockReason));
		}
	}

	public void UpdateSellGoods(bool m_open_sfx)
	{
		if (go_sell == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		int totalPrice = go_sell.GetTotalPrice();
		UnitType unitType = go_sell.GetUnitType();
		int num = 0;
		switch (unitType)
		{
		case UnitType.Gold:
			num = top_bar.GetGoldValue();
			num += totalPrice;
			top_bar.SetGoldValue(num);
			if (m_open_sfx)
			{
				CUISound.GetInstance().Play("UI_Trade");
			}
			break;
		case UnitType.Crystal:
			num = top_bar.GetCrystalValue();
			num += totalPrice;
			top_bar.SetCrystalValue(num);
			if (m_open_sfx)
			{
				CUISound.GetInstance().Play("UI_Crystal");
			}
			break;
		}
		TUIGoodsInfo goodsInfo = goods_control.GetGoodsInfo();
		int num2 = goodsInfo.count - GetSellCount();
		if (num2 > 0)
		{
			goods_control.SetSellInfo(num2);
			SetPriceText(goodsInfo.name, goodsInfo.price_info);
			SetSellParam(goodsInfo.count, goodsInfo.price_info);
		}
		else if (num2 == 0)
		{
			goods_control.SetSellInfo(num2);
			SetPriceTextNull();
			SetSellParamNull();
			SetSellBtnEnableEx(false);
		}
		else
		{
			Debug.LogWarning("error!!!");
		}
		int nowCapacity = stash_info.GetNowCapacity();
		int max_capacity = stash_info.GetStashLevelInfo().max_capacity;
		SetCapacityInfo(nowCapacity, max_capacity);
		RefreshBuyBtnState();
	}

	public void SetSellBtnEnableEx(bool m_bool)
	{
		if (btn_sell_enable != m_bool)
		{
			btn_sell_enable = m_bool;
		}
		if (!m_bool)
		{
			btn_sell.SetStateDisable();
		}
		else
		{
			btn_sell.SetStateNormal();
		}
	}

	public void SetSearchBtnEnableEx(bool m_bool)
	{
		if (btn_sell_enable != m_bool)
		{
			btn_sell_enable = m_bool;
		}
		if (!m_bool)
		{
			btn_sell.SetStateDisable();
		}
		else
		{
			btn_sell.SetStateNormal();
		}
	}

	private int CalcMaxBuyable(TUIPriceInfo buyPrice, iDataCenter dataCenter, int materialID)
	{
		int room = dataCenter.GetBuyRoom(materialID);
		if (room < 1) return 0;
		int price = buyPrice.price;
		if (price <= 0) price = 1;
		int affordable = (buyPrice.unit_type == UnitType.Gold)
		? dataCenter.Gold / price
		: dataCenter.Crystal / price;
		return Mathf.Min(room, affordable);
	}

	public void SetTopBarInfo(TUIPlayerInfo m_info)
	{
		if (m_info == null)
		{
			Debug.LogWarning("error! no found info");
			return;
		}
		int role_id = m_info.role_id;
		int level = m_info.level;
		int exp = m_info.exp;
		int level_exp = m_info.level_exp;
		int gold = m_info.gold;
		int crystal = m_info.crystal;
		top_bar.SetAllValue(level, exp, level_exp, gold, crystal, role_id);
	}

	public void ShowPopupGoldToCrystal(int m_gold, int m_crystal)
	{
		if (popup_gold_to_crystal != null)
		{
			string title = "You need more gold";
			string introduce = "Buy the missing " + m_gold + " Gold?";
			popup_gold_to_crystal.Show();
			popup_gold_to_crystal.SetInfo(title, introduce, m_gold, m_crystal, UnitType.Crystal);
		}
	}

	public void HidePopupGoldToCrystal()
	{
		if (popup_gold_to_crystal != null)
		{
			popup_gold_to_crystal.Hide();
		}
	}

	public int GetGoldExchangeCount()
	{
		if (popup_gold_to_crystal != null)
		{
			return popup_gold_to_crystal.GetGoldExchangeCount();
		}
		return 0;
	}

	public int GetCrystalExchangeCount()
	{
		if (popup_gold_to_crystal != null)
		{
			return popup_gold_to_crystal.GetCrystalExchangeCount();
		}
		return 0;
	}

	public void DoGoldExchange()
	{
		if (popup_gold_to_crystal == null || top_bar == null)
		{
			Debug.LogWarning("error!");
			return;
		}
		int goldExchangeCount = popup_gold_to_crystal.GetGoldExchangeCount();
		int crystalExchangeCount = popup_gold_to_crystal.GetCrystalExchangeCount();
		int goldValue = top_bar.GetGoldValue();
		int crystalValue = top_bar.GetCrystalValue();
		goldValue += goldExchangeCount;
		crystalValue -= crystalExchangeCount;
		if (crystalValue < 0)
		{
			Debug.LogWarning("error!");
			return;
		}
		top_bar.SetGoldValue(goldValue);
		top_bar.SetCrystalValue(crystalValue);
	}

	public void ShowPopupCrystalNoEnough(int m_crystal)
	{
		if (popup_crystal_no_enough != null)
		{
			string title = "you're " + m_crystal + " crystals short";
			string introduce = "Get more now?";
			popup_crystal_no_enough.Show();
			popup_crystal_no_enough.SetInfo(title, introduce, m_crystal, "OK");
		}
	}

	public void HidePopupCrystalNoEnough()
	{
		if (popup_crystal_no_enough != null)
		{
			popup_crystal_no_enough.Hide();
		}
	}

	public int GetCrystalNoEnoughCount()
	{
		if (popup_crystal_no_enough != null)
		{
			return popup_crystal_no_enough.GetCrystalNoEnoughCount();
		}
		return 0;
	}
}
