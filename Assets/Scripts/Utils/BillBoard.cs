using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class BillBoard : MonoBehaviour
{
    public AssetReference billboardSprite;
    private AsyncOperationHandle<Sprite> spriteHandle;

    void Start()
    {
        spriteHandle = billboardSprite.LoadAssetAsync<Sprite>();
        spriteHandle.Completed += handle =>
        {
            if (handle.Status == AsyncOperationStatus.Succeeded)
                GetComponent<SpriteRenderer>().sprite = handle.Result;
            else
                Debug.LogError($"[BillBoard] º”‘ÿ ß∞‹: {handle.OperationException}");
        };
    }

    void OnDestroy()
    {
        if (spriteHandle.IsValid())
            Addressables.Release(spriteHandle);
    }
}