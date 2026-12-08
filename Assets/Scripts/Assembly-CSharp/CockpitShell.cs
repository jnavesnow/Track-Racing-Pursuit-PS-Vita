using UnityEngine;

// Shows the inward-facing roof/body shell (built by Editor/BuildCockpitShell)
// on the camera's car only while the driver (cockpit) camera is active.
public static class CockpitShell
{
	private static Transform car;

	private static GameObject shell;

	private static bool shown;

	public static void Show(Transform target, bool cockpit)
	{
		if (target != car)
		{
			if (shell != null) shell.SetActive(false);
			car = target;
			shell = (target != null) ? FindDeep(target, "CockpitShell") : null;
			shown = false;
			if (shell != null) shell.SetActive(false);
		}
		if (shell == null || cockpit == shown) return;
		shell.SetActive(cockpit);
		shown = cockpit;
	}

	private static GameObject FindDeep(Transform t, string name)
	{
		if (t.name == name) return t.gameObject;
		for (int i = 0; i < t.childCount; i++)
		{
			GameObject r = FindDeep(t.GetChild(i), name);
			if (r != null) return r;
		}
		return null;
	}
}
