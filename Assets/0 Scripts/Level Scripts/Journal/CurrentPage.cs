using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class CurrentPage : MonoBehaviour
{
    [SerializeField] private TMP_Text levelTitleText;
    [SerializeField] private TMP_Text levelNameText;

    [Header("Questions")]
    [SerializeField] private TMP_Text question1Text;
    [SerializeField] private ToggleGroup question1ToggleGroup;
    [SerializeField] private TMP_Text question2Text;
    [SerializeField] private ToggleGroup question2ToggleGroup;
    [SerializeField] private TMP_Text question3Text;
    [SerializeField] private ToggleGroup question3ToggleGroup;

    private Dictionary<int, int> selectedAnswers = new Dictionary<int, int>();

    // Stores the correct answer index for each question
    private Dictionary<int, int> correctAnswers = new Dictionary<int, int>();

    void Start()
    {
        SetupToggleGroup(question1ToggleGroup, 1);
        SetupToggleGroup(question2ToggleGroup, 2);
        SetupToggleGroup(question3ToggleGroup, 3);
    }

    private void SetupToggleGroup(ToggleGroup toggleGroup, int questionNumber)
    {
        if (toggleGroup != null)
        {
            Toggle[] toggles = toggleGroup.GetComponentsInChildren<Toggle>();
            for (int i = 0; i < toggles.Length; i++)
            {
                int index = i;
                toggles[i].onValueChanged.AddListener((isOn) =>
                {
                    if (isOn) OnAnswerSelected(questionNumber, index);
                });
            }
        }
    }

    public void SetLevelInfo(string title, string name)
    {
        levelTitleText.text = title;
        levelNameText.text = name;
    }

    /// <summary>
    /// Sets questions, answer options, and correct answers
    /// </summary>
    public void SetQuestions(string q1, string[] a1, int correct1,
                             string q2, string[] a2, int correct2,
                             string q3, string[] a3, int correct3)
    {
        if (question1Text != null) question1Text.text = q1;
        if (question1ToggleGroup != null) SetToggleOptions(question1ToggleGroup, a1);
        correctAnswers[1] = correct1;

        if (question2Text != null) question2Text.text = q2;
        if (question2ToggleGroup != null) SetToggleOptions(question2ToggleGroup, a2);
        correctAnswers[2] = correct2;

        if (question3Text != null) question3Text.text = q3;
        if (question3ToggleGroup != null) SetToggleOptions(question3ToggleGroup, a3);
        correctAnswers[3] = correct3;
    }

    private void SetToggleOptions(ToggleGroup toggleGroup, string[] options)
    {
        if (toggleGroup != null)
        {
            Toggle[] toggles = toggleGroup.GetComponentsInChildren<Toggle>();
            if (toggles != null && toggles.Length > 0)
            {
                for (int i = 0; i < Mathf.Min(toggles.Length, options.Length); i++)
                {
                    // Try TMP_Text first
                    TMP_Text optionTMPText = toggles[i].GetComponentInChildren<TMP_Text>();
                    if (optionTMPText != null)
                    {
                        optionTMPText.text = options[i];
                    }
                    else
                    {
                        // Fallback to legacy Text
                        Text optionText = toggles[i].GetComponentInChildren<Text>();
                        if (optionText != null)
                            optionText.text = options[i];
                        else
                            Debug.LogWarning($"No TMP_Text or Text found for toggle {i} in group {toggleGroup.name}");
                    }
                }
                // Allow all toggles to be off
                toggleGroup.allowSwitchOff = true;
                foreach (var toggle in toggles)
                    toggle.isOn = false;
            }
        }
    }

    private void OnAnswerSelected(int questionNumber, int answerIndex)
    {
        selectedAnswers[questionNumber] = answerIndex;
        Debug.Log($"Question {questionNumber} answered with option {answerIndex}");
    }

    public bool AreAllQuestionsAnswered()
    {
        return selectedAnswers.ContainsKey(1) &&
               selectedAnswers.ContainsKey(2) &&
               selectedAnswers.ContainsKey(3);
    }

    /// <summary>
    /// Checks if all selected answers match the correct ones.
    /// </summary>
    public bool AreAnswersCorrect()
    {
        if (!AreAllQuestionsAnswered()) return false;

        return selectedAnswers[1] == correctAnswers[1] &&
               selectedAnswers[2] == correctAnswers[2] &&
               selectedAnswers[3] == correctAnswers[3];
    }

    public Dictionary<int, int> GetSelectedAnswers()
    {
        return new Dictionary<int, int>(selectedAnswers);
    }

    public void Confirm()
    {
        Journal.Instance.ConfirmLevel();
    }
}