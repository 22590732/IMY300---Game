using UnityEngine;
using System.Collections.Generic;

public class Receptionist : MonoBehaviour
{
    private bool playerInRange = false;
    private List<DialogueSet> characterDialogue = new List<DialogueSet>();
    private DialogueSet currentDialogueSet;
    [SerializeField] private List<Vector3> levelSpawnPositions = new List<Vector3>();
    [SerializeField] private GameObject letter;
    private float y1 = 2f;
    private float y2 = 9f;

    // Configuration: Dialogue sets for each level
    [System.Serializable]
    public class LevelDialogue
    {
        public int level;
        public List<int> dialogueSets;
    }

    [SerializeField] private List<LevelDialogue> levelDialogueConfig = new List<LevelDialogue>();

    public static Receptionist Instance;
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
            // DialogueStateManager.Instance.InitializeCharacter("Elizabeth", 101);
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
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Elizabeth", currentLevel);
        int lastSetID = DialogueStateManager.Instance.GetLastDialogueSet("Elizabeth", currentLevel);

        // Prevent replay of same dialogue
        if (currentSetID == lastSetID)
        {
            DialogueStateManager.Instance.SetDialogueSet("Elizabeth", -1, currentLevel);
            currentSetID = -1;
        }

        DialogueManager.Instance.CurrentDialogueSet =
            DialogueManager.Instance.GetDialogueSetByID(currentSetID);

        if (DialogueManager.Instance.CheckConditions(currentSetID))
        {
            DialogueManager.Instance.RunDialogue();

            // Remember what was just spoken
            DialogueStateManager.Instance.SetLastDialogueSet("Elizabeth", currentSetID, currentLevel);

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
        int currentSetID = DialogueStateManager.Instance.GetCurrentDialogueSet("Elizabeth", currentLevel);

        // Find next set in configuration
        foreach (var levelConfig in levelDialogueConfig)
        {
            if (levelConfig.level == currentLevel && levelConfig.dialogueSets.Contains(currentSetID))
            {
                int currentIndex = levelConfig.dialogueSets.IndexOf(currentSetID);
                if (currentIndex < levelConfig.dialogueSets.Count - 1)
                {
                    DialogueStateManager.Instance.SetDialogueSet(
                        "Lillian",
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
        if (letter != null)
        {
            // Debug.Log("Moving");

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
                // Debug.Log("Moving");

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
