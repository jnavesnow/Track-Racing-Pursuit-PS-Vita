using UnityEngine;

public class BSPPlaneLump
{
	public BSPPlane[] planes;

	public void PrintInfo()
	{
		BSPPlane[] array = planes;
		for (int i = 0; i < array.Length; i++)
		{
			Debug.Log(array[i].ToString());
		}
	}
}
