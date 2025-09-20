using UnityEngine;
using System.Collections.Generic;

public class Choices : MonoBehaviour
{
    public static Choices Instance;
    [SerializeField] GameObject choicePrefab;
    [SerializeField] Transform choicesContainer;

    private List<ChoiceUI> activeChoices = new List<ChoiceUI>();
    bool active = false;
    public string CurrentNPC { get; private set; }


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
            DontDestroyOnLoad(gameObject);
            gameObject.SetActive(false);
        }
    }

    // In Choices.cs, update the SetChoices method:

    public void SetChoices(string npcName, List<DialogueChoice> choices)
    {
        // Clear previous choices
        foreach (var choice in activeChoices)
        {
            Destroy(choice.gameObject);
        }
        activeChoices.Clear();

        // Store the current NPC name for later reference
        CurrentNPC = npcName;

        Debug.Log($"Setting choices for {npcName}. Total choices passed: {choices.Count}");

        // Create new choice buttons for ALL available choices (including asked ones)
        foreach (var choice in choices)
        {
            Debug.Log($"Processing choice {choice.choiceID}: {choice.choiceText}");

            // Only check if the choice is available for this NPC
            if (DialogueManager.Instance.IsChoiceAvailableForNPC(npcName, choice))
            {
                ChoiceUI choiceUI = Instantiate(choicePrefab, choicesContainer).GetComponent<ChoiceUI>();
                choiceUI.SetChoiceText(choice.choiceText);
                choiceUI.nextSetID = choice.nextSetID;
                choiceUI.attachingConditions = choice.attachedConditions;
                choiceUI.associatedChoice = choice;
                choiceUI.associatedNPC = npcName; // Set the NPC reference
                activeChoices.Add(choiceUI);

                // Update visual state immediately after creation
                choiceUI.UpdateVisualState(npcName);

                Debug.Log($"Added choice for {npcName}: {choice.choiceText} (ID: {choice.choiceID})");
            }
            else
            {
                Debug.Log($"Skipping choice {choice.choiceID} for {npcName} - not available");
            }
        }

        if (activeChoices.Count > 0)
        {
            gameObject.SetActive(true);
            DialogueUI.Instance.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log($"No available choices for {npcName}, ending dialogue");
            DialogueUI.Instance.EndDialogue();
        }
    }
}