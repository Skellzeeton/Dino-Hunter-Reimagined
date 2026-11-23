using System.Collections;
using UnityEngine;

public class AchievementBar : MonoBehaviour
{
	public TUISlider slider;

	public TUILabel label_text;

	private int last_value;
	private bool has_value;

	public void Show(int m_value, string m_text)
	{
		base.gameObject.SetActiveRecursive(true);
		last_value = m_value;
		has_value = true;
		ApplyValue();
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
		if (has_value)
		{
			StartCoroutine(ReapplyNextFrame());
		}
	}

	private IEnumerator ReapplyNextFrame()
	{
		yield return null;
		ApplyValue();
	}

	private void ApplyValue()
	{
		if (slider == null) return;
		slider.sliderValue = (float)last_value / 100f;
		if (isActiveAndEnabled)
		{
			slider.ForceVisualUpdate();
		}
	}
}