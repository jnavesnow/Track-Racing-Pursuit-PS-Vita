using System;
using System.Reflection;

public static class EdExt
{
	public static object GetValue(this MemberInfo m, object o)
	{
		try
		{
			if (m is FieldInfo)
			{
				return ((FieldInfo)m).GetValue(o);
			}
			return ((PropertyInfo)m).GetValue(o, null);
		}
		catch (Exception)
		{
			return null;
		}
	}

	public static void SetValue(this MemberInfo m, object o, object v)
	{
		try
		{
			if (m is FieldInfo)
			{
				((FieldInfo)m).SetValue(o, v);
			}
			else
			{
				((PropertyInfo)m).SetValue(o, v, null);
			}
		}
		catch (Exception)
		{
		}
	}
}
