using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;
    public List<Level> levels = new List<Level>();
    public int currentLevelIndex = 1;
    public List<ItemData> PickedUpItems = new List<ItemData>();

    [SerializeField] public GameObject itemPrefab;
    [SerializeField] public Transform itemParent;
    [SerializeField] private Sprite[] itemSprites;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        InitializeLevels();

        DontDestroyOnLoad(gameObject);

        // Don't call LoadLevel here - wait until managers are initialized
        // Debug.Log("Level Manager Awakened");
    }

    void Start()
    {
        // Load level in Start when other managers are likely initialized
        LoadLevel(currentLevelIndex);
    }

    public void InitializeLevels()
    {
        Level level1 = new Level();
        level1.SetState(LevelState.Unlocked);
        level1.levelIndex = 1;
        level1.objectives.Add("Examine the body");
        level1.objectives.Add("Talk to Elizabeth");
        level1.objectives.Add("Go to Detective room");
        level1.objectives.Add("Talk to Lillian");
        level1.objectives.Add("Go to Lillian room");
        level1.objectives.Add("Pick up body");
        level1.objectives.Add("Pick up wine");
        level1.objectives.Add("Talk to Lillian 2");
        level1.objectives.Add("Talk to kid");

        Level level2 = new Level();
        level2.SetState(LevelState.Locked);
        level2.levelIndex = 2;

        Level level3 = new Level();
        level3.SetState(LevelState.Locked);
        level3.levelIndex = 3;

        Level level4 = new Level();
        level4.SetState(LevelState.Locked);
        level4.levelIndex = 4;

        Level level5 = new Level();
        level5.SetState(LevelState.Locked);
        level5.levelIndex = 5;

        Level level6 = new Level();
        level6.SetState(LevelState.Locked);
        level6.levelIndex = 6;

        levels.Add(level1);
        levels.Add(level2);
        levels.Add(level3);
        levels.Add(level4);
        levels.Add(level5);
        levels.Add(level6);
    }

    public void LoadLevel(int levelIndex)
    {
        if (levelIndex < 1 || levelIndex > levels.Count)
        {
            Debug.LogError("Invalid level index: " + levelIndex);
            return;
        }

        currentLevelIndex = levelIndex;
        Level level = levels[levelIndex - 1];

        // Spawn items first (this probably doesn't depend on other managers)
        level.SpawnItemsForScene(levelIndex);
        ChecklistManager.Instance.InitializeChecklist(level.objectives);

        // Use safe calls to other managers with null checks
        switch (levelIndex)
        {
            // LEVEL 1 EVENTS
            case 1:
                if (EventManager.Instance != null)
                {
                    EventManager.Instance.RegisterEvent("LookAtBody");
                    EventManager.Instance.RegisterEvent("LookAtWine");
                }
                else
                {
                    Debug.LogWarning("EventManager not available during level load");
                }

                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.CurrentLevel = 1;
                    DialogueManager.Instance.FilterDialogueForCurrentLevel();
                }
                else
                {
                    Debug.LogWarning("DialogueManager not available during level load");
                }
                break;
            // LEVEL 2 EVENTS
            case 2:
                if (DialogueManager.Instance != null)
                {
                    if (EventManager.Instance != null)
                    {
                        EventManager.Instance.RegisterEvent("PickUpUpperLetter");
                        EventManager.Instance.RegisterEvent("PickUpTowel");
                    }
                    else
                    {
                        Debug.LogWarning("EventManager not available during level load");
                    }

                    if (DialogueManager.Instance != null)
                    {
                        DialogueManager.Instance.CurrentLevel = 2;
                        DialogueManager.Instance.FilterDialogueForCurrentLevel();
                    }
                    else
                    {
                        Debug.LogWarning("DialogueManager not available during level load");
                    }
                    break;
                }
                break;

            // LEVEL 3 EVENTS
            case 3:
                if (DialogueManager.Instance != null)
                {
                    if (EventManager.Instance != null)
                    {
                        EventManager.Instance.RegisterEvent("PickUpLaudanum");
                    }
                    else
                    {
                        Debug.LogWarning("EventManager not available during level load");
                    }

                    if (DialogueManager.Instance != null)
                    {
                        DialogueManager.Instance.CurrentLevel = 3;
                        DialogueManager.Instance.FilterDialogueForCurrentLevel();
                    }
                    else
                    {
                        Debug.LogWarning("DialogueManager not available during level load");
                    }
                    break;
                }
                break;
            // LEVEL 4 EVENTS
            case 4:
                if (EventManager.Instance != null)
                {
                    EventManager.Instance.RegisterEvent("PickUpLowerLetter");
                    EventManager.Instance.RegisterEvent("PickUpNotes");
                    EventManager.Instance.RegisterEvent("PickUpPrescription");
                }
                else
                {
                    Debug.LogWarning("EventManager not available during level load");
                }

                if (DialogueManager.Instance != null)
                {
                    DialogueManager.Instance.CurrentLevel = 4;
                    DialogueManager.Instance.FilterDialogueForCurrentLevel();
                }
                else
                {
                    Debug.LogWarning("DialogueManager not available during level load");
                }
                break;
            default:
                Debug.Log("Level loaded: " + levelIndex);
                break;
        }
    }

    public void MoveItemToPickedUp(ItemData item)
    {
        Debug.Log($"Item being picked up: {item.Title}");

        if (currentLevelIndex >= 1 && currentLevelIndex <= levels.Count)
        {
            levels[currentLevelIndex - 1].items.Remove(item);
            PickedUpItems.Add(item);
        }
    }

    public void CompleteLevel(int levelIndex)
    {
        if (levelIndex == currentLevelIndex)
        {
            currentLevelIndex++;

            // Notify journal about progress
            Journal journal = FindFirstObjectByType<Journal>();
            if (journal != null)
            {
                journal.UpdateUnlockedLevel(currentLevelIndex);
            }

            LoadLevel(currentLevelIndex);
        }
    }
}