using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using XLua;

/// <summary>
/// Lua管理器
/// </summary>
public class LuaEnvMgr : BaseManager<LuaEnvMgr>
{
    private LuaEnv luaEnv;
    public void Init()
    {
        luaEnv=new LuaEnv();
        luaEnv.AddLoader(MyCustomLoader);

    }
    private LuaEnvMgr() { }
    /// <summary>
    /// 先去下载的热更新文件夹找，找不到再去Res本地找，本地目前多用于调试
    /// </summary>
    /// <param name="filepath"></param>
    /// <returns></returns>
    private byte[] MyCustomLoader(ref string filepath)
    {
        string path = Application.persistentDataPath + "/Hotfix/" + filepath + ".lua";
        if (File.Exists(path))
            return File.ReadAllBytes(path);

        TextAsset ta = Resources.Load<TextAsset>("Lua/" + filepath);
        if (ta != null)
        {
            Debug.Log($"[Loader] Resources 找到: Lua/{filepath}");
            return ta.bytes;
        }

        return null;
    }
    /// <summary>
    /// 执行Lua文件
    /// </summary>
    /// <param name="fileName">文件名</param>
    /// <param name="formWhere">调试的时候给它起个名字</param>
    public void DoLuaFile(string fileName, string formWhere = null)
    {
        string str = string.Format("require('{0}')",fileName);
        luaEnv.DoString(str,formWhere);
    }
    //直接执行lua脚本
    public void DoString(string luaScript, string fromWhere = null)
    {
        luaEnv.DoString(luaScript, fromWhere);
    }
    //释放垃圾
    public void Tick()
    {
        luaEnv.Tick();
    }

    //销毁
    public void Dispose()
    {
        luaEnv.Tick();
        luaEnv.Dispose();
    }

}

