using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public class AspectRatioUtility : MonoBehaviour
{
    private Camera cam;
    private static Camera backgroundCam;
    private int lastWidth = 0;
    private int lastHeight = 0;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        CreateBackgroundCamera();
        Adjust();
        UpdateCanvases();
    }

    private void Start()
    {
        Adjust();
        UpdateCanvases();
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight)
        {
            Adjust();
            UpdateCanvases();
        }
    }

    private void CreateBackgroundCamera()
    {
        if (backgroundCam == null)
        {
            GameObject bgGo = GameObject.Find("_LetterboxBackgroundCam");
            if (bgGo == null)
            {
                bgGo = new GameObject("_LetterboxBackgroundCam");
                DontDestroyOnLoad(bgGo);
                backgroundCam = bgGo.AddComponent<Camera>();
            }
            else
            {
                backgroundCam = bgGo.GetComponent<Camera>();
            }
        }

        if (backgroundCam != null)
        {
            backgroundCam.depth = -100;
            backgroundCam.clearFlags = CameraClearFlags.SolidColor;
            backgroundCam.backgroundColor = Color.black;
            backgroundCam.cullingMask = 0;
            backgroundCam.rect = new Rect(0f, 0f, 1f, 1f);
            backgroundCam.orthographic = true;
            backgroundCam.useOcclusionCulling = false;
            backgroundCam.allowHDR = false;
            backgroundCam.allowMSAA = false;
        }
    }

    public void UpdateCanvases()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) return;

        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None);
        foreach (Canvas canvas in canvases)
        {
            if (canvas.renderMode == RenderMode.ScreenSpaceOverlay || canvas.worldCamera == null)
            {
                canvas.renderMode = RenderMode.ScreenSpaceCamera;
                canvas.worldCamera = cam;
                float planeDist = 1f;
                if (cam.farClipPlane > cam.nearClipPlane)
                {
                    planeDist = Mathf.Clamp(cam.nearClipPlane + 1f, cam.nearClipPlane + 0.01f, cam.farClipPlane - 0.01f);
                }
                canvas.planeDistance = planeDist;
            }
        }
    }

    public void Adjust()
    {
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) return;

        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float targetAspect = 16.0f / 9.0f;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1.0f)
        {
            Rect rect = cam.rect;
            rect.width = 1.0f;
            rect.height = scaleHeight;
            rect.x = 0;
            rect.y = (1.0f - scaleHeight) / 2.0f;
            cam.rect = rect;
        }
        else
        {
            float scaleWidth = 1.0f / scaleHeight;
            Rect rect = cam.rect;
            rect.width = scaleWidth;
            rect.height = 1.0f;
            rect.x = (1.0f - scaleWidth) / 2.0f;
            rect.y = 0;
            cam.rect = rect;
        }
    }
}
