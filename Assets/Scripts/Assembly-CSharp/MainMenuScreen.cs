using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuSceneLoader : MonoBehaviour
{
	public GameObject menuUI;

	private GameObject m_Go;
	private Transform chickenTransform;
	private Animator chickenAnimator;
	private Vector3 walkCenter;
	private Vector3 walkTarget;
	private float waitTimer;

	private void Awake()
	{
		if (m_Go == null)
		{
			m_Go = Object.Instantiate(menuUI);
		}
	}

	private void Start()
	{
		StartCoroutine(SetupModernMenu());
	}

	private IEnumerator SetupModernMenu()
	{
		// 1. Load ChaloHouse additively behind the MainMenu
		AsyncOperation op = SceneManager.LoadSceneAsync("ChaloHouse", LoadSceneMode.Additive);
		if (op != null)
		{
			while (!op.isDone)
			{
				yield return null;
			}
		}

		// 2. Clean up gameplay objects from ChaloHouse (extra cameras, audio listeners, canvases, spawners)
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

		// 3. Switch the MainMenu camera from solid green to Skybox so ChaloHouse renders
		Camera mainCam = Camera.main;
		if (mainCam != null)
		{
			mainCam.clearFlags = CameraClearFlags.Skybox;
		}

		// 4. Find the preview chicken inside menuUI and set up its walk cycle
		if (m_Go != null)
		{
			chickenAnimator = m_Go.GetComponentInChildren<Animator>(true);
			if (chickenAnimator != null)
			{
				chickenTransform = chickenAnimator.transform;
				walkCenter = chickenTransform.position;
				PickNewWalkTarget();
			}
		}
	}

	private void Update()
	{
		if (chickenTransform == null)
			return;

		if (waitTimer > 0f)
		{
			waitTimer -= Time.deltaTime;
			SetWalkState(false);
			return;
		}

		Vector3 flatTarget = new Vector3(walkTarget.x, chickenTransform.position.y, walkTarget.z);
		Vector3 dir = flatTarget - chickenTransform.position;
		float dist = dir.magnitude;

		if (dist < 0.15f)
		{
			waitTimer = Random.Range(1.2f, 2.8f);
			PickNewWalkTarget();
			SetWalkState(false);
		}
		else
		{
			SetWalkState(true);
			Quaternion lookRot = Quaternion.LookRotation(dir.normalized);
			chickenTransform.rotation = Quaternion.Slerp(chickenTransform.rotation, lookRot, Time.deltaTime * 5f);
			chickenTransform.position += chickenTransform.forward * (1.2f * Time.deltaTime);
		}
	}

	private void PickNewWalkTarget()
	{
		Vector2 offset = Random.insideUnitCircle * 1.4f;
		walkTarget = walkCenter + new Vector3(offset.x, 0f, offset.y);
	}

	private void SetWalkState(bool walking)
	{
		if (chickenAnimator == null)
			return;

		foreach (AnimatorControllerParameter param in chickenAnimator.parameters)
		{
			if (param.type == AnimatorControllerParameterType.Bool)
			{
				string p = param.name.ToLower();
				if (p.Contains("walk") || p.Contains("run") || p.Contains("move"))
					chickenAnimator.SetBool(param.name, walking);
			}
			else if (param.type == AnimatorControllerParameterType.Float)
			{
				string p = param.name.ToLower();
				if (p.Contains("speed") || p.Contains("move"))
					chickenAnimator.SetFloat(param.name, walking ? 0.5f : 0f);
			}
		}
	}
}
