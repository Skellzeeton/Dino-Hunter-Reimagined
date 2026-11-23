using System.Collections.Generic;
using UnityEngine;

public class AchievementScrollList : MonoBehaviour
{
    public TUIScrollList scrollist;

    public AchievementItem prefab_item;

    public TUIRect rect_show;

    private List<TUIOneAchievementInfo> achievement_list;

    private List<AchievementItem> items = new List<AchievementItem>();

    public void DoCreate(TUIAchievementInfo m_info, GameObject m_go_invoke)
    {
        if (scrollist == null || prefab_item == null)
        {
            Debug.LogWarning("error!");
            return;
        }
        achievement_list = m_info.achievement_list;
        if (achievement_list == null)
        {
            Debug.LogWarning("error! no info!");
            return;
        }
        for (int i = 0; i < achievement_list.Count; i++)
        {
            AchievementItem achievementItem = (AchievementItem)Object.Instantiate(prefab_item);
            if (achievementItem != null)
            {
                items.Add(achievementItem);
                achievementItem.transform.parent = base.transform;
                achievementItem.transform.localPosition = new Vector3(0f, 0f, 0f);
				achievementItem.DoCreate(achievement_list[i], (i % 2 != 0) ? true : false, m_go_invoke);
                scrollist.Add(achievementItem.GetComponent<TUIControl>());
                TUIClipBinder component = achievementItem.GetComponent<TUIClipBinder>();
                if (component != null)
                {
                    component.SetClipRect(rect_show);
                    scrollist.Add(component);
                }
            }
            else
            {
                Debug.LogWarning("error!");
            }
        }
    }

    public void Refresh(TUIAchievementInfo m_info)
    {
        if (m_info == null || m_info.achievement_list == null) return;
        achievement_list = m_info.achievement_list;
        foreach (AchievementItem item in items)
        {
            if (item == null) continue;
            foreach (TUIOneAchievementInfo info in achievement_list)
            {
                if (info.id == item.GetID())
                {
                    item.Refresh(info);
                    break;
                }
            }
        }
    }

    public void AfterTakeAchievement(TUIControl m_control)
    {
        if (!(m_control == null) && !(m_control.transform.parent == null))
        {
            AchievementItem component = m_control.transform.parent.GetComponent<AchievementItem>();
            if (!(component == null))
            {
                component.AfterTakeAchievement();
            }
        }
    }

    public TUIAchievementRewardInfo TakeAchievement(TUIControl m_control)
    {
        AchievementItem component = m_control.transform.parent.GetComponent<AchievementItem>();
        if (component == null)
        {
            return null;
        }
        return component.TakeAchievement();
    }
}