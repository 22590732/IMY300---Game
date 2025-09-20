using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LockedPage : MonoBehaviour
{
    [SerializeField] private TMP_Text levelTitleText;
    [SerializeField] private TMP_Text levelNameText;

    public void SetLevelInfo(string title, string name)
    {
        levelTitleText.text = title;
        levelNameText.text = name;
    }
}