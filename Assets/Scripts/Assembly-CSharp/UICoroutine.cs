using System.Collections;
using UnityEngine;

internal class UICoroutine : IEnumerator
{
	private bool stop;

	private IEnumerator enumerator;

	private MonoBehaviour behaviour;

	public readonly Coroutine coroutine;

	public object Current => enumerator.Current;

	public UICoroutine(MonoBehaviour behaviour, IEnumerator enumerator)
	{
		this.behaviour = behaviour;
		this.enumerator = enumerator;
		coroutine = this.behaviour.StartCoroutine(this);
	}

	public bool MoveNext()
	{
		if (!stop)
		{
			return enumerator.MoveNext();
		}
		return false;
	}

	public void Reset()
	{
		enumerator.Reset();
	}

	public void Stop()
	{
		stop = true;
	}
}
