using UnityEngine;
using UnityEngine.AI;

public class NavMeshTest : bs
{
	public NavMeshAgent agent;

	public Transform target;

	public void Update()
	{
		agent.SetDestination(target.position);
		Debug.DrawLine(base.pos, agent.nextPosition);
	}
}
