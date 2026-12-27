using System;
using System.Collections.Generic;

public sealed class EventBus
{
    private readonly Dictionary<Type, List<Delegate>> handlers = new Dictionary<Type, List<Delegate>>();

    public void Subscribe<T>(Action<T> handler)
    {
        if (handler == null)
        {
            throw new ArgumentNullException(nameof(handler));
        }

        Type type = typeof(T);
        if (!handlers.TryGetValue(type, out List<Delegate> list))
        {
            list = new List<Delegate>();
            handlers.Add(type, list);
        }

        list.Add(handler);
    }

    public void Unsubscribe<T>(Action<T> handler)
    {
        if (handler == null || !handlers.TryGetValue(typeof(T), out List<Delegate> list))
        {
            return;
        }

        list.Remove(handler);
        if (list.Count == 0)
        {
            handlers.Remove(typeof(T));
        }
    }

    public void Publish<T>(T eventData)
    {
        if (!handlers.TryGetValue(typeof(T), out List<Delegate> list))
        {
            return;
        }

        Action<T>[] snapshot = new Action<T>[list.Count];
        for (int i = 0; i < list.Count; i++)
        {
            snapshot[i] = (Action<T>)list[i];
        }

        foreach (Action<T> handler in snapshot)
        {
            handler(eventData);
        }
    }

    public void Clear()
    {
        handlers.Clear();
    }
}
