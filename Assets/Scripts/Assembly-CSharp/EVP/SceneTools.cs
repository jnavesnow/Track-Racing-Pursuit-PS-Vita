using UnityEngine;

namespace EVP
{
	public class SceneTools : MonoBehaviour
	{
		public bool slowTimeMode;

		public float slowTime = 0.3f;

		public KeyCode hotkeyReset = KeyCode.R;

		public KeyCode hotkeyTime = KeyCode.T;

		private void Start()
		{
		}

		private void Update()
		{
			VitaInput.GetKeyDown(hotkeyReset);
			if (VitaInput.GetKeyDown(hotkeyTime))
			{
				slowTimeMode = !slowTimeMode;
			}
			Time.timeScale = (slowTimeMode ? slowTime : 1f);
		}
	}
}
