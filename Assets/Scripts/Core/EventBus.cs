
using UnityEngine;
using System;
using System.Collections.Generic;

public enum GameEvent
{
    EnterArea,
    DieInArea,

    StatsChanged,

    ActionPerformed
}

public class EventManager : MonoBehaviour
{
    private Dictionary<GameEvent, Action> eventTable = new();
    private Dictionary<GameEvent, int> lastFiredFrame = new();

    private static EventManager _instance;
    private static bool _quitting;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _instance = null;
        _quitting = false; // otherwise stays true across plays if Domain Reload is disabled
    }

    private void Awake()
    {
        Debug.Log($"[EventManager] created | isPlaying={Application.isPlaying}\n{StackTraceUtility.ExtractStackTrace()}", this);
    }

    private void OnApplicationQuit() => Debug.Log("[EventManager] app quit");
    private void OnDestroy() => Debug.Log("[EventManager] destroyed");

    private static EventManager Instance
    {
        get
        {
            if (_instance == null)
            {
                var em = new GameObject("EventManager");
                _instance = em.AddComponent<EventManager>();
                DontDestroyOnLoad(em);
            }
            return _instance;
        }
    }

    // Only Subscribe is allowed to create the manager
    public static void Subscribe(GameEvent evt, Action listener)
    {
        if (_quitting) return;
        Instance.SubscribeInternal(evt, listener);
    }

    // Nothing to unsubscribe from if it doesn't exist
    public static void Unsubscribe(GameEvent evt, Action listener)
    {
        if (_instance == null) return;
        _instance.UnsubscribeInternal(evt, listener);
    }

    // No manager means no listeners, so there's nothing to raise
    public static void Raise(GameEvent evt)
    {
        if (_instance == null) return;
        _instance.RaiseInternal(evt);
    }

    // private void OnApplicationQuit() => _quitting = true;


    public void SubscribeInternal(GameEvent eventId, Action listener)
    {
        if (!eventTable.ContainsKey(eventId))
        {
            eventTable[eventId] = delegate { };
        }

        eventTable[eventId] += listener;
    }

    public void UnsubscribeInternal(GameEvent eventId, Action listener)
    {
        if (eventTable.ContainsKey(eventId))
        {
            eventTable[eventId] -= listener;
        }
    }

    public void RaiseInternal(GameEvent eventId)
    {
        // Debug.Log("Raised event: " + eventId);
        int currentFrame = Time.frameCount;

        if (lastFiredFrame.TryGetValue(eventId, out int lastFrame) && lastFrame == currentFrame)
            return;

        lastFiredFrame[eventId] = currentFrame;

        if (eventTable.ContainsKey(eventId))
        {
            eventTable[eventId]?.Invoke();
        }
    }
}
