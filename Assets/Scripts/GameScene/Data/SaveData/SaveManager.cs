using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// 存档读档的单例管理器
/// </summary>
public class SaveManager : BaseManager<SaveManager>
{
    public bool isContinue;//判断是否是继续游戏的标识
    private SaveManager() { }
    //存档
    public void SaveData(SaveData data)
    {
        JsonMgr.Instance.SaveData(data, "data");
    }
    //读档
    public SaveData LoadData()
    {
        return JsonMgr.Instance.LoadData<SaveData>("data");
    }
    //判断是否读档成功
    public bool isSave()
    {
        if(LoadData()!=null)
            return true;
        return false;
    }
    //复活
    public IEnumerator RespawnPlayer()
    {
        var handle = InventoryManager.Instance.LoadItemAssetsAsync();
        yield return handle;
        SaveData data = LoadData();
        if (data == null) 
            yield break;
        InventoryManager.Instance.LoadData(data);
        UIManager.Instance.GetPanel<GamePanel>()?.Refresh();
        if (SceneManager.GetActiveScene().name != data.SceneName)
            yield return SceneManager.LoadSceneAsync(data.SceneName);
        yield return null;
        var player = GameObject.FindWithTag("Player");
        if (player == null) yield break;
        player.GetComponent<SpriteRenderer>().flipX = data.playerFlipX;

        player.transform.position = new Vector3(data.posX, data.posY, data.posZ);
        player.GetComponent<BaseCharacter>().currentHP = (int)data.currentHP;
        player.GetComponent<PlayerInputController>().currentEnergy = data.currentEnergy;
        var pic = player.GetComponent<PlayerInputController>();
        pic.isDie = false;
        pic.isHurt = false;
        pic.inputController.Enable();

        var anim = player.GetComponent<Animator>();
        anim.SetBool("IsDie", false);
        anim.Play("Idle");
    }
    /// <summary>
    /// 保存当前进度
    /// </summary>
    /// <param name="pos">角色当前的位置</param>
    public void SaveCurrentGame(Vector3 pos, int checkpointID = 0)
    {
        SaveData data = new SaveData();
        data.SceneName = SceneManager.GetActiveScene().name;
        data.posX = pos.x;
        data.posY = pos.y;
        data.posZ = pos.z;

        data.CheckPointID = checkpointID;
        var player = GameObject.FindWithTag("Player");
        data.playerFlipX = player.GetComponent<SpriteRenderer>().flipX;
        if (player != null)
        {
            data.currentHP = player.GetComponent<BaseCharacter>().currentHP;
            data.currentEnergy = player.GetComponent<PlayerInputController>().currentEnergy;
        }
        InventoryManager.Instance.SaveData(data);
        QuestManager.Instance.SaveData(data);
        GameState.Instance.SaveData(data);

        SaveData(data);
    }
}
