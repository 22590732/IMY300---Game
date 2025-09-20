using UnityEngine;
using UnityEngine.UI;

public class Answer : MonoBehaviour
{
    public string answerText;
    public bool ticked;
    public int levelID;
    public int answerID;
    public bool correct;

    [SerializeField] private Image Tick;
    [SerializeField] private Sprite tickedSprite;
    [SerializeField] private Sprite untickedSprite;
    [SerializeField] private TMPro.TMP_Text answerTMP;

    public void SetAnswer(string answer, int levelID, int answerID, bool correct)
    {
        this.answerText = answer;
        this.levelID = levelID;
        this.answerID = answerID;
        this.correct = correct;

        answerTMP.text = answerText;
    }

    void OnMouseDown()
    {
        correct = !correct;

        UpdateTick();
    }

    void UpdateTick()
    {
        Tick.sprite = correct ? tickedSprite : untickedSprite;
    }
}
