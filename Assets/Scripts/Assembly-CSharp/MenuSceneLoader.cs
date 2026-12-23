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
		// Load build index 2 (Assets/Scenes/ChaloHouse.unity) additively
		AsyncOperation op = SceneManager.LoadSceneAsync(2, LoadSceneMode.Additive);
		if (op != null)
		{
			while (!op.isDone)
			{
				yield return null;
			}
		}

		// Hide any background wall/plane in the MainMenu scene (excluding the player/UI)
		Scene menuScene = SceneManager.GetSceneByBuildIndex(0);
		if (menuScene.IsValid())
		{
			foreach (GameObject root in menuScene.GetRootGameObjects())
			{
				if (m_Go != null && root == m_Go)
					continue;

				foreach (MeshRenderer mr in root.GetComponentsInChildren<MeshRenderer>(true))
				{
					string n = mr.gameObject.name.ToLower();
					if (!n.Contains("chicken") && !n.Contains("player") && !n.Contains("gun") && !n.Contains("weapon") && !n.Contains("title") && !n.Contains("text"))
					{
						mr.enabled = false;
					}
				}
			}
		}

		Vector3 anchorPos = Vector3.zero;
		MainMenuScreen mainMenu = FindObjectOfType<MainMenuScreen>();
		if (mainMenu != null && mainMenu.playerPosForThisScreen != null)
		{
			anchorPos = mainMenu.playerPosForThisScreen.position;
		}

		Scene houseScene = SceneManager.GetSceneByBuildIndex(2);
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

			if (hasBounds)
			{
				Vector3 targetCenter = new Vector3(anchorPos.x, anchorPos.y + (houseBounds.extents.y * 0.25f), anchorPos.z + 12f);
				Vector3 offset = targetCenter - houseBounds.center;
				foreach (GameObject root in roots)
				{
					if (root.activeSelf)
					{
						root.transform.position += offset;
					}
				}
			}
		}

		foreach (Camera cam in Camera.allCameras)
		{
			cam.orthographic = false;
			cam.clearFlags = CameraClearFlags.Skybox;
			cam.cullingMask = -1;
			cam.farClipPlane = 1000f;
		}
	}
}
