
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class AspectRatioUtility : MonoBehaviour
{
    [Header("Aspect Ratio Settings")]
    [SerializeField] private float targetAspect = 4f / 3f;

    private Camera cam;

    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        Adjust();
    }

    private void Update()
    {
        if (Screen.width != lastWidth ||
            Screen.height != lastHeight)
        {
            Adjust();
        }
    }

    public void Adjust()
    {
        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        float windowAspect =
            (float)Screen.width / Screen.height;

        float scaleHeight = windowAspect / targetAspect;

        Rect rect = cam.rect;

        if (scaleHeight < 1f)
        {
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) / 2f;
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;

            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) / 2f;
            rect.y = 0f;
        }

        cam.rect = rect;

        lastWidth = Screen.width;
        lastHeight = Screen.height;
    }
}
