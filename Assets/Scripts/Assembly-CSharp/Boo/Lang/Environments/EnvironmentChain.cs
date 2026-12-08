namespace Boo.Lang.Environments
{
	public class EnvironmentChain : IEnvironment
	{
		private readonly IEnvironment[] _chain;

		public EnvironmentChain(params IEnvironment[] chain)
		{
			_chain = chain;
		}

		public TNeed Provide<TNeed>() where TNeed : class
		{
			IEnvironment[] chain = _chain;
			for (int i = 0; i < chain.Length; i++)
			{
				TNeed val = chain[i].Provide<TNeed>();
				if (val != null)
				{
					return val;
				}
			}
			return null;
		}
	}
}
