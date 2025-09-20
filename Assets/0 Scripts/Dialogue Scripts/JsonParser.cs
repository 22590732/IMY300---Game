using UnityEngine;
using System.Collections.Generic;
using System.IO;

//
// Dialogue Lines, Choices, Sets, and Sprite Profiles
//


[System.Serializable]
public class DialogueLine
{
    public string character;
    public string line;
}

[System.Serializable]
public class DialogueChoice
{
    public int choiceID;
    public string choiceText;
    public int nextSetID;
    public int returnToSetID;
    public List<string> requiredConditions;
    public List<int> attachedConditions;
    public bool allowReasking = true; // New field to control re-asking behavior

    public DialogueChoice()
    {
        choiceID = -1;
        choiceText = "";
        nextSetID = -1;
        returnToSetID = -1;
        requiredConditions = new List<string>();
        attachedConditions = new List<int>();
        allowReasking = true;
    }
}

[System.Serializable]
public class DialogueSet
{
    public int setID;
    public int levelIndex;
    public List<DialogueLine> lines;
    public List<int> choices;
    public List<string> requiredConditions;
    public List<int> attachedConditions;
}

[System.Serializable]
public class CharacterProfile
{
    public string character;
    public Sprite icon;
}

//
//
//




//
// Wrapper classes to handle arrays of DialogueSet and DialogueChoice objects
//

[System.Serializable]
public class DialogueSetWrapper
{
    public List<DialogueSet> dialogueSets;
}

[System.Serializable]
public class DialogueChoiceWrapper
{
    public List<DialogueChoice> choices;
}

//
//
//


[DefaultExecutionOrder(-100)]
public class JsonParser : MonoBehaviour
{
    public List<CharacterProfile> characterProfiles;
    public List<DialogueSet> dialogueSets;
    public List<DialogueChoice> choices;
    // [SerializeField] private TextAsset dialogue;
    // [SerializeField] private TextAsset choicesFile;
    private DialogueSetWrapper dialogueConfig;
    private DialogueChoiceWrapper choicesConfig;

    public static JsonParser Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        gameObject.SetActive(true);
        DontDestroyOnLoad(gameObject);
        // Debug.Log("I am alive");
    }

    public CharacterProfile GetProfileByName(string name)
    {
        return characterProfiles.Find(character => character.character == name);
    }

    public Sprite GetCharacterSprite(string characterName)
    {
        CharacterProfile profile = GetProfileByName(characterName);
        return profile != null ? profile.icon : null;
    }

    public void LoadDialogueData(string filename)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "dialogue.json");

        if (File.Exists(filePath))
        {
            string jsonText = File.ReadAllText(filePath);
            DialogueSetWrapper wrapper = JsonUtility.FromJson<DialogueSetWrapper>(jsonText);

            if (wrapper != null && wrapper.dialogueSets != null)
            {
                dialogueSets = wrapper.dialogueSets;
                // Debug.Log($"Loaded {dialogueSets.Count} dialogue sets from {filename}");
            }
            else
            {
                Debug.LogError($"Failed to parse dialogue sets from {filename}");
                dialogueSets = new List<DialogueSet>();
            }
        }
        else
        {
            Debug.LogError($"Dialogue file not found: {filePath}");
            dialogueSets = new List<DialogueSet>();
        }
    }

    public void LoadChoicesData(string filename)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "dialogueChoices.json");

        if (File.Exists(filePath))
        {
            string jsonText = File.ReadAllText(filePath);
            DialogueChoiceWrapper wrapper = JsonUtility.FromJson<DialogueChoiceWrapper>(jsonText);

            if (wrapper != null && wrapper.choices != null)
            {
                choices = wrapper.choices;
                // Debug.Log($"Loaded {choices.Count} dialogue choices from {filename}");
            }
            else
            {
                Debug.LogError($"Failed to parse dialogue choices from {filename}");
                choices = new List<DialogueChoice>();
            }
        }
        else
        {
            Debug.LogError($"Choices file not found: {filePath}");
            choices = new List<DialogueChoice>();
        }
    }
}
