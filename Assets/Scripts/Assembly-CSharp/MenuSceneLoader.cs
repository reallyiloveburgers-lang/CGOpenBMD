using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneLoader : MonoBehaviour
{
	public GameObject menuUI;

	private GameObject m_Go;

	private void Awake()
	{
		if (m_Go == null)
		{
			m_Go = Object.Instantiate(menuUI);
		}
	}

	private void Start()
	{
		StartCoroutine(LoadHouseBackground());
	}

	private IEnumerator LoadHouseBackground()
	{
		AsyncOperation op = SceneManager.LoadSceneAsync("ChaloHouse", LoadSceneMode.Additive);
		if (op != null)
		{
			while (!op.isDone)
			{
				yield return null;
			}
		}

		Scene houseScene = SceneManager.GetSceneByName("ChaloHouse");
		if (houseScene.IsValid())
		{
			foreach (GameObject root in houseScene.GetRootGameObjects())
			{
				foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
					cam.gameObject.SetActive(false);

				foreach (AudioListener al in root.GetComponentsInChildren<AudioListener>(true))
					al.enabled = false;

				foreach (Canvas c in root.GetComponentsInChildren<Canvas>(true))
					c.gameObject.SetActive(false);

				string lower = root.name.ToLower();
				if (lower.Contains("spawn") || lower.Contains("manager") || lower.Contains("network") || lower.Contains("photon"))
					root.SetActive(false);
			}
		}

		if (Camera.main != null)
		{
			Camera.main.clearFlags = CameraClearFlags.Skybox;
		}
	}
}
