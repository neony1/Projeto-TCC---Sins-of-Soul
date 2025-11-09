using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(Camera))]
public class ManualCameraSize : MonoBehaviour
{
    public float width = 10f;
    public float height = 5f;

    private Camera cam;

    void Update()
    {
        if (!cam) cam = GetComponent<Camera>();

        float screenAspect = (float)Screen.width / Screen.height;
        float targetAspect = width / height;

        if (screenAspect >= targetAspect)
        {
            // barras verticais (ajusta largura)
            float scale = targetAspect / screenAspect;
            cam.rect = new Rect((1f - scale) / 2f, 0f, scale, 1f);
        }
        else
        {
            // barras horizontais (ajusta altura)
            float scale = screenAspect / targetAspect;
            cam.rect = new Rect(0f, (1f - scale) / 2f, 1f, scale);
        }
    }
}
