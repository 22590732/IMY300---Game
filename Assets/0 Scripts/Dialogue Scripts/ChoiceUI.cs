using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class ChoiceUI : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] TMPro.TextMeshProUGUI choiceText;
    [SerializeField] Image backgroundImage;
    [SerializeField] Button choiceButton;

    public int nextSetID;
    public List<int> attachingConditions;

    // Reference to the actual DialogueChoice this UI represents
    public DialogueChoice associatedChoice;
    public string associatedNPC;

    private Color normalTextColor = Color.white;
    private Color askedTextColor = new Color(0.7f, 0.7f, 0.7f, 1f); // Darker gray for asked questions

    private Color normalBackgroundColor = new Color(1f, 1f, 1f, 1f); // Very transparent white
    private Color askedBackgroundColor = new Color(0.6235f, 0.5020f, 0.5020f, 1f); // Darker background for asked questions
    private Color disabledBackgroundColor = new Color(0.1f, 0.1f, 0.1f, 0.1f); // Even darker for finished questions

    public void UpdateVisualState(string npcName)
    {
        if (choiceText == null || backgroundImage == null || choiceButton == null)
        {
            // Try to find components if they're null
            choiceText = GetComponentInChildren<TextMeshProUGUI>();
            backgroundImage = GetComponent<Image>();
            choiceButton = GetComponent<Button>();

            if (choiceText == null || backgroundImage == null || choiceButton == null)
            {
                Debug.LogWarning("ChoiceUI components not found!");
                return;
            }
        }

        if (associatedChoice != null)
        {
            // Check if DialogueManager exists and has the lists initialized
            if (DialogueManager.Instance == null)
            {
                Debug.LogWarning("DialogueManager.Instance is null!");
                return;
            }

            // Use the new NPC-specific methods
            bool isFinished = DialogueManager.Instance.npcFinishedChoices.ContainsKey(npcName) &&
                             DialogueManager.Instance.npcFinishedChoices[npcName].Contains(associatedChoice.choiceID);

            bool isAsked = DialogueManager.Instance.npcAskedChoices.ContainsKey(npcName) &&
                          DialogueManager.Instance.npcAskedChoices[npcName].Contains(associatedChoice.choiceID);

            if (isFinished)
            {
                // Finished choice - dark and disabled
                choiceText.color = askedTextColor;
                backgroundImage.color = disabledBackgroundColor;
                choiceButton.interactable = false;
                Debug.Log($"VISUAL: Choice {associatedChoice.choiceID} is finished and disabled for {npcName}");
            }
            else if (isAsked)
            {
                // Asked but can be re-asked - darker but still interactive
                choiceText.color = askedTextColor;
                backgroundImage.color = askedBackgroundColor;
                choiceButton.interactable = true;
                Debug.Log($"VISUAL: Choice {associatedChoice.choiceID} is asked but can be re-asked for {npcName}");
            }
            else
            {
                // New choice - normal appearance
                choiceText.color = normalTextColor;
                backgroundImage.color = normalBackgroundColor;
                choiceButton.interactable = true;
                Debug.Log($"VISUAL: Choice {associatedChoice.choiceID} is new for {npcName}");
            }
        }
    }

    public void SelectThisOption()
    {
        Debug.Log("Selecting this option: " + choiceText.text);

        // Safety check for null references
        if (DialogueManager.Instance == null)
        {
            Debug.LogError("DialogueManager.Instance is null!");
            return;
        }

        if (DialogueUI.Instance == null)
        {
            Debug.LogError("DialogueUI.Instance is null!");
            return;
        }

        // Try to get NPC name from various sources if not set
        if (string.IsNullOrEmpty(associatedNPC))
        {
            if (Choices.Instance != null && !string.IsNullOrEmpty(Choices.Instance.CurrentNPC))
            {
                associatedNPC = Choices.Instance.CurrentNPC;
            }
            else if (DialogueUI.Instance != null && !string.IsNullOrEmpty(DialogueUI.Instance.lastNPC))
            {
                associatedNPC = DialogueUI.Instance.lastNPC;
            }
            else
            {
                Debug.LogError("Associated NPC is not set and cannot be determined!");
                return;
            }

            Debug.LogWarning($"Associated NPC was not set, determined to be: {associatedNPC}");
        }

        // Check if this is the "End Dialogue" choice
        if (choiceText.text == "End Dialogue" || associatedChoice.choiceID == -1)
        {
            EndDialogue();
            return;
        }

        // Use the associatedChoice directly instead of searching
        if (associatedChoice != null)
        {
            // Mark this choice as asked for this specific NPC
            DialogueManager.Instance.MarkChoiceAsAsked(associatedNPC, associatedChoice.choiceID);

            // Only mark as finished if it's not allowed to be re-asked
            if (!associatedChoice.allowReasking)
            {
                DialogueManager.Instance.MarkChoiceAsFinished(associatedNPC, associatedChoice.choiceID);
            }

            // Add attached conditions (only add once, even if re-asked)
            foreach (int condition in associatedChoice.attachedConditions)
            {
                // Only add the condition if it's not the same as the choice ID
                if (condition != associatedChoice.choiceID &&
                    !DialogueManager.Instance.npcFinishedChoices[associatedNPC].Contains(condition))
                {
                    DialogueManager.Instance.npcFinishedChoices[associatedNPC].Add(condition);
                    Debug.Log($"Added attached condition {condition} to finished choices for {associatedNPC}");
                }
                else if (condition == associatedChoice.choiceID)
                {
                    Debug.LogWarning($"Skipping attached condition {condition} because it matches choice ID");
                }
            }

            DialogueUI.Instance.lastChoiceID = associatedChoice.choiceID;
            DialogueUI.Instance.lastNPC = associatedNPC;

            Choices.Instance.gameObject.SetActive(false);
            DialogueUI.Instance.gameObject.SetActive(true);

            // Handle the choice flow properly
            HandleChoiceSelection(associatedChoice);

            // Update visual state after selection
            UpdateVisualState(associatedNPC);
        }
        else
        {
            Debug.LogError("Associated choice is null for: " + choiceText.text);
            EndDialogue();
        }
    }

    void Start()
    {
        // Find components if they weren't assigned in the inspector
        if (choiceText == null)
            choiceText = GetComponentInChildren<TextMeshProUGUI>();

        if (backgroundImage == null)
            backgroundImage = GetComponent<Image>();

        if (choiceButton == null)
            choiceButton = GetComponent<Button>();

        // We'll update visual state when the NPC is set, not in Start
    }

    public void SetChoiceText(string text)
    {
        if (choiceText != null)
        {
            choiceText.text = text;
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SelectThisOption();
    }

    private void HandleChoiceSelection(DialogueChoice choice)
    {
        Debug.Log($"Handling choice: {choice.choiceID}, nextSetID: {choice.nextSetID}, returnToSetID: {choice.returnToSetID}");

        // Store the return set ID and NPC before proceeding
        int returnSetID = choice.returnToSetID;
        string npcName = associatedNPC;

        // Check if we have a valid nextSetID to proceed to dialogue
        if (choice.nextSetID > 0)
        {
            DialogueSet nextSet = DialogueManager.Instance.GetDialogueSetByID(choice.nextSetID);
            if (nextSet != null)
            {
                Debug.Log($"Proceeding to next dialogue set: {choice.nextSetID}");
                DialogueManager.Instance.CurrentDialogueSet = nextSet;

                // Store the return information for later use
                DialogueUI.Instance.lastChoiceID = choice.choiceID;
                DialogueUI.Instance.lastNPC = npcName;
                DialogueUI.Instance.lastReturnSetID = returnSetID;

                DialogueManager.Instance.RunDialogue();
                return;
            }
        }

        // If no valid nextSetID, return to the choice menu
        ReturnToChoiceMenu(npcName, returnSetID);
    }

    private void ReturnToChoiceMenu(string npcName, int returnSetID)
    {
        if (returnSetID > 0)
        {
            DialogueSet returnSet = DialogueManager.Instance.GetDialogueSetByID(returnSetID);
            if (returnSet != null && returnSet.choices.Count > 0)
            {
                Debug.Log($"Returning to choice menu: {returnSetID}");

                // Show choices again
                List<DialogueChoice> availableChoices = new List<DialogueChoice>();
                foreach (int choiceID in returnSet.choices)
                {
                    DialogueChoice availableChoice = DialogueManager.Instance.GetChoiceByID(choiceID);
                    if (availableChoice != null && DialogueManager.Instance.IsChoiceAvailableForNPC(npcName, availableChoice))
                    {
                        availableChoices.Add(availableChoice);
                    }
                }

                if (availableChoices.Count > 0)
                {
                    Choices.Instance.gameObject.SetActive(true);
                    Choices.Instance.SetChoices(npcName, availableChoices);
                    return;
                }
            }
        }

        // If no return set or choices available, end dialogue
        EndDialogue();
    }

    private void ReturnToParentSet(DialogueChoice choice)
    {
        DialogueSet returnSet = DialogueManager.Instance.GetDialogueSetByID(choice.returnToSetID);
        if (returnSet != null)
        {
            DialogueManager.Instance.CurrentDialogueSet = returnSet;

            // Show choices again for the return set (including asked ones)
            List<DialogueChoice> availableChoices = new List<DialogueChoice>();
            foreach (int choiceID in returnSet.choices)
            {
                DialogueChoice availableChoice = DialogueManager.Instance.GetChoiceByID(choiceID);

                // Allow re-asking of questions (show all available choices)
                if (availableChoice != null && DialogueManager.Instance.IsChoiceAvailableForNPC(associatedNPC, availableChoice))
                {
                    availableChoices.Add(availableChoice);
                }
            }

            if (availableChoices.Count > 0)
            {
                Choices.Instance.gameObject.SetActive(true);
                Choices.Instance.SetChoices(associatedNPC, availableChoices);
            }
            else
            {
                Debug.Log("No available choices in return set, ending dialogue");
                EndDialogue();
            }
        }
        else
        {
            Debug.LogWarning($"Return set {choice.returnToSetID} not found!");
            EndDialogue();
        }
    }

    private void ReturnToCurrentSet()
    {
        // Return to the current dialogue set to allow re-asking
        if (DialogueManager.Instance.CurrentDialogueSet != null)
        {
            List<DialogueChoice> availableChoices = new List<DialogueChoice>();
            foreach (int choiceID in DialogueManager.Instance.CurrentDialogueSet.choices)
            {
                DialogueChoice availableChoice = DialogueManager.Instance.GetChoiceByID(choiceID);

                // Allow re-asking of questions
                // Use the new NPC-specific method
                if (availableChoice != null && DialogueManager.Instance.IsChoiceAvailableForNPC(associatedNPC, availableChoice))
                {
                    availableChoices.Add(availableChoice);
                }
            }

            if (availableChoices.Count > 0)
            {
                Choices.Instance.gameObject.SetActive(true);
                // Use the new method with NPC name parameter
                Choices.Instance.SetChoices(associatedNPC, availableChoices);
            }
            else
            {
                EndDialogue();
            }
        }
        else
        {
            EndDialogue();
        }
    }

    private void EndDialogue()
    {
        Choices.Instance.gameObject.SetActive(false);
        DialogueUI.Instance.gameObject.SetActive(false);

        // Re-enable player movement
        if (PlayerMovement.Instance != null)
        {
            PlayerMovement.Instance.SetMovementEnabled(true);
            PlayerMovement.Instance.inDialogue = false;
        }

        Debug.Log("Dialogue ended");
    }
}