using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class NPCSpawnPoint
{
    public int levelIndex;
    public string sceneName;
    public Transform spawnLocation;
    public int dialogueSetID;
}

[System.Serializable]
public class Event
{
    public string EventName;
    public bool IsCompleted;

    public Event(string eventName)
    {
        EventName = eventName;
        IsCompleted = false;
    }
}

public class EventManager : MonoBehaviour
{
    public static EventManager Instance;

    public List<Event> eventList = new List<Event>();
    public List<GameObject> listeners = new List<GameObject>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Awakened Event Manager");
        }
    }

    void Start()
    {
        RemoveAllNullListeners();
    }

    void RemoveAllNullListeners()
    {
        Debug.Log("Removing Null Listeners");
        listeners.RemoveAll(listener => listener == null);
    }

    public Event GetEvent(string eventName)
    {
        return eventList.Find(e => e.EventName == eventName);
    }

    public void RegisterEvent(string eventName)
    {
        Event newEvent = new Event(eventName);
        eventList.Add(newEvent);
    }

    public void AddListener(GameObject listener)
    {
        if (!listeners.Contains(listener))
        {
            listeners.Add(listener);
        }
    }

    public void CompleteEvent(string eventName)
    {
        Event ev = eventList.Find(e => e.EventName == eventName);
        if (ev != null)
        {
            ev.IsCompleted = true;
            NotifyListeners(ev);
        }
        else
        {
            Debug.LogWarning($"Event '{eventName}' not found.");
        }
    }

    private void NotifyListeners(Event completedEvent)
    {
        foreach (GameObject listener in listeners)
        {
            if (listener != null)
            {
                // Calls SendMessage() on every listener and passes the completed event
                Debug.Log("Notifying listener: " + listener.name);
                listener.SendMessage("OnEventCompleted", completedEvent, SendMessageOptions.DontRequireReceiver);
            }

        }
    }
}
