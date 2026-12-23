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

		// Find where the menu rooster is standing so we can align ChaloHouse behind it
		Vector3 anchorPos = Vector3.zero;
		MainMenuScreen mainMenu = FindObjectOfType<MainMenuScreen>();
		if (mainMenu != null && mainMenu.playerPosForThisScreen != null)
		{
			anchorPos = mainMenu.playerPosForThisScreen.position;
		}

		Scene houseScene = SceneManager.GetSceneByName("ChaloHouse");
		if (houseScene.IsValid())
		{
			GameObject[] roots = houseScene.GetRootGameObjects();
			Bounds houseBounds = new Bounds();
			bool hasBounds = false;

			foreach (GameObject root in roots)
			{
				foreach (Camera cam in root.GetComponentsInChildren<Camera>(true))
					cam.gameObject.SetActive(false);

				foreach (AudioListener al in root.GetComponentsInChildren<AudioListener>(true))
					al.enabled = false;

				foreach (Canvas c in root.GetComponentsInChildren<Canvas>(true))
					c.gameObject.SetActive(false);

				string lower = root.name.ToLower();
				if (lower.Contains("spawn") || lower.Contains("manager") || lower.Contains("network") || lower.Contains("photon"))
				{
					root.SetActive(false);
					continue;
				}

				foreach (Renderer r in root.GetComponentsInChildren<Renderer>(true))
				{
					if (!hasBounds)
					{
						houseBounds = r.bounds;
						hasBounds = true;
					}
					else
					{
						houseBounds.Encapsulate(r.bounds);
					}
				}
			}

			// Move the entire ChaloHouse map so its center sits right behind the menu chicken
			if (hasBounds)
			{
				Vector3 offset = (anchorPos + new Vector3(0f, -1.5f, 8f)) - houseBounds.center;
				foreach (GameObject root in roots)
				{
					if (root.activeSelf)
					{
						root.transform.position += offset;
					}
				}
			}
		}

		// Force every active camera to render Skybox + 3D geometry instead of solid green
		foreach (Camera cam in Camera.allCameras)
		{
			cam.clearFlags = CameraClearFlags.Skybox;
			cam.farClipPlane = 1000f;
		}
	}
}
