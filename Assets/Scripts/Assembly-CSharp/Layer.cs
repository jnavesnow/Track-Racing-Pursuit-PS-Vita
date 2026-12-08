using UnityEngine;

public static class Layer
{
	public static int def = LayerMask.NameToLayer("Default");

	public static int level = LayerMask.NameToLayer("level");

	public static int levelMask = (1 << def) | (1 << level);

	public static int particles = 2;

	public static int dontSpawn = LayerMask.NameToLayer("DontSpawn");

	public static int car = LayerMask.NameToLayer("car");

	public static int allmask = levelMask | (1 << car);
}
