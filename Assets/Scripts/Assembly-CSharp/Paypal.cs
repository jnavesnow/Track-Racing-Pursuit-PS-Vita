using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Paypal : GuiClasses
{
	private static List<string> paypalItems = new List<string>();

	public static bool m_haveCar;

	public bool demo;

	public static bool haveCar
	{
		get
		{
			if (bs.isDebug)
			{
				return bs.settings.haveCar;
			}
			return m_haveCar;
		}
	}

	public void Start()
	{
		bs._Paypal = this;
		web.Download("scripts/getItems.php?id=" + bs.deviceUniqueIdentifier, delegate(string s, bool b)
		{
			if (b)
			{
				SetPaypalItems(s.SplitString().ToList());
			}
		}, false);
	}

	public void SetPaypalItems(List<string> list)
	{
		paypalItems = list.Select((string a) => a.Trim()).ToList();
		m_haveCar = paypalItems.Contains("car");
		demo = Application.platform == RuntimePlatform.WP8Player && LicenseInformation.isOnAppTrial;
		if (demo)
		{
			LicenseInformation.PurchaseApp();
		}
	}

	public IEnumerator PaypalBuy(string text, string itemId, string price)
	{
		bool yes = false;
		string text2 = null;
		string price2 = null;
		yield return StartCoroutine(bs.win.ShowWindow2(delegate
		{
			SetupWindow(300f, 200f);
			bs.win.showBackButton = false;
			GUILayout.Label("Buy " + text2 + " for " + price2 + "$?");
			GUILayout.BeginHorizontal();
			yes = GUILayout.Button("Yes", GUILayout.ExpandWidth(expand: true));
			bool flag = GUILayout.Button("No", GUILayout.ExpandWidth(expand: true));
			GUILayout.EndHorizontal();
			if (yes || flag)
			{
				CloseWindow();
			}
		}));
		if (!yes)
		{
			yield break;
		}
		string text3 = "http%3a%2f%2ftmrace%2enet%2f";
		string paypalUrl = "https://www.paypal.com/cgi-bin/webscr?cmd=_xclick&business=LGZU9LEFK7L2A&lc=FI&item_name=" + Uri.EscapeUriString("TrackRacing Pursuit " + text) + "&item_number=car&amount=" + price + "%2e00&currency_code=USD&button_subtype=services&no_note=1&no_shipping=1&rm=1&return=" + text3 + "&cancel_return=" + text3 + "http%3a%2f%2ftmrace%2enet%2f&bn=PP%2dBuyNowBF%3abtn_buynowCC_LG%2egif%3aNonHosted&item_number=" + itemId + "&custom=" + bs.deviceUniqueIdentifier;
		bs.win.ShowWindow(delegate
		{
			SetupWindow(300f);
			bs.win.showBackButton = false;
			GUILayout.Label("You will be redirected to paypal for payment, 1 day refund or bug reports contact soulkey4@gmail.com");
			if (GUILayout.Button("Ok"))
			{
				web.LogEvent(EventGroup.Shop, "Redirect");
				Loader.OpenUrl(paypalUrl);
				ShowWindow(delegate
				{
					Label("Please copy link bellow ctrl+c and paste ctrl+p, make order and after you complete order restart game and you get " + text2);
					GUI.SetNextControlName("a");
					GUILayout.TextArea(paypalUrl);
					GUI.FocusControl("a");
					SelectAll(paypalUrl.Length);
					if (Button("Ok"))
					{
						CloseWindow();
					}
				});
			}
		});
	}

	public static void SelectAll(int len)
	{
	}
}
