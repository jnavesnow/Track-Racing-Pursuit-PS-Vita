using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class SteeringWheel : MonoBehaviour
{
	public Graphic UI_Element;

	private RectTransform rectT;

	private Vector2 centerPoint;

	public float maximumSteeringAngle = 200f;

	public float wheelReleasedSpeed = 200f;

	private float wheelAngle;

	private float wheelPrevAngle;

	private bool wheelBeingHeld;

	public static SteeringWheel instance;

	public float horizontal;

	public float GetClampedValue()
	{
		return wheelAngle / maximumSteeringAngle;
	}

	public float GetAngle()
	{
		return wheelAngle;
	}

	private void Start()
	{
		rectT = UI_Element.rectTransform;
		InitEventsSystem();
		instance = this;
	}

	private void FixedUpdate()
	{
		if (!wheelBeingHeld && !Mathf.Approximately(0f, wheelAngle))
		{
			float num = wheelReleasedSpeed * Time.deltaTime;
			if (Mathf.Abs(num) > Mathf.Abs(wheelAngle))
			{
				wheelAngle = 0f;
			}
			else if (wheelAngle > 0f)
			{
				wheelAngle -= num;
			}
			else
			{
				wheelAngle += num;
			}
		}
		rectT.localEulerAngles = Vector3.back * wheelAngle;
		Debug.Log("Steering Value: " + GetClampedValue());
		horizontal = GetClampedValue();
	}

	private void InitEventsSystem()
	{
		EventTrigger eventTrigger = UI_Element.gameObject.GetComponent<EventTrigger>();
		if (eventTrigger == null)
		{
			eventTrigger = UI_Element.gameObject.AddComponent<EventTrigger>();
		}
		if (eventTrigger.triggers == null)
		{
			eventTrigger.triggers = new List<EventTrigger.Entry>();
		}
		EventTrigger.Entry entry = new EventTrigger.Entry();
		EventTrigger.TriggerEvent triggerEvent = new EventTrigger.TriggerEvent();
		UnityAction<BaseEventData> call = PressEvent;
		triggerEvent.AddListener(call);
		entry.eventID = EventTriggerType.PointerDown;
		entry.callback = triggerEvent;
		eventTrigger.triggers.Add(entry);
		entry = new EventTrigger.Entry();
		triggerEvent = new EventTrigger.TriggerEvent();
		call = DragEvent;
		triggerEvent.AddListener(call);
		entry.eventID = EventTriggerType.Drag;
		entry.callback = triggerEvent;
		eventTrigger.triggers.Add(entry);
		entry = new EventTrigger.Entry();
		triggerEvent = new EventTrigger.TriggerEvent();
		call = ReleaseEvent;
		triggerEvent.AddListener(call);
		entry.eventID = EventTriggerType.PointerUp;
		entry.callback = triggerEvent;
		eventTrigger.triggers.Add(entry);
	}

	public void PressEvent(BaseEventData eventData)
	{
		Vector2 position = ((PointerEventData)eventData).position;
		wheelBeingHeld = true;
		centerPoint = RectTransformUtility.WorldToScreenPoint(((PointerEventData)eventData).pressEventCamera, rectT.position);
		wheelPrevAngle = Vector2.Angle(Vector2.up, position - centerPoint);
	}

	public void DragEvent(BaseEventData eventData)
	{
		Vector2 position = ((PointerEventData)eventData).position;
		float num = Vector2.Angle(Vector2.up, position - centerPoint);
		if (Vector2.Distance(position, centerPoint) > 20f)
		{
			if (position.x > centerPoint.x)
			{
				wheelAngle += num - wheelPrevAngle;
			}
			else
			{
				wheelAngle -= num - wheelPrevAngle;
			}
		}
		wheelAngle = Mathf.Clamp(wheelAngle, 0f - maximumSteeringAngle, maximumSteeringAngle);
		wheelPrevAngle = num;
	}

	public void ReleaseEvent(BaseEventData eventData)
	{
		DragEvent(eventData);
		wheelBeingHeld = false;
	}
}
