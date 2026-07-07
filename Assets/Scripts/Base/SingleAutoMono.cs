using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingleAutoMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;
    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject obj = new GameObject();
                obj.name =typeof(T).Name;
                instance = obj.AddComponent<T>();
                DontDestroyOnLoad(obj);     
            }
            return instance;
        }
       
    }
}
