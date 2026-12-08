using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityScript.Lang
{
	public static class ExpandoServices
	{
		[NonSerialized]
		private static List<Expando> _expandos = new List<Expando>();

		public static int ExpandoObjectCount
		{
			get
			{
				Purge();
				return ((ICollection)_expandos).Count;
			}
		}

		public static object SetExpsandoProperty(object target, string name, object value)
		{
			return value;
		}

		public static void Purge()
		{
		}
	}
}
