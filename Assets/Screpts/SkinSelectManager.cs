using UnityEngine;

public class SkinSelectManager : MonoBehaviour
{
	[Header("表示するキャラクター")]
	[SerializeField] private GameObject previewCharacter;

	[Header("スキン一覧")]
	[SerializeField] private GameObject[] skinPrefabs;

	private int previewLayer;

	private void Start()
	{
		previewLayer = LayerMask.NameToLayer("PreviewCharacter");

		if (previewLayer == -1)
		{
			Debug.LogError("PreviewCharacterレイヤーが見つかりません！");
			return;
		}

		// Main Cameraにはプレビューキャラクターを映さない
		Camera mainCamera = Camera.main;

		if (mainCamera != null)
		{
			mainCamera.cullingMask &= ~(1 << previewLayer);
		}

		// PreviewCameraにはプレビューキャラクターだけを映す
		GameObject cameraObject = GameObject.Find("PreviewCamera");

		if (cameraObject != null)
		{
			Camera previewCameraComponent = cameraObject.GetComponent<Camera>();

			if (previewCameraComponent != null)
			{
				previewCameraComponent.cullingMask = 1 << previewLayer;
			}
		}

		SelectSkin(0);
	}

	public void SelectSkin(int index)
	{
		if (index < 0 || index >= skinPrefabs.Length)
			return;

		if (previewCharacter != null)
			Destroy(previewCharacter);

		previewCharacter = Instantiate(skinPrefabs[index]);

		SetLayerRecursively(previewCharacter, previewLayer);

		previewCharacter.transform.position = Vector3.zero;
		previewCharacter.transform.rotation = Quaternion.Euler(0, 180, 0);

		if (index == 2)
			previewCharacter.transform.localScale = Vector3.one * 0.6f;
	}

	private void SetLayerRecursively(GameObject obj, int layer)
	{
		obj.layer = layer;

		foreach (Transform child in obj.transform)
		{
			SetLayerRecursively(child.gameObject, layer);
		}
	}
}