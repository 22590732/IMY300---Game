using UnityEngine;
using System.Collections.Generic;

public class Kid : MonoBehaviour
{
    private bool playerInRange = false;
    private List<DialogueSet> characterDialogue = new List<DialogueSet>();
    private DialogueSet currentDialogueSet;
    [SerializeField] private List<Vector3> levelSpawnPositions = new List<Vector3>();
    [SerializeField] private GameObject letter;
    private float y1 = 0f;
    private float y2 = 7f;

    // Configuration: Dialogue sets for each level
    [System.Serializable]
    public class LevelDialogue
    {
        public int level;
        public List<int> dialogueSets;
    }

    [SerializeField] private List<LevelDialogue> levelDialogueConfig = new List<LevelDialogue>();

    public static Kid Instance;
    private bool TalkedTo = false;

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
            // DialogueStateManager.Instance.InitializeCharacter("Charlie", 110);
            UpdatePositionForLevel();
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


    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E) && !DialogueUI.Instance.talking)
        {
            DialogueUI.Instance.talking = true;
            SpeakToCharacter();
        }
    }

    void OnMouseDown()
    {
        if (playerInRange && !DialogueUI.Instance.talking)
        {
            DialogueUI.Instance.talking = true;
            SpeakToCharacter();
        }
    }

    private void SpeakToCharacter()
    {
        if (letter != null)
        {
            TalkedTo = true;
            Vector3 startPosition = new Vector3(letter.transform.position.x, y2, letter.transform.position.z);
            Vector3 endPosition = new Vector3(letter.transform.position.x, y1, letter.transform.position.z);
            letter.transform.position = Vector3.Lerp(startPosition, endPosition, Time.deltaTime);
        }

        int currentLevel = LevelManager.Instance.currentLevelIndex;
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Charlie", currentLevel);
        int lastSetID = DialogueStateManager.Instance.GetLastDialogueSet("Charlie", currentLevel);

        //Debug.Log($"[Charlie] Current Set ID: {currentSetID}, Last Set ID: {lastSetID}, Expected: 110");

        // Safety check: If we're getting the wrong set ID, reset it
        //if (currentSetID != 110)
        //{
        //    Debug.LogWarning($"Charlie has wrong set ID: {currentSetID}. Resetting to 110.");
        //    DialogueStateManager.Instance.SetDialogueSet("Charlie", 110, currentLevel);
        //    currentSetID = 110;
        //}

        DialogueManager.Instance.CurrentDialogueSet = DialogueManager.Instance.GetDialogueSetByID(currentSetID);

        // Debug log to check what choices are in the current set
        if (DialogueManager.Instance.CurrentDialogueSet != null)
        {
            Debug.Log($"Charlie's dialogue set {currentSetID} has {DialogueManager.Instance.CurrentDialogueSet.choices.Count} choices");
            foreach (int choiceID in DialogueManager.Instance.CurrentDialogueSet.choices)
            {
                Debug.Log($"Choice ID in set: {choiceID}");
            }
        }

        Debug.Log($"[Charlie] Current Set ID: {currentSetID}, Last Set ID: {lastSetID}");

        // Prevent replay only if it's literally the same as the last one AND it's not a choice set
        if (currentSetID == lastSetID && currentSetID != -1 && !IsChoiceSet(currentSetID))
        {
            Debug.Log("[Charlie] Same dialogue as last time, skipping.");
            DialogueStateManager.Instance.SetDialogueSet("Charlie", -1, currentLevel);
            return; // don't even run dialogue
        }

        DialogueManager.Instance.CurrentDialogueSet = DialogueManager.Instance.GetDialogueSetByID(currentSetID);

        if (DialogueManager.Instance.CheckConditions(currentSetID))
        {
            Debug.Log("[Charlie] Running dialogue set: " + currentSetID);

            // Set the NPC name before running dialogue
            DialogueUI.Instance.lastNPC = "Charlie";

            DialogueManager.Instance.RunDialogue();

            // Remember what was just spoken (important!)
            DialogueStateManager.Instance.SetLastDialogueSet("Charlie", currentSetID, currentLevel);

            // Auto-advance
            AdvanceToNextDialogueSet();
        }
        else
        {
            DialogueManager.Instance.RunNegativeDialogue();
        }
    }

    private bool IsChoiceSet(int setID)
    {
        // Check if this set has choices (indicating it's a choice menu)
        DialogueSet set = DialogueManager.Instance.GetDialogueSetByID(setID);
        return set != null && set.choices != null && set.choices.Count > 0;
    }

    private void AdvanceToNextDialogueSet()
    {
        int currentLevel = LevelManager.Instance.currentLevelIndex;
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Charlie", currentLevel);

        // Find next set in configuration
        foreach (var levelConfig in levelDialogueConfig)
        {
            if (levelConfig.level == currentLevel && levelConfig.dialogueSets.Contains(currentSetID))
            {
                int currentIndex = levelConfig.dialogueSets.IndexOf(currentSetID);
                if (currentIndex < levelConfig.dialogueSets.Count - 1)
                {
                    DialogueStateManager.Instance.SetDialogueSet(
                        "Charlie",
                        levelConfig.dialogueSets[currentIndex + 1],
                        currentLevel
                    );
                }
            }
        }
    }

    void OnMouseOver()
    {
        // move the letter gameobject from position y1 to y2 with a smooth transition
        if (letter != null && !DialogueUI.Instance.talking)
        {
            Vector3 startPosition = new Vector3(letter.transform.position.x, y1, letter.transform.position.z);
            Vector3 endPosition = new Vector3(letter.transform.position.x, y2, letter.transform.position.z);
            letter.transform.position = Vector3.Lerp(startPosition, endPosition, Time.deltaTime);
        }
    }

    void OnMouseExit()
    {
        if (letter != null)
        {
            Vector3 startPosition = new Vector3(letter.transform.position.x, y2, letter.transform.position.z);
            Vector3 endPosition = new Vector3(letter.transform.position.x, y1, letter.transform.position.z);
            letter.transform.position = Vector3.Lerp(startPosition, endPosition, Time.deltaTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            if (letter != null && !DialogueUI.Instance.talking)
            {
                Vector3 startPosition = new Vector3(letter.transform.position.x, y1, letter.transform.position.z);
                Vector3 endPosition = new Vector3(letter.transform.position.x, y2, letter.transform.position.z);
                letter.transform.position = Vector3.Lerp(startPosition, endPosition, Time.deltaTime);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (letter != null && !TalkedTo)
            {
                Vector3 startPosition = new Vector3(letter.transform.position.x, y2, letter.transform.position.z);
                Vector3 endPosition = new Vector3(letter.transform.position.x, y1, letter.transform.position.z);
                letter.transform.position = Vector3.Lerp(startPosition, endPosition, Time.deltaTime);
            }
            else
            {
                TalkedTo = false;
            }
        }
    }
}
