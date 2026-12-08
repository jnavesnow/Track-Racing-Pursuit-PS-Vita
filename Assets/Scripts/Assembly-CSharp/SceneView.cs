using UnityEngine;

public class SceneView
{
	public delegate void OnSceneFunc(SceneView sceneView);

	public static OnSceneFunc onSceneGUIDelegate;

	public Camera camera;
}
