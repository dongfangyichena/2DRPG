using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class EventInfoBase { }
public class EventInfo<T> : EventInfoBase
{
    public UnityAction<T> actions;
    public EventInfo(UnityAction<T> action)
    {
        actions += action;
    }

}
    public class EventInfo : EventInfoBase
    {
         public UnityAction actions;

        public EventInfo(UnityAction action)
        {
         actions += action;
        }
    }
public class EventCenter : BaseManager<EventCenter>
{
    private Dictionary<E_EventType,EventInfoBase> eventDic=new Dictionary<E_EventType,EventInfoBase>();
    private EventCenter() { }

    public void EventTrigger<T>(E_EventType type,T info)
    {
        if (eventDic.ContainsKey(type))
        {
            (eventDic[type] as EventInfo<T>).actions?.Invoke(info);
        }
    }
    public void EventTrigger(E_EventType type)
    {
        if (eventDic.ContainsKey(type))
        {
            (eventDic[type] as EventInfo).actions?.Invoke();
        }
    }
    public void AddEventListener<T>(E_EventType type, UnityAction<T> func)
    {
        if (eventDic.ContainsKey(type))
        {
            (eventDic[type] as EventInfo<T>).actions += func;
        }
        else
        {
            //eventDic.Add(type, null);
            //(eventDic[type] as EventInfo<T>).actions += func;
            eventDic.Add(type, new EventInfo<T>(func));

        }
    }
    public void AddEventListener(E_EventType type, UnityAction func)
    {
        if (eventDic.ContainsKey(type))
        {
            (eventDic[type] as EventInfo).actions += func;
        }
        else
        {
            eventDic.Add(type, new EventInfo(func));
        }
    }
    public void RemoveEventListener<T>(E_EventType type, UnityAction<T> func)
    {
        if (eventDic.ContainsKey(type))
        {
            (eventDic[type] as EventInfo<T>).actions -= func;
        }
    }
    public void RemoveEventListener(E_EventType type, UnityAction func)
    {
        if (eventDic.ContainsKey(type))
            (eventDic[type] as EventInfo).actions -= func;
    }
    public void Clear()
    {
        eventDic.Clear();
    }
    public void Clear(E_EventType type)
    {
        eventDic.Remove(type);
    }


}
