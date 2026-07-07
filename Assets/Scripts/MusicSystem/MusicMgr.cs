using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Events;
using UnityEngine.ResourceManagement.AsyncOperations;
/// <summary>
/// 音乐音效管理器
/// </summary>
public class MusicMgr :SingleAutoMono<MusicMgr>
{
    private AudioSource bkMusic;
    public float bkMusicValue = 0.1f;
    public bool bkMusicIsPlay=true;
    private const string POOL_KEY = "SoundObj";

    //正在播放的音效
    private List<AudioSource>soundList = new List<AudioSource>();
    public float soundValue = 0.1f;
    public bool soundIsPlay = true;


    private Dictionary<string, AudioClip> clipCache = new Dictionary<string, AudioClip>();    // AudioClip 缓存
    private Dictionary<string, AsyncOperationHandle<AudioClip>> handleCache = new Dictionary<string, AsyncOperationHandle<AudioClip>>(); // 句柄缓存，用于释放

    private void Awake()
    {
        MusicData data = GameDataMgr.Instance.musicData;
        bkMusicValue = data.musicValue;      // BGM 音量
        bkMusicIsPlay=data.musicOpen;        //BGM开关
        soundValue = data.soundValue;        // SFX 音量
        soundIsPlay = data.soundOpen;        // SFX 开关
    }
    private void Update()
    {
        if(!soundIsPlay)
            return;
        //不停的遍历，把音效列表中播放完毕的移除
        for (int i = soundList.Count - 1; i >= 0; --i)
        {
            if (!soundList[i].isPlaying)
            {
                soundList[i].clip = null;
                PoolMgr.Instance.PushObj(soundList[i].gameObject);
                soundList.RemoveAt(i);
            }
        }
    }
    /// <summary>
    /// 资源加载,优先看之前是否加载过，如果加载过就直接拿来用
    /// </summary>
    /// <param name="key"></param>
    /// <param name="onLoaded"></param>
    public void LoadClip(string key, Action<AudioClip> onLoaded)
    {
        //加载过
        if (clipCache.TryGetValue(key, out AudioClip cached))
        {
            onLoaded?.Invoke(cached);
            return;
        }
        //资源正在加载中
        if (handleCache.TryGetValue(key, out var loadingHandle) && loadingHandle.IsValid())
        {
            loadingHandle.Completed += op =>
            {
                if (op.Status == AsyncOperationStatus.Succeeded)
                    onLoaded?.Invoke(op.Result);
            };
            return;
        }
        //资源第一次加载
        var handle = Addressables.LoadAssetAsync<AudioClip>(key);
        handleCache[key] = handle;//存入句柄便于释放
        handle.Completed += op =>
        {
            if (op.Status == AsyncOperationStatus.Succeeded)
            {
                clipCache[key] = op.Result;//存入到已经加载的字典中
                onLoaded?.Invoke(op.Result);
            }
            else
            {
                Debug.LogError($"[MusicMgr] 加载失败: {key}");
            }
        };
    }
    /// <summary>
    /// 音乐播放
    /// </summary>
    /// <param name="key"></param>
    public void PlayBKMusic(string key)
    {
        if (bkMusic == null)
        {
            GameObject obj = new GameObject();
            obj.name = "BKMusic";
            GameObject.DontDestroyOnLoad(obj);
            bkMusic = obj.AddComponent<AudioSource>();
        }
        LoadClip(key, clip =>
        {
            bkMusic.Stop();
            bkMusic.clip = clip;
            bkMusic.loop = true;
            bkMusic.volume = bkMusicValue;
            if (bkMusicIsPlay)
                bkMusic.Play();
        });
    }
    public void StopBKMusic()
    {
        if(bkMusic!=null)
        {
            bkMusic.Stop(); 
        }
    }
    public void ToggleBKMusic(bool isOn)
    {
        if (isOn)
            bkMusic?.Play();
        else
            bkMusic?.Pause();
    }
    public void PauseBKMusic()
    {
        if (bkMusic != null) 
            bkMusic.Pause();
    }

    public void ChangeBKMusicValue(float v)
    {
        bkMusicValue = v;
        if (bkMusic != null) 
            bkMusic.volume = v;
    }
    public void PlaySound(string key, bool isLoop = false, UnityAction<AudioSource> callBack = null)
    {
        LoadClip(key, clip =>
        {
            GameObject obj = PoolMgr.Instance.GetObj(POOL_KEY);
            if (obj == null) return;

            AudioSource source = obj.GetComponent<AudioSource>();
            if (source == null) return;

            source.Stop();
            source.clip = clip;
            source.loop = isLoop;
            source.volume = soundValue;
            source.Play();

            if (!soundList.Contains(source))
                soundList.Add(source);

            callBack?.Invoke(source);
        });
    }
    public void StopSound(AudioSource source)
    {
        if (!soundList.Contains(source)) 
            return;
        source.Stop();
        soundList.Remove(source);
        source.clip = null;
        PoolMgr.Instance.PushObj(source.gameObject);
    }

    public void ChangeSoundValue(float v)
    {
        soundValue = v;
        for (int i = 0; i < soundList.Count; i++)
        {
            soundList[i].volume = v;
        }
            
    }

    public void PlayOrPauseSound(bool isPlay)
    {
        soundIsPlay = isPlay;
        for (int i = 0; i < soundList.Count; i++)
        {
            if (isPlay) 
                soundList[i].Play();
            else 
                soundList[i].Pause();
        }
    }
    public void ClearSound()
    {
        for (int i = 0; i < soundList.Count; i++)
        {
            soundList[i].Stop();
            soundList[i].clip = null;
            PoolMgr.Instance.PushObj(soundList[i].gameObject);
        }
        soundList.Clear();
    }
    public void ReleaseAll()
    {
        StopBKMusic();
        ClearSound();

        foreach (var kv in handleCache)
        {
            if (kv.Value.IsValid())
                Addressables.Release(kv.Value);
        }
        handleCache.Clear();
        clipCache.Clear();
    }

    private void OnDestroy()
    {
        ReleaseAll();
    }

}
