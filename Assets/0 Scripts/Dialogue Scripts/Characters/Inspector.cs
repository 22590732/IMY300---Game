using UnityEngine;
using System.Collections.Generic;

public class Inspector : MonoBehaviour
{
    private bool playerInRange = false;
    private List<DialogueSet> characterDialogue = new List<DialogueSet>();
    private DialogueSet currentDialogueSet;
    [SerializeField] private List<Vector3> levelSpawnPositions = new List<Vector3>();

    // Configuration: Dialogue sets for each level
    [System.Serializable]
    public class LevelDialogue
    {
        public int level;
        public List<int> dialogueSets;
    }

    [SerializeField] private List<LevelDialogue> levelDialogueConfig = new List<LevelDialogue>();

    public static Inspector Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            EventManager.Instance.AddListener(gameObject);
            // DialogueStateManager.Instance.InitializeCharacter("Inspector", 102);
            SpeakToCharacter();
        }
    }

    void UpdatePositionForLevel()
    {
        int currentLevel = LevelManager.Instance.currentLevelIndex;
        if (levelSpawnPositions.Count >= currentLevel)
        {
            transform.position = levelSpawnPositions[currentLevel - 1];
        }
    }

    public void OnEventCompleted(Event completedEvent)
    {
        // Let DialogueStateManager handle the logic
        DialogueStateManager.Instance.OnEventCompleted(completedEvent);
        UpdatePositionForLevel();
    }

    private void SpeakToCharacter()
    {
        int currentLevel = LevelManager.Instance.currentLevelIndex;
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Inspector", currentLevel);
        int lastSetID = DialogueStateManager.Instance.GetLastDialogueSet("Inspector", currentLevel);

        Debug.Log($"[Inspector] Current Set ID: {currentSetID}, Last Set ID: {lastSetID}");

        // Prevent replay only if it's literally the same as the last one
        if (currentSetID == lastSetID && currentSetID != -1)
        {
            Debug.Log("[Inspector] Same dialogue as last time, skipping.");
            DialogueStateManager.Instance.SetDialogueSet("Inspector", -1, currentLevel);
            return; // don't even run dialogue
        }

        DialogueManager.Instance.CurrentDialogueSet =
            DialogueManager.Instance.GetDialogueSetByID(currentSetID);

        if (DialogueManager.Instance.CheckConditions(currentSetID))
        {
            Debug.Log("[Inspector] Running dialogue set: " + currentSetID);
            DialogueManager.Instance.RunDialogue();

            // Remember what was just spoken (important!)
            DialogueStateManager.Instance.SetLastDialogueSet("Inspector", currentSetID, currentLevel);

            // Auto-advance
            AdvanceToNextDialogueSet();
        }
        else
        {
            DialogueManager.Instance.RunNegativeDialogue();
        }
    }

    private void AdvanceToNextDialogueSet()
    {
        int currentLevel = LevelManager.Instance.currentLevelIndex;
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Inspector", currentLevel);

        // Find next set in configuration
        foreach (var levelConfig in levelDialogueConfig)
        {
            if (levelConfig.level == currentLevel && levelConfig.dialogueSets.Contains(currentSetID))
            {
                int currentIndex = levelConfig.dialogueSets.IndexOf(currentSetID);
                if (currentIndex < levelConfig.dialogueSets.Count - 1)
                {
                    DialogueStateManager.Instance.SetDialogueSet(
                        "Inspector",
                        levelConfig.dialogueSets[currentIndex + 1],
                        currentLevel
                    );
                }
            }
        }
    }
}
