using System;
using System.Collections.Generic;

public static class EventBus
{
    private static Dictionary<Type, Action<object>> _eventTable =
        new Dictionary<Type, Action<object>>();

    // 이벤트 구독
    public static void Subscribe<T>(Action<T> listener)
    {
        Type type = typeof(T);
        if (_eventTable.ContainsKey(type))
        {
            _eventTable[type] += (obj) => listener((T)obj);
        }
        else
        {
            _eventTable[type] = (obj) => listener((T)obj);
        }
    }
    // 이벤트 해제
    public static void UnSubscribe<T>(Action<T> listener)
    {
        Type type = typeof(T);
        if(_eventTable.ContainsKey(type))
        {
            _eventTable[type] -= (obj) => listener((T)obj);
        }
    }

    // 이벤트 발생
    public static void Publish<T>(T eventData)
    {
        Type type = typeof(T);
        if(_eventTable.ContainsKey(type)) {
            _eventTable[type]?.Invoke(eventData);
        }
    }

}
