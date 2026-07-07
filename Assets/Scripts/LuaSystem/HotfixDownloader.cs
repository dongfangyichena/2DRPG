using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// 启动时从服务器下载热更 Lua 文件
/// </summary>
public class HotfixDownloader : MonoBehaviour
{
    public string serverUrl = "http://120.26.79.24/hotfix/";
    public string[] luaFiles = { "spring_festival" };

    IEnumerator Start()
    {
        string dir = Application.persistentDataPath + "/Hotfix/";
        Directory.CreateDirectory(dir);

        foreach (var file in luaFiles)
        {
            string url = serverUrl + file + ".lua";
            UnityWebRequest req = UnityWebRequest.Get(url);
            yield return req.SendWebRequest();

            if (req.result == UnityWebRequest.Result.Success)
            {
                string path = dir + file + ".lua";
                File.WriteAllBytes(path, req.downloadHandler.data);
                Debug.Log($"[Hotfix] 下载成功: {file} → {path}");
            }
            else
            {
                Debug.LogWarning($"[Hotfix] 下载失败: {file}, {req.error}");
            }
        }

        // 下载完再初始化 Lua
        LuaEnvMgr.Instance.Init();
        HotfixBridge.Init(questNPCPrefab);
    }

    public GameObject questNPCPrefab; // Inspector 拖
}