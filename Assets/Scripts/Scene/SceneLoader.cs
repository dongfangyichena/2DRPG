using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class SceneLoader : SingleAutoMono<SceneLoader>
{
    private static string pendingSpawnName;
    private Image fadeCover;

    private void Awake()
    {
        // 动态创建全屏黑遮罩
        var canvas = FindAnyObjectByType<Canvas>();
        if (canvas != null)
        {
            var go = new GameObject("FadeCover", typeof(Image));
            go.transform.SetParent(canvas.transform, false);

            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            fadeCover = go.GetComponent<Image>();
            fadeCover.color = new Color(0, 0, 0, 0);
            fadeCover.raycastTarget = false;
        }
    }

    public void LoadScene(string sceneName, string spawnName = null)
    {
        pendingSpawnName = spawnName;
        StartCoroutine(LoadSceneCoroutine(sceneName));
    }

    IEnumerator LoadSceneCoroutine(string sceneName)
    {
        if (sceneName == "BeginScene")
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null)
                Destroy(player);
        }
        if (sceneName == "BeginScene")
        {
            var player = GameObject.FindWithTag("Player");
            if (player != null) Destroy(player);

            var cam = FindAnyObjectByType<CameraControl>();
            if (cam != null) Destroy(cam.gameObject);
        }
        // 淡入黑屏
        if (fadeCover != null)
            fadeCover.DOFade(1f, 0.3f);
        yield return new WaitForSeconds(0.35f);

        // 加载场景
        AsyncOperationHandle handle = Addressables.LoadSceneAsync(sceneName);
        while (!handle.IsDone)
            yield return null;
        yield return null;

        // 重绑摄像机
        var camControl = FindAnyObjectByType<CameraControl>();
        if (camControl != null)
            camControl.ReBind();

        // 传送出生点
        if (!string.IsNullOrEmpty(pendingSpawnName))
        {
            var spawn = GameObject.Find(pendingSpawnName);
            if (spawn != null)
            {
                var player = GameObject.FindWithTag("Player");
                if (player != null)
                    player.transform.position = spawn.transform.position;
            }
            pendingSpawnName = null;
        }

        // 淡出
        if (fadeCover != null)
            fadeCover.DOFade(0f, 0.3f);
    }
}