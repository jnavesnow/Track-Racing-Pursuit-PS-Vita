using UnityEngine;

public class AccessTime<T>
{
	private T t;

	public int frameCount = 1;

	private int accessTime = -999;

	public T value
	{
		get
		{
			if (needUpdate)
			{
				return default(T);
			}
			return t;
		}
		set
		{
			t = value;
			accessTime = Time.frameCount;
		}
	}

	public bool needUpdate => Time.frameCount - accessTime >= frameCount;

	public override string ToString()
	{
		return value.ToString();
	}
}
