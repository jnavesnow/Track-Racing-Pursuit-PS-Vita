using System.Collections;
using System.Collections.Generic;
using Photon;

public class MyCor
{
	public Stack<IEnumerator> cors = new Stack<IEnumerator>();

	public MonoBehaviour mb;

	public IEnumerator cor
	{
		get
		{
			object obj = ((cors.Count <= 0) ? null : cors.Peek());
			return (IEnumerator)obj;
		}
	}

	public bool ended
	{
		get
		{
			if (cor != null && (bool)mb)
			{
				return !mb.enabled;
			}
			return true;
		}
	}

	public override string ToString()
	{
		return mb.name + " " + cor;
	}

	internal void Stop()
	{
		cors.Clear();
	}
}
