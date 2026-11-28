using System.Collections;
using UnityEngine;

public class AchievementBar : MonoBehaviour
{
	public TUISlider slider;

	public TUILabel label_text;

	private int last_value;
	private bool has_value;
	private bool pending_reapply;

	public void Show(int m_value, string m_text)
	{
		bool was_update = has_value;
		base.gameObject.SetActiveRecursive(true);
		last_value = m_value;
		has_value = true;
		if (slider != null)
		{
			slider.sliderValue = (float)m_value / 100f;
		}
		if (was_update && !gameObject.activeInHierarchy)
		{
			pending_reapply = true;
		}
		if (label_text != null)
		{
			label_text.Text = m_text;
		}
	}

	public void Hide()
	{
		base.gameObject.SetActiveRecursive(false);
	}

	private void OnEnable()
	{
		if (pending_reapply)
		{
			StartCoroutine(ReapplyNextFrame());
		}
	}

	private IEnumerator ReapplyNextFrame()
	{
		yield return null;
		pending_reapply = false;
		if (slider != null)
		{
			slider.sliderValue = (float)last_value / 100f;
			slider.ForceVisualUpdate();
		}
	}
}