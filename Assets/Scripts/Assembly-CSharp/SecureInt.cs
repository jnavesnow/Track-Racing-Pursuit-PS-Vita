using System;

[Serializable]
public class SecureInt
{
	public static bool started;

	public static string detectedText = string.Empty;

	public int unEnc;

	private int enc;

	private int? rand;

	private int time;

	public static Random Random = new Random();

	private string name;

	public static bool detected => !string.IsNullOrEmpty(detectedText);

	public SecureInt(string n, int value = 0)
	{
		name = n;
		Set(value);
	}

	public void Set(int value)
	{
		unEnc = value;
		rand = Random.Next(0, 9999);
		time = Environment.TickCount;
		enc = value ^ rand.Value ^ time;
	}

	public int Get()
	{
		if (!rand.HasValue)
		{
			Set(unEnc);
			return unEnc;
		}
		int num = enc ^ rand.Value ^ time;
		if (num != unEnc)
		{
			detectedText = $"{name} from {num} to {unEnc}";
		}
		return num;
	}
}
