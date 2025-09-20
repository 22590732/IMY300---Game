// DialogueStateManager.cs
using System.Collections.Generic;
using UnityEngine;

public class DialogueStateManager : MonoBehaviour
{
    public static DialogueStateManager Instance;

    // Tracks current dialogue set for each character by level
    private Dictionary<string, Dictionary<int, int>> characterDialogueStates =
        new Dictionary<string, Dictionary<int, int>>();

    // Tracks which events have triggered dialogue changes
    private Dictionary<string, List<string>> eventTriggers =
        new Dictionary<string, List<string>>();

    private Dictionary<string, Dictionary<int, int>> lastDialogueSets =
        new Dictionary<string, Dictionary<int, int>>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Don't try to access EventManager here - it might not be initialized yet
    }

    void Start()
    {
        // Wait until Start to register with EventManager when it's guaranteed to be initialized
        if (EventManager.Instance != null)
        {
            EventManager.Instance.AddListener(gameObject);
        }
        else
        {
            Debug.LogWarning("EventManager.Instance is null - DialogueStateManager won't receive events");
        }
    }

    public void InitializeCharacter(string characterName, int startingSetID = 0, int level = 1)
    {
        if (!characterDialogueStates.ContainsKey(characterName))
        {
            characterDialogueStates[characterName] = new Dictionary<int, int>();
        }
        if (!characterDialogueStates[characterName].ContainsKey(level))
        {
            characterDialogueStates[characterName][level] = startingSetID;
        }
    }

    public int GetLastDialogueSet(string characterName, int level)
    {
        if (lastDialogueSets.ContainsKey(characterName) &&
            lastDialogueSets[characterName].ContainsKey(level))
        {
            return lastDialogueSets[characterName][level];
        }
        return -1;
    }

    public void SetLastDialogueSet(string characterName, int setID, int level = -1)
    {
        if (level == -1) level = LevelManager.Instance.currentLevelIndex;

        if (!lastDialogueSets.ContainsKey(characterName))
            lastDialogueSets[characterName] = new Dictionary<int, int>();

        
        lastDialogueSets[characterName][level] = setID;
        Debug.Log($"Set last dialogue set for {characterName} to {setID}");
        
    }

    public int GetCurrentDialogueSet(string characterName, int level)
    {
        if (characterDialogueStates.ContainsKey(characterName) &&
            characterDialogueStates[characterName].ContainsKey(level))
        {
            return characterDialogueStates[characterName][level];
        }
        return 0; // Default fallback
    }

    public void AdvanceDialogueOnEvent(string characterName, string eventName, int newSetID, int level = -1)
    {
        if (level == -1) level = LevelManager.Instance.currentLevelIndex;

        if (!eventTriggers.ContainsKey(eventName))
            eventTriggers[eventName] = new List<string>();

        // Only trigger once per event
        if (!eventTriggers[eventName].Contains(characterName))
        {
            SetDialogueSet(characterName, newSetID, level);
            eventTriggers[eventName].Add(characterName);
        }
    }

    public void SetDialogueSet(string characterName, int setID, int level = -1)
    {
        if (level == -1) level = LevelManager.Instance.currentLevelIndex;

        if (characterDialogueStates.ContainsKey(characterName))
        {
            characterDialogueStates[characterName][level] = setID;
        }
    }

    public void OnEventCompleted(Event completedEvent)
    {
        // Handle event-based dialogue progression here
        switch (completedEvent.EventName)
        {
            case "LookAtBody":
                // Check status of Event named LookAtWine
                if (EventManager.Instance.eventList.Exists(e => e.EventName == "LookAtWine" && e.IsCompleted))
                {
                    AdvanceDialogueOnEvent("Lillian", "LookAtBody", 104);
                }
                break;

            case "LookAtWine":
                if (EventManager.Instance.eventList.Exists(e => e.EventName == "LookAtBody" && e.IsCompleted))
                {
                    AdvanceDialogueOnEvent("Lillian", "LookAtWine", 104);
                }
                break;

                // case "EnteredCrimeScene":
                //     AdvanceDialogueOnEvent("Lillian", "EnteredCrimeScene", 104);
                //     break;
        }
    }
}