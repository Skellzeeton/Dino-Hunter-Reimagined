using System.Collections.Generic;
using UnityEngine;

public class iRoadSignPath : MonoBehaviour
{
	public GameObject mPrefab;

	protected List<iRoadSign> m_ltRoadSign;

	protected int m_nActiveCount;

	protected int m_nIndex;

	protected bool m_bActive;

	protected float m_fTime;

	protected float m_fTimeCount;

	protected bool m_bDestroyWhenFinish;

	protected float m_fDelayTime;

	protected int m_nTargetLoops;

	protected int m_nLoopCount;

	public int WaveID { get; set; }

	public bool IsActive { get { return m_bActive; } }

	private void Awake()
	{
		m_ltRoadSign = new List<iRoadSign>();
		m_nActiveCount = 0;
		m_nIndex = 0;
		m_bActive = false;
		m_fTime = 0.05f;
		m_fTimeCount = 0f;
		m_bDestroyWhenFinish = false;
		m_fDelayTime = 0f;
		m_nTargetLoops = 5;
		m_nLoopCount = 0;
		WaveID = -1;
	}

	private void Update()
	{
		if (!m_bActive || m_nActiveCount < 1)
		{
			return;
		}
		if (IsGamePaused())
		{
			return;
		}
		if (m_fDelayTime > 0f)
		{
			m_fDelayTime -= Time.deltaTime;
			if (m_fDelayTime <= 0f)
			{
				m_fDelayTime = 0f;
				m_bDestroyWhenFinish = true;
			}
		}
		m_fTimeCount += Time.deltaTime;
		if (m_fTimeCount < m_fTime)
		{
			return;
		}
		m_fTimeCount = 0f;
		if (m_nIndex >= 0 && m_nIndex < m_nActiveCount)
		{
			m_ltRoadSign[m_nIndex].Go();
			m_nIndex++;
		}
		if (m_nIndex >= m_nActiveCount)
		{
			if (m_bDestroyWhenFinish)
			{
				if (AnySignStillPlaying())
				{
					return;
				}
				m_bActive = false;
				Destroy();
			}
			else
			{
				m_nLoopCount++;
				if (m_nTargetLoops > 0 && m_nLoopCount >= m_nTargetLoops)
				{
					m_bDestroyWhenFinish = true;
				}
				else
				{
					m_nIndex = 0;
				}
			}
		}
	}

	public void Initialize(List<Vector3> ltPath, float fWaveDelayTime = -1f)
	{
		m_bDestroyWhenFinish = false;
		m_fDelayTime = 0f;
		m_nLoopCount = 0;
		while (m_ltRoadSign.Count < ltPath.Count)
		{
			GameObject go = Object.Instantiate(mPrefab) as GameObject;
			if (go == null) break;
			go.transform.parent = base.transform;
			iRoadSign sign = go.GetComponent<iRoadSign>();
			if (sign == null)
			{
				Object.Destroy(go);
				break;
			}
			m_ltRoadSign.Add(sign);
		}
		int activeCount = Mathf.Min(ltPath.Count, m_ltRoadSign.Count);
		GameObject prev = null;
		for (int i = 0; i < activeCount; i++)
		{
			iRoadSign sign = m_ltRoadSign[i];
			sign.gameObject.SetActiveRecursive(true);
			sign.transform.position = ltPath[i] + new Vector3(0f, 0.5f, 0f);
			if (prev != null)
			{
				sign.transform.forward = sign.transform.position - prev.transform.position;
			}
			sign.ResetForReuse();
			prev = sign.gameObject;
		}
		for (int i = activeCount; i < m_ltRoadSign.Count; i++)
		{
			m_ltRoadSign[i].gameObject.SetActiveRecursive(false);
			m_ltRoadSign[i].ResetForReuse();
		}
		m_nActiveCount = activeCount;
		m_nTargetLoops = ComputeTargetLoops(activeCount, fWaveDelayTime);
		Go();
	}

	protected int ComputeTargetLoops(int activeCount, float fWaveDelayTime)
	{
		const int kMinLoops = 5;
		float loopDuration = activeCount * m_fTime;
		if (fWaveDelayTime > 0f && loopDuration > 0f)
		{
			int fitLoops = Mathf.FloorToInt(fWaveDelayTime / loopDuration);
			return Mathf.Max(kMinLoops, fitLoops);
		}
		return kMinLoops;
	}

	protected bool AnySignStillPlaying()
	{
		for (int i = 0; i < m_nActiveCount; i++)
		{
			if (m_ltRoadSign[i] != null && m_ltRoadSign[i].IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public void Destroy()
	{
		m_bActive = false;
		m_nActiveCount = 0;
		m_nIndex = 0;
		m_bDestroyWhenFinish = false;
		m_fDelayTime = 0f;
		m_nLoopCount = 0;
		PrefabManager.Release(gameObject);
	}

	public void DestroyWhenFinish(float delaytime = 0f)
	{
		if (delaytime <= 0f)
		{
			m_bDestroyWhenFinish = true;
		}
		else
		{
			m_fDelayTime = delaytime;
		}
	}

	public void Go()
	{
		m_nIndex = 0;
		m_fTimeCount = 0f;
		m_bActive = true;
		m_nLoopCount = 0;
	}

	private static bool IsGamePaused()
	{
		var scene = iGameApp.GetInstance()?.m_GameScene;
		return scene != null && scene.isPause;
	}
}