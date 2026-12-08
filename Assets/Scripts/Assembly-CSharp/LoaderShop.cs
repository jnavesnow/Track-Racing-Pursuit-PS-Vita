using UnityEngine;

public class LoaderShop : GuiClasses
{
	public Button buy;

	public Button back;

	internal Quaternion oldRot;

	public Transform mainTransform;

	public void Awake()
	{
		bs._LoaderShop = this;
	}

	public void Start()
	{
		oldRot = mainTransform.rotation;
		back.click += back_click;
		buy.click += buy_click;
		web.LogEvent(EventGroup.Shop, "Start");
	}

	private void buy_click()
	{
		StartCoroutine(bs._Paypal.PaypalBuy("Lamborghini Reventon", "car", (!bs.isDebug) ? "10" : "0"));
		web.LogEvent(EventGroup.Shop, "Buy");
	}

	private void back_click()
	{
		Application.LoadLevel("1");
	}

	public void Update()
	{
		buy.enabled = !Paypal.haveCar;
		Vector3 vector = Vector3.one / 2f;
		if (!bs.android)
		{
			vector = VitaInput.mousePosition;
			vector.x /= Screen.width;
			vector.y /= Screen.height;
		}
		mainTransform.rotation = Quaternion.Slerp(mainTransform.rotation, mainTransform.rotation * Quaternion.Euler((vector.y - 0.5f) * 0f, (vector.x - 0.5f) * 7f, 0f), Time.deltaTime * 3f);
		mainTransform.rotation = Quaternion.Slerp(mainTransform.rotation, oldRot, Time.deltaTime * 0.5f);
	}
}
