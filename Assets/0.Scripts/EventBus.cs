using System;
using System.Collections.Generic;

public static class EventBus
{
    private static readonly Dictionary<Type, Delegate> _eventTable =
        new Dictionary<Type, Delegate>();

    // 이벤트 구독
    public static void Subscribe<T>(Action<T> listener) where T : struct
    {
        Type type = typeof(T);

        if (_eventTable.ContainsKey(type))
        {
            _eventTable[type] = Delegate.Combine(_eventTable[type], listener);
        }
        else
        {
            _eventTable[type] = listener;
        }
    }
    // 이벤트 해제
    public static void UnSubscribe<T>(Action<T> listener) where T : struct
    {
        Type type = typeof(T);
        if(_eventTable.ContainsKey(type))
        {
            Delegate currentDel = Delegate.Remove(_eventTable[type], listener);
            if(currentDel == null)
            {
                _eventTable.Remove(type);
            }
            else
                _eventTable[type] = currentDel;
        }
    }

    // 이벤트 발생
    public static void Publish<T>(T eventData) where T : struct
    {
        Type type = typeof(T);
        if(_eventTable.TryGetValue(type, out Delegate d)) {
            if(d is Action<T> action)
                action.Invoke(eventData);
        }
    }

}
