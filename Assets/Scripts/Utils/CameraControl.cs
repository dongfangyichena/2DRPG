using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    private CinemachineConfiner2D confiner2D;
    private CinemachineVirtualCamera virtualCam;
    private CinemachineBrain brain;

    private void Awake()
    {
        if(FindObjectsByType<CameraControl>(FindObjectsSortMode.None).Length > 1)
    {
            Destroy(gameObject);
            return;
        }
        confiner2D = GetComponent<CinemachineConfiner2D>();
        virtualCam = GetComponent<CinemachineVirtualCamera>();
        brain = Camera.main?.GetComponent<CinemachineBrain>();
        if (brain == null && Camera.main != null)
            brain = Camera.main.gameObject.AddComponent<CinemachineBrain>();
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        GetNewCameraBounds();

        var player = GameObject.FindWithTag("Player");
        if (player != null)
            virtualCam.Follow = player.transform;
    }

    public void ReBind()
    {
        var player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            // 连 Brain 一起关，彻底阻止混合过渡
            if (brain != null) brain.enabled = false;

            virtualCam.enabled = false;
            virtualCam.transform.position = new Vector3(
                player.transform.position.x,
                player.transform.position.y,
                virtualCam.transform.position.z);
            virtualCam.Follow = player.transform;
            virtualCam.enabled = true;

            // 下一帧再开 Brain，让 vcam 先就位
            StartCoroutine(EnableBrainNextFrame());
        }

        var mainCam = Camera.main;
        if (mainCam != null && mainCam.GetComponent<CinemachineBrain>() == null)
            mainCam.gameObject.AddComponent<CinemachineBrain>();

        GetNewCameraBounds();
    }

    private IEnumerator EnableBrainNextFrame()
    {
        yield return null; // 等一帧让 vcam 完成定位
        if (brain != null) brain.enabled = true;
    }

    private void GetNewCameraBounds()
    {
        var obj = GameObject.FindGameObjectWithTag("Bounds");
        if (obj == null) return;
        confiner2D.m_BoundingShape2D = obj.GetComponent<Collider2D>();
        confiner2D.InvalidateCache();
    }
}