using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioEnforcer : MonoBehaviour
{
    public float targetAspectWidth = 16f;
    public float targetAspectHeight = 9f;
    public Canvas canvas;

    private Camera  camera;
    private int  lastScreenWidth;
    private int  lastScreenHeight;

    void Start()
    {
        canvas = FindAnyObjectByType<Canvas>();
        camera = GetComponent<Camera>();
        UpdateAspectRatio();
    }

    void Update()
    {
        canvas.transform.position = new Vector3 (camera.transform.position.x, camera.transform.position.y, 10);
        // Only recalculate if the window size actually changes
        if (Screen.width !=  lastScreenWidth || Screen.height !=  lastScreenHeight)
        {
            UpdateAspectRatio();
        }
        if (camera.orthographicSize == 12)
            canvas.transform.localScale = new Vector3(0.04562274f, 0.04562274f, 0.04562274f);
        if (camera.orthographicSize == 7)
            canvas.transform.localScale = new Vector3(0.02605079f, 0.02605079f, 0.02605079f);

    }

    void UpdateAspectRatio()
    {
         lastScreenWidth = Screen.width;
         lastScreenHeight = Screen.height;

        float targetAspect = targetAspectWidth / targetAspectHeight;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        Rect rect =  camera.rect;

        if (scaleHeight < 1.0f) // Add black bars top and bottom (Letterbox)
        {
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
        }
        else // Add black bars left and right (Pillarbox)
        {
            float scaleWidth = 1.0f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
        }

         camera.rect = rect;
    }
}