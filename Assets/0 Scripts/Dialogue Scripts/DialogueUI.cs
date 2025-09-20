using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using System.Linq;
public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [SerializeField] Image characterImage;
    [SerializeField] TMPro.TextMeshProUGUI characterNameText;
    [SerializeField] TMPro.TextMeshProUGUI dialogueText;

    bool isTyping = false;
    float typingSpeed = 0.03f;
    bool skip = false;
    public int lastChoiceID = -1;
    public string lastNPC;
    public int lastReturnSetID = -1;

    private string currentLineText;
    public bool talking = false;

    private void Awake()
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

    public Queue<DialogueLine> dialogueLines = new Queue<DialogueLine>();

    private void StartDialogue()
    {
        if (dialogueLines.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueLine currentLine = dialogueLines.Dequeue();
        Debug.Log("Current Character name: " + currentLine.character);
        characterImage.sprite = DialogueData.Instance.characterIcons[currentLine.character];

        ChangeImage(currentLine.character);

        characterNameText.text = currentLine.character;

        StopAllCoroutines();
        currentLineText = currentLine.line;
        StartCoroutine(TypeSentence(currentLineText));
    }

    void ChangeImage(string name)
    {
        switch (name)
        {
            case "Player":
                {
                    // width = 710, height = 1617, scale = 0.4, 0.4, -0.4, pos = -759, -105, 0
                    characterImage.rectTransform.sizeDelta = new Vector2(710, 1617);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -105, 0);
                    break;
                }
            case "Inspector":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(710, 1617);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -105, 0);
                    break;
                }
            case "Lillian":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(1165.513f, 1554f);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -115, 0);
                    break;
                }
            case "Elizabeth":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(1165.513f, 1554f);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -115, 0);
                    break;
                }
            case "Charlie":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(1165.513f, 1554f);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -182, 0);
                    break;
                }
            case "Reverend":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(1165.513f, 1554f);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-759, -167, 0);
                    break;
                }
            case "Mr. White":
                {
                    characterImage.rectTransform.sizeDelta = new Vector2(1040.318f, 1387.075f);
                    characterImage.rectTransform.localScale = new Vector3(0.4f, 0.4f, 0.4f);
                    characterImage.rectTransform.localPosition = new Vector3(-779, -161.54f, 0);
                    break;
                }
            default:
                Debug.LogWarning($"No specific checks for character: {name}");
                break;
        }
    }

    IEnumerator TypeSentence(string currentLine)
    {
        skip = false;
        isTyping = true;
        dialogueText.text = "";
        foreach (char letter in currentLine.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }
        isTyping = false;
    }

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            if (isTyping)
            {
                Debug.Log("Skipping typing animation");
                StopAllCoroutines();
                dialogueText.text = currentLineText;
                isTyping = false;
            }
            else
            {
                skip = true;
            }
        }

        if (skip)
        {
            Debug.Log("Starting a new line");
            StartDialogue();
        }
    }

    public void EndDialogue()
    {
        StartCoroutine(WaitForTypingAndEnd());
    }

    public void ResetDialogueState()
    {
        dialogueLines.Clear();
    }

    public void CompletelyResetDialogueState()
    {
        lastChoiceID = -1;
        lastNPC = null;
        lastReturnSetID = -1;
        dialogueLines.Clear();
    }

    public void RunDialogue(List<DialogueLine> lines)
    {
        // Don't reset dialogue state here - preserve choice context
        // Only clear dialogue lines
        dialogueLines.Clear();

        // Try to determine the NPC name from the dialogue lines if not already set
        if (lines != null && lines.Count > 0 && string.IsNullOrEmpty(lastNPC))
        {
            foreach (var line in lines)
            {
                if (!string.IsNullOrEmpty(line.character) && line.character != "Player")
                {
                    lastNPC = line.character;
                    Debug.Log($"Set lastNPC to {lastNPC} from dialogue lines");
                    break;
                }
            }
        }

        foreach (var line in lines)
        {
            dialogueLines.Enqueue(line);
        }
        StartDialogue();
    }

    private IEnumerator WaitForTypingAndEnd()
    {
        while (isTyping)
            yield return null;

        isTyping = false;
        skip = false;

        Debug.Log($"WaitForTypingAndEnd: lastChoiceID={lastChoiceID}, lastNPC={lastNPC}, CurrentDialogueSet={(DialogueManager.Instance.CurrentDialogueSet != null ? DialogueManager.Instance.CurrentDialogueSet.setID.ToString() : "null")}");

        // Check if we should return to a choice menu after completing dialogue from a choice
        if (lastChoiceID != -1 && !string.IsNullOrEmpty(lastNPC))
        {
            DialogueChoice lastChoice = DialogueManager.Instance.GetChoiceByID(lastChoiceID);
            if (lastChoice != null && lastChoice.returnToSetID > 0)
            {
                DialogueSet returnSet = DialogueManager.Instance.GetDialogueSetByID(lastChoice.returnToSetID);
                Debug.Log($"Returning to choice set: {lastChoice.returnToSetID}, found: {returnSet != null}");

                if (returnSet != null && returnSet.choices.Count > 0)
                {
                    Debug.Log($"Return set has {returnSet.choices.Count} choices: {string.Join(", ", returnSet.choices)}");

                    // Set the current dialogue set to the return set
                    DialogueManager.Instance.CurrentDialogueSet = returnSet;

                    // Get all available choices for this return set
                    List<DialogueChoice> availableChoices = new List<DialogueChoice>();
                    foreach (int choiceID in returnSet.choices)
                    {
                        DialogueChoice choice = DialogueManager.Instance.GetChoiceByID(choiceID);
                        bool isAvailable = choice != null && DialogueManager.Instance.IsChoiceAvailableForNPC(lastNPC, choice);
                        Debug.Log($"Choice {choiceID}: available={isAvailable}, text={(choice != null ? choice.choiceText : "null")}");

                        if (isAvailable)
                        {
                            availableChoices.Add(choice);
                        }
                    }

                    if (availableChoices.Count > 0)
                    {
                        // Clear the lastChoiceID to prevent infinite loops
                        int tempChoiceID = lastChoiceID;
                        string tempNPC = lastNPC;
                        lastChoiceID = -1;

                        Debug.Log($"Showing {availableChoices.Count} choices for {tempNPC}");
                        Choices.Instance.SetChoices(tempNPC, availableChoices);
                        yield break; // Exit here - we're showing the choice menu
                    }
                    else
                    {
                        Debug.Log("No available choices in return set");
                    }
                }
            }
        }

        // If we have a current dialogue set with choices (initial choice menu), show them
        if (DialogueManager.Instance.CurrentDialogueSet != null &&
            DialogueManager.Instance.CurrentDialogueSet.choices.Count > 0)
        {
            Debug.Log($"Current dialogue set {DialogueManager.Instance.CurrentDialogueSet.setID} has choices: {string.Join(", ", DialogueManager.Instance.CurrentDialogueSet.choices)}");

            List<DialogueChoice> currentChoices = new List<DialogueChoice>();
            foreach (int choiceID in DialogueManager.Instance.CurrentDialogueSet.choices)
            {
                DialogueChoice choice = DialogueManager.Instance.GetChoiceByID(choiceID);
                if (choice != null)
                {
                    bool isAvailable = DialogueManager.Instance.IsChoiceAvailableForNPC(lastNPC, choice);
                    Debug.Log($"Processing choice {choiceID}: '{choice.choiceText}', available={isAvailable}");

                    if (isAvailable)
                    {
                        currentChoices.Add(choice);
                        Debug.Log($"Adding choice {choiceID} for {lastNPC}");
                    }
                    else
                    {
                        Debug.Log($"Skipping choice {choiceID} for {lastNPC} - not available");
                    }
                }
                else
                {
                    Debug.LogWarning($"Choice {choiceID} not found!");
                }
            }

            Debug.Log($"About to set choices for {lastNPC}. Choices count: {currentChoices.Count}");
            foreach (var choice in currentChoices)
            {
                Debug.Log($"Choice to display: {choice.choiceID} - {choice.choiceText}");
            }

            if (currentChoices.Count > 0)
            {
                Choices.Instance.SetChoices(lastNPC, currentChoices);
                yield break;
            }
        }

        // If no choices available at all, end completely
        Debug.Log("No choices available - ending dialogue completely");
        talking = false;
        CompletelyResetDialogueState(); // Use complete reset when truly ending
        gameObject.SetActive(false);

        // Re-enable player movement
        if (PlayerMovement.Instance != null)
        {
            PlayerMovement.Instance.SetMovementEnabled(true);
            PlayerMovement.Instance.inDialogue = false;
        }
    }

}
