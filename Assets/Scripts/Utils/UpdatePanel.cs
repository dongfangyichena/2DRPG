using System.Collections;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

/// <summary>
/// 启动脚本 — 挂 UpdateScene 的 Canvas 上
/// 顺序：下载 Lua 热更 → 下载 Addressables 资源 → 进主菜单
/// 以后加新 Lua 文件只需改服务器 manifest.txt，不用改代码
/// </summary>
public class UpdatePanel : MonoBehaviour
{
    [Header("进度条")]
    public Slider progressBar;
    public TextMeshProUGUI progressText;

    [Header("Lua 热更")]
    public string luaServerUrl = "http://120.26.79.24/hotfix/";

    [Header("Addressables 资源热更")]
    public string billboardLabel = "Billboard";

    [Header("场景")]
    public string nextScene = "BeginScene";

    IEnumerator Start()
    {
        string hotfixDir = Application.persistentDataPath + "/Hotfix/";
        Directory.CreateDirectory(hotfixDir);

        float totalSteps = 2f; // Lua + Addressables 各占一半
        float step = 0f;

        // ==================== 步骤 1：下载 Lua ====================
        progressText.text = "检查 Lua 更新...";
        progressBar.value = 0f;

        // 拉服务器清单
        string manifestUrl = luaServerUrl + "manifest.txt";
        UnityWebRequest manifestReq = UnityWebRequest.Get(manifestUrl);
        yield return manifestReq.SendWebRequest();

        if (manifestReq.result != UnityWebRequest.Result.Success)
        {
            // 服务器没清单 → 跳过 Lua 更新
            Debug.Log("[Bootstrap] 无 Lua 更新清单");
        }
        else
        {
            string[] files = manifestReq.downloadHandler.text.Split('\n');

            // 统计有效文件
            int total = 0;
            foreach (var f in files)
                if (!string.IsNullOrEmpty(f.Trim()))
                    total++;

            // 逐个下载
            int downloaded = 0;
            int index = 0;
            foreach (var f in files)
            {
                string file = f.Trim();
                if (string.IsNullOrEmpty(file))
                    continue;

                index++;
                progressText.text = $"更新 Lua: {file} ({index}/{total})";
                progressBar.value = (float)index / total * 0.5f;

                string url = luaServerUrl + file;
                UnityWebRequest req = UnityWebRequest.Get(url);
                yield return req.SendWebRequest();

                if (req.result == UnityWebRequest.Result.Success)
                {
                    File.WriteAllBytes(hotfixDir + file, req.downloadHandler.data);
                    downloaded++;
                    Debug.Log($"[Bootstrap] 下载 Lua: {file}");
                }
                else
                {
                    Debug.LogWarning($"[Bootstrap] 下载失败: {file}, {req.error}");
                }
            }

            step += 1f;
            progressBar.value = step / totalSteps;
            progressText.text = $"Lua 更新: {downloaded}/{total}";
            yield return new WaitForSeconds(0.5f);
        }

        // ==================== 步骤 2：下载 Addressables 资源 ====================
        progressText.text = "检查资源更新...";

        // 检查 catalog
        var checkHandle = Addressables.CheckForCatalogUpdates(false);
        yield return checkHandle;

        bool hasUpdate = checkHandle.Status == AsyncOperationStatus.Succeeded
                      && checkHandle.Result != null
                      && checkHandle.Result.Count > 0;

        Addressables.Release(checkHandle);

        if (hasUpdate)
        {
            var downloadHandle = Addressables.DownloadDependenciesAsync(billboardLabel, false);

            while (!downloadHandle.IsDone)
            {
                float subProgress = downloadHandle.PercentComplete;
                progressBar.value = (step + subProgress) / totalSteps;
                progressText.text = $"下载资源... {(int)(subProgress * 100)}%";
                yield return null;
            }

            if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
                Debug.Log("[Bootstrap] Addressables 资源下载完成");
            else
                Debug.LogWarning("[Bootstrap] Addressables 下载失败");

            Addressables.Release(downloadHandle);
        }
        else
        {
            progressText.text = "资源无需更新";
            yield return new WaitForSeconds(0.5f);
        }

        // ==================== 完成 ====================
        progressBar.value = 1f;
        progressText.text = "加载完成";
        yield return new WaitForSeconds(0.5f);

        SceneLoader.Instance.LoadScene(nextScene);
    }
}