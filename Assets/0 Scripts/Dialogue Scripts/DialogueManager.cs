using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;


    public List<DialogueSet> dialogueSets;
    public List<CharacterProfile> characterProfiles;
    public List<DialogueChoice> choices;

    public int CurrentLevel;
    public List<DialogueSet> CurrentLevelSets;
    public List<DialogueChoice> CurrentLevelChoices;
    public List<string> playerConditions = new List<string>();

    // UI STUFF
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private GameObject choiceUI;
    public DialogueSet CurrentDialogueSet;
    public Dictionary<string, List<int>> npcFinishedChoices = new Dictionary<string, List<int>>();
    public Dictionary<string, List<int>> npcAskedChoices = new Dictionary<string, List<int>>();

    [SerializeField] JsonParser jsonParser;



    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        gameObject.SetActive(true);

        if (jsonParser == null)
        {
            Debug.LogError("JsonParser instance not found! Make sure it's in the scene.");
            return;
        }
        else
        {
            jsonParser.gameObject.SetActive(true);
            jsonParser.LoadDialogueData("dialogue");
            jsonParser.LoadChoicesData("dialogueChoices");
        }


        // Copy loaded data to this manager
        dialogueSets = jsonParser.dialogueSets;
        characterProfiles = jsonParser.characterProfiles;
        choices = jsonParser.choices;

        CurrentLevel = 1;
        CurrentLevelSets = dialogueSets;
        CurrentLevelChoices = choices;
        FilterDialogueForCurrentLevel();

        Debug.Log($"Available choices: {choices.Count}");
    }
    public void DebugCurrentLevelChoices()
    {
        Debug.Log($"CurrentLevelChoices count: {CurrentLevelChoices?.Count}");
        if (CurrentLevelChoices != null)
        {
            foreach (var choice in CurrentLevelChoices)
            {
                Debug.Log($"Choice {choice.choiceID}: {choice.choiceText}");
            }
        }
    }
    public void FilterDialogueForCurrentLevel()
    {
        CurrentLevel = LevelManager.Instance.currentLevelIndex;
        int minID = CurrentLevel * 100;
        int maxID = minID + 99;

        Debug.Log($"Filtering dialogue for Level {CurrentLevel}: ID range {minID}-{maxID}");

        // Filter dialogue sets for the current level
        CurrentLevelSets = new List<DialogueSet>();
        if (jsonParser.dialogueSets != null)
        {
            foreach (DialogueSet set in jsonParser.dialogueSets)
            {
                bool shouldInclude = (set.setID >= minID && set.setID <= maxID && set.levelIndex == CurrentLevel) || set.levelIndex < 0;
                // Debug.Log($"Set {set.setID}: levelIndex={set.levelIndex}, shouldInclude={shouldInclude}");

                if (shouldInclude)
                {
                    CurrentLevelSets.Add(set);
                    // Debug.Log($"Added dialogue set: {set.setID}");
                }
            }
        }

        // Filter dialogue choices for the current level
        CurrentLevelChoices = new List<DialogueChoice>();
        foreach (DialogueSet set in CurrentLevelSets)
        {
            // Go through each choiceID inside this set
            foreach (int id in set.choices)
            {
                // Look up the DialogueChoice that matches this ID
                DialogueChoice choice = jsonParser.choices.FirstOrDefault(c => c.choiceID == id);

                // If found, add it to CurrentLevelChoices
                if (choice != null && !CurrentLevelChoices.Contains(choice))
                {
                    CurrentLevelChoices.Add(choice);
                    // Debug.Log($"Added choice {choice.choiceID} from set {set.setID}");
                }
                else if (choice == null)
                {
                    Debug.LogWarning($"Choice with ID {id} not found in jsonParser.choices");
                }
                else if (CurrentLevelChoices.Contains(choice))
                {
                    Debug.Log($"Choice {choice.choiceID} already in CurrentLevelChoices");
                }
            }
        }

        // Debug.Log($"Filtered dialogue for Level {CurrentLevel}: {CurrentLevelSets.Count} sets, {CurrentLevelChoices.Count} choices");

        // Debug what's in CurrentLevelChoices
        // Debug.Log("CurrentLevelChoices contains:");
        // foreach (var choice in CurrentLevelChoices)
        // {
        //     Debug.Log($"  Choice {choice.choiceID}: {choice.choiceText}");
        // }
    }


    private void InitializeNPCChoiceState(string npcName)
    {
        // Initialize dictionaries if they're null
        if (npcFinishedChoices == null)
        {
            npcFinishedChoices = new Dictionary<string, List<int>>();
            Debug.Log("Initialized npcFinishedChoices dictionary");
        }

        if (npcAskedChoices == null)
        {
            npcAskedChoices = new Dictionary<string, List<int>>();
            Debug.Log("Initialized npcAskedChoices dictionary");
        }

        // Initialize the NPC's entry if it doesn't exist
        if (!npcFinishedChoices.ContainsKey(npcName))
        {
            npcFinishedChoices[npcName] = new List<int>();
            Debug.Log($"Initialized finished choices for {npcName}");
        }

        if (!npcAskedChoices.ContainsKey(npcName))
        {
            npcAskedChoices[npcName] = new List<int>();
            Debug.Log($"Initialized asked choices for {npcName}");
        }
    }

    public void MarkChoiceAsAsked(string npcName, int choiceID)
    {
        InitializeNPCChoiceState(npcName);

        if (!npcAskedChoices[npcName].Contains(choiceID))
        {
            npcAskedChoices[npcName].Add(choiceID);
            Debug.Log($"Marked choice {choiceID} as asked for {npcName}");
        }
    }

    public void MarkChoiceAsFinished(string npcName, int choiceID)
    {
        InitializeNPCChoiceState(npcName);

        if (!npcFinishedChoices[npcName].Contains(choiceID))
        {
            npcFinishedChoices[npcName].Add(choiceID);
            Debug.Log($"Marked choice {choiceID} as finished for {npcName}");
        }
        else
        {
            Debug.Log($"Choice {choiceID} was already marked as finished for {npcName}");
        }
    }

    public bool IsChoiceAvailableForNPC(string npcName, DialogueChoice choice)
    {
        if (choice == null)
        {
            Debug.LogWarning("Choice is null in IsChoiceAvailableForNPC");
            return false;
        }

        if (string.IsNullOrEmpty(npcName))
        {
            Debug.LogWarning("NPC name is null or empty in IsChoiceAvailableForNPC");
            return false;
        }

        InitializeNPCChoiceState(npcName);

        // Check if choice is completely finished (can't be re-asked)
        if (npcFinishedChoices[npcName].Contains(choice.choiceID))
        {
            Debug.Log($"Choice {choice.choiceID} is finished for {npcName}");
            return false;
        }

        // Check required conditions
        if (choice.requiredConditions != null && choice.requiredConditions.Count > 0)
        {
            foreach (string condition in choice.requiredConditions)
            {
                if (EventManager.Instance != null)
                {
                    Event evt = EventManager.Instance.GetEvent(condition);
                    if (evt == null || !evt.IsCompleted)
                    {
                        Debug.Log($"Choice {choice.choiceID} requires condition {condition} that is not met");
                        return false;
                    }
                }
            }
        }

        Debug.Log($"Choice {choice.choiceID} is available for {npcName}");
        return true;
    }

    public DialogueSet GetDialogueSetByID(int setID)
    {
        return CurrentLevelSets?.Find(set => set.setID == setID);
    }

    public DialogueChoice GetChoiceByID(int choiceID)
    {
        // Debug which list we're checking
        //Debug.Log($"Looking for choice {choiceID}. CurrentLevelChoices count: {CurrentLevelChoices?.Count}, All choices count: {choices?.Count}");

        // First check CurrentLevelChoices
        DialogueChoice choice = CurrentLevelChoices?.Find(c => c.choiceID == choiceID);

        if (choice != null)
        {
            //Debug.Log($"Found choice {choiceID} in CurrentLevelChoices: {choice.choiceText}");
            return choice;
        }

        // If not found, check the full choices list (this might be the issue!)
        choice = choices?.Find(c => c.choiceID == choiceID);

        if (choice != null)
        {
            Debug.LogWarning($"Choice {choiceID} found in full choices list but not in CurrentLevelChoices! This may cause issues.");
            return choice;
        }

        Debug.LogWarning($"Choice with ID {choiceID} not found anywhere!");
        return null;
    }

    public bool CheckConditions(int setID)
    {
        DialogueSet set = GetDialogueSetByID(setID);
        if (set == null) return false;

        // foreach (string condition in set.requiredConditions)
        // {
        //     if (!playerConditions.Contains(condition))
        //     {
        //         return false;
        //     }
        // }
        return true;
    }

    public void RunDialogue()
    {
        Debug.Log("Running dialogue for set ID: " + (CurrentDialogueSet == null ? "None" : CurrentDialogueSet.setID));

        if (CurrentDialogueSet == null)
        {
            Debug.LogWarning("CurrentDialogueSet is null!");
            return;
        }

        int setID = CurrentDialogueSet.setID;

        if (!CheckConditions(setID)) return;

        List<DialogueLine> dialogueLines = new List<DialogueLine>();

        foreach (DialogueLine line in CurrentDialogueSet.lines)
        {
            dialogueLines.Add(line);
        }

        // Use the proper movement control instead of disabling the GameObject
        if (PlayerMovement.Instance != null)
        {
            PlayerMovement.Instance.SetMovementEnabled(false);
            PlayerMovement.Instance.inDialogue = true;
        }

        DialogueData.Instance.gameObject.SetActive(true);
        DialogueData.Instance.LoadSpritesDictionary();
        DialogueUI.Instance.gameObject.SetActive(true);
        DialogueUI.Instance.RunDialogue(dialogueLines);
    }

    public void RunNegativeDialogue()
    {
        CurrentDialogueSet = GetDialogueSetByID(-1);
        if (CurrentDialogueSet != null)
        {
            List<DialogueLine> dialogueLines = new List<DialogueLine>();

            foreach (DialogueLine line in CurrentDialogueSet.lines)
            {
                dialogueLines.Add(line);
            }

            DialogueUI.Instance.gameObject.SetActive(true);
            DialogueUI.Instance.RunDialogue(dialogueLines);
        }
    }


}