using UnityEngine;

public class BackToMenuButton : MonoBehaviour
{
	public Transform mainMenu;

	public void GoBack()
	{
		if (bs._LoaderHud != null && mainMenu != null)
		{
			bs._LoaderHud.SetScreen(mainMenu);
		}
	}
}
