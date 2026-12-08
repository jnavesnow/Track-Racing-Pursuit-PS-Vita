using System.Collections.Generic;

public class bsInput : bs
{
	private Dictionary<string, SecureInt> secureDict;

	public static InputManager Input2;

	public static InputManager inputManger => Input2;

	public void SetSecure(string key, int value)
	{
		if (secureDict == null)
		{
			secureDict = new Dictionary<string, SecureInt>();
		}
		SecureInt value2;
		if (secureDict.TryGetValue(key, out value2))
		{
			value2.Get();
			value2.Set(value);
		}
		else
		{
			secureDict[key] = new SecureInt(key, value);
		}
	}

	public int GetSecure(string key, int def = 0)
	{
		if (secureDict == null)
		{
			secureDict = new Dictionary<string, SecureInt>();
		}
		SecureInt value;
		if (secureDict.TryGetValue(key, out value))
		{
			return value.Get();
		}
		secureDict[key] = new SecureInt(key, def);
		return def;
	}
}

