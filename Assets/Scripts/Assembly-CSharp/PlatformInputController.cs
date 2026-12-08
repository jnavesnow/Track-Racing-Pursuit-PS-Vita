using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Character/Platform Input Controller")]
[RequireComponent(typeof(CharacterMotor))]
public class PlatformInputController : MonoBehaviour
{
	public bool autoRotate;

	public float maxRotationSpeed;

	private CharacterMotor motor;

	public PlatformInputController()
	{
		autoRotate = true;
		maxRotationSpeed = 360f;
	}

	public virtual void Awake()
	{
		motor = (CharacterMotor)GetComponent(typeof(CharacterMotor));
	}

	public virtual void Update()
	{
		Vector3 vector = new Vector3(VitaInput.GetAxis("Horizontal"), VitaInput.GetAxis("Vertical"), 0f);
		if (vector != Vector3.zero)
		{
			float magnitude = vector.magnitude;
			vector /= magnitude;
			magnitude = Mathf.Min(1f, magnitude);
			magnitude *= magnitude;
			vector *= magnitude;
		}
		vector = Camera.main.transform.rotation * vector;
		vector = Quaternion.FromToRotation(-Camera.main.transform.forward, base.transform.up) * vector;
		motor.inputMoveDirection = vector;
		motor.inputJump = VitaInput.GetButton("Jump");
		if (autoRotate && !(vector.sqrMagnitude <= 0.01f))
		{
			Vector3 v = ConstantSlerp(base.transform.forward, vector, maxRotationSpeed * Time.deltaTime);
			v = ProjectOntoPlane(v, base.transform.up);
			base.transform.rotation = Quaternion.LookRotation(v, base.transform.up);
		}
	}

	public virtual Vector3 ProjectOntoPlane(Vector3 v, Vector3 normal)
	{
		return v - Vector3.Project(v, normal);
	}

	public virtual Vector3 ConstantSlerp(Vector3 from, Vector3 to, float angle)
	{
		float t = Mathf.Min(1f, angle / Vector3.Angle(from, to));
		return Vector3.Slerp(from, to, t);
	}

	public virtual void Main()
	{
	}
}
