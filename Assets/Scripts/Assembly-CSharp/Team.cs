using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public class Team
{
	public TeamEnum team;

	public int score;

	public string teamName
	{
		get
		{
			if (team == TeamEnum.Blue)
			{
				return "Cops";
			}
			return "Gang";
		}
	}

	public bool cop
	{
		get
		{
			if (team == TeamEnum.Blue)
			{
				return bs._Loader.pursuit;
			}
			return false;
		}
	}

	public IEnumerable<Player> players => bs._Game.playersList.Where((Player a) => a.pv.teamEnum == team);

	public int count => players.Count();
}
