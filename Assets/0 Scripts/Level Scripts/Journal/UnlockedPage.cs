using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnlockedPage : MonoBehaviour
{
    [SerializeField] private TMP_Text levelTitleText;
    [SerializeField] private TMP_Text levelNameText;

    private int levelIndex; // 1-based index of this level

    public void SetLevelInfo(string title, string name, int level)
    {
        levelTitleText.text = title;
        levelNameText.text = name;
        levelIndex = level;
    }

    public void AdvanceLevel()
    {
        if (LevelManager.Instance == null || Journal.Instance == null)
        {
            Debug.LogError("LevelManager or Journal instance not found.");
            return;
        }

        // Set the level manager’s current level
        LevelManager.Instance.currentLevelIndex = levelIndex;

        // Update the journal states
        Journal.Instance.UpdateUnlockedLevel(levelIndex);

        Debug.Log($"Level {levelIndex} advanced to Current.");
    }
}
