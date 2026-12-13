using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CPathWalkerManager
{
	protected Dictionary<int, List<iRoadSignPath>> m_dictPathWalker;

	protected HashSet<int> m_closedIDs;

	public CPathWalkerManager()
	{
		m_dictPathWalker = new Dictionary<int, List<iRoadSignPath>>();
		m_closedIDs = new HashSet<int>();
	}

	public void Initialize(int nCount)
	{
	}

	public void Go(int nID, List<Vector3> ltPath, float fWaveDelayTime = -1f)
	{
		if (ltPath.Count < 1) return;
		if (m_closedIDs.Contains(nID)) return;
		var levelInfo = iGameApp.GetInstance()?.m_GameScene?.CurGameLevelInfo;
		if (levelInfo == null || !levelInfo.bHasRoadSign) return;
		GameObject gameObject = PrefabManager.Spawn(4000);
		if (gameObject == null) return;
		gameObject.transform.position = ltPath[0];
		gameObject.transform.rotation = Quaternion.identity;
		iRoadSignPath component = gameObject.GetComponent<iRoadSignPath>();
		if (component == null)
		{
			PrefabManager.Release(gameObject);
			return;
		}
		Vector3[] array = iTween.PathGenerate(ltPath.ToArray());
		int num = 1;
		if (array.Length > 1) num = array.Length / 20;
		ltPath.Clear();
		Vector3 vector = Vector3.zero;
		for (int i = 0; i < array.Length; i++)
		{
			if (!(vector != Vector3.zero) || !(Vector3.Distance(vector, array[i]) < 4f) || i == 0 || i == array.Length - 1)
			{
				vector = array[i];
				ltPath.Add(array[i]);
			}
		}
		component.WaveID = nID;
		component.Initialize(ltPath, fWaveDelayTime);
		component.Go();
		AddPath(nID, component);
	}

	public void CloseNewSpawns(int nID)
	{
		m_closedIDs.Add(nID);
		if (!m_dictPathWalker.ContainsKey(nID)) return;
		m_dictPathWalker[nID].RemoveAll(p => p == null || !p.IsActive);
		if (m_dictPathWalker[nID].Count == 0)
		{
			m_dictPathWalker.Remove(nID);
		}
	}

	public void Stop(int nID, float delaytime = 0f)
	{
		if (!m_dictPathWalker.ContainsKey(nID)) return;
		foreach (iRoadSignPath item in m_dictPathWalker[nID])
		{
			if (item != null && item.IsActive && item.WaveID == nID)
			{
				item.DestroyWhenFinish(delaytime);
			}
		}
		m_dictPathWalker[nID].Clear();
		m_dictPathWalker.Remove(nID);
	}

	public void StopAll()
	{
		foreach (List<iRoadSignPath> value in m_dictPathWalker.Values)
		{
			foreach (iRoadSignPath item in value)
			{
				if (item != null && item.IsActive)
				{
					item.DestroyWhenFinish(0f);
				}
			}
			value.Clear();
		}
		m_dictPathWalker.Clear();
	}

	public void Reset()
	{
		StopAll();
		m_closedIDs.Clear();
	}

	protected void AddPath(int nID, iRoadSignPath path)
	{
		if (!m_dictPathWalker.ContainsKey(nID))
		{
			m_dictPathWalker.Add(nID, new List<iRoadSignPath>());
		}
		m_dictPathWalker[nID].Add(path);
	}
}