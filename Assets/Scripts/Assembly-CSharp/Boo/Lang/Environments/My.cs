using System;

namespace Boo.Lang.Environments
{
	public static class My<TNeed> where TNeed : class
	{
		public static TNeed Instance
		{
			get
			{
				IEnvironment environment = ActiveEnvironment.Instance;
				if (environment == null)
				{
					throw new InvalidOperationException("Environment is not available!");
				}
				TNeed need = environment.Provide<TNeed>();
				if (need == null)
				{
					throw new InvalidOperationException(string.Format("Environment could not provide '{0}'.", typeof(TNeed)));
				}
				return need;
			}
		}
	}
}
