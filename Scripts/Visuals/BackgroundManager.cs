using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private void Start()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        ScaleBackgroundToCamera();
    }

    private void Update()
    {
        ScaleBackgroundToCamera();
    }
    private void ScaleBackgroundToCamera()
    {
        float cameraHeight = Mathf.Sqrt(2f) * mainCamera.orthographicSize * 2f;
        float cameraWidth = Mathf.Sqrt(2f) * cameraHeight * mainCamera.aspect;

        transform.localScale = new Vector3(cameraWidth / spriteRenderer.sprite.bounds.size.x, cameraHeight / spriteRenderer.sprite.bounds.size.y, 1);
        transform.position = new Vector3(mainCamera.transform.position.x, mainCamera.transform.position.y, transform.position.z);
    }
}
