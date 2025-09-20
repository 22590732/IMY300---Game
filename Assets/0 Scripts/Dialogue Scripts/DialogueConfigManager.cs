// DialogueConfig.cs
using System.Collections.Generic;
using UnityEngine;
using System.IO;

[System.Serializable]
public class DialogueConfig
{
    public List<CharacterDialogueConfig> characterConfigs;
}

[System.Serializable]
public class CharacterDialogueConfig
{
    public string characterName;
    public List<LevelDialogueConfig> levelDialogue;
}

[System.Serializable]
public class LevelDialogueConfig
{
    public int level;
    public int defaultSetID;
    public List<EventDialogueTrigger> eventTriggers;
}

[System.Serializable]
public class EventDialogueTrigger
{
    public string eventName;
    public int targetSetID;
    public bool triggerOnce = true;
}

public class DialogueConfigManager : MonoBehaviour
{
    public static DialogueConfigManager Instance;
    // public TextAsset configFile;
    private DialogueConfig config;

    void Awake()
    {

        Instance = this;

        LoadConfig();
        InitializeFromConfig();
    }

    void LoadConfig()
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, "characterConfigs.json");

        if (File.Exists(filePath))
        {
            string jsonText = File.ReadAllText(filePath);
            config = JsonUtility.FromJson<DialogueConfig>(jsonText);
        }
        else
        {
            Debug.LogError($"Dialogue config file not found at {filePath}");
            config = new DialogueConfig { characterConfigs = new System.Collections.Generic.List<CharacterDialogueConfig>() };
        }

        if (config == null || config.characterConfigs == null)
        {
            Debug.LogError("Failed to load or parse DialogueConfig from characterConfigs.json");
            config = new DialogueConfig { characterConfigs = new System.Collections.Generic.List<CharacterDialogueConfig>() };
        }
    }

    void InitializeFromConfig()
    {
        if (DialogueStateManager.Instance == null)
        {
            Debug.LogError("DialogueStateManager.Instance is null. Cannot initialize characters!");
            return;
        }

        if (config?.characterConfigs == null)
        {
            Debug.LogError("DialogueConfig loaded null or empty");
            return;
        }

        foreach (var charConfig in config.characterConfigs)
        {
            if (charConfig.levelDialogue == null)
            {
                Debug.LogWarning($"Character {charConfig.characterName} has no levelDialogue!");
                continue;
            }

            foreach (var levelConfig in charConfig.levelDialogue)
            {
                // Debug.Log($"Initializing {charConfig.characterName} for level {levelConfig.level}, defaultSetID {levelConfig.defaultSetID}");
                DialogueStateManager.Instance.InitializeCharacter(
                    charConfig.characterName,
                    levelConfig.defaultSetID,
                    levelConfig.level
                );
            }
        }
    }
}