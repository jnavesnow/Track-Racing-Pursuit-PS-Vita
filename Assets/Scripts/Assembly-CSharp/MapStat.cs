using System;
using UnityEngine;

[Serializable]
public class MapStat
{
	public string mapName2 = "mp";

	public string mapName = "mp";

	public int cacheVersion;

	public string mapJson = "mp";

	public string mapIcon = "mp";

	public string mapUrl = "mp";

	public string mapBy = "mp";

	public string userName;

	public string userId;

	public int mapVersion;

	public int featured = 1;

	public int id;

	public bool newMap;

	public int playCount;

	private Texture2D m_texture;

	private bool inited;

	public string music = string.Empty;

	public float rate;

	public int chapter;

	public int gametype;

	internal Texture2D texture
	{
		get
		{
			if (!inited && !string.IsNullOrEmpty(mapIcon))
			{
				inited = true;
			}
			return m_texture;
		}
	}
}
