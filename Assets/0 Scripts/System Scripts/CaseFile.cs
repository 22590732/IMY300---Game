using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CaseFile : MonoBehaviour
{
    [SerializeField] private Image IconImage;
    [SerializeField] private TMP_Text TitleText;
    [SerializeField] private TMP_Text DescriptionText;
    [SerializeField] private TMP_Text LocationText;
    [SerializeField] private TMP_Text ConditionText;

    private string Title;
    private string Description;
    private string Location;
    private string Condition;

    [SerializeField] private GameObject Left;
    [SerializeField] private GameObject Right;

    public ItemData CurrentItem;
    private bool active = false;

    private bool cursorOver = false;

    [SerializeField] private GameObject isEmpty;
    [SerializeField] private GameObject notEmpty;

    void Awake()
    {
        gameObject.SetActive(false);
    }

    void Start()
    {
        // Initialize in Start instead of Awake to ensure LevelManager is ready
        InitializeCaseFile();
    }

    private void InitializeCaseFile()
    {
        // Check if LevelManager exists and has items
        if (LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null)
        {
            if (CurrentItem == null && LevelManager.Instance.PickedUpItems.Count > 0)
            {
                CurrentItem = LevelManager.Instance.PickedUpItems[0];
                UpdateCaseFile();
            }
        }
        else
        {
            Debug.LogWarning("LevelManager or PickedUpItems is not initialized yet.");
        }
    }

    private void UpdateCaseFile()
    {
        if (CurrentItem != null)
        {
            Title = CurrentItem.Title;
            Description = CurrentItem.Description;
            Location = CurrentItem.Location;
            Condition = CurrentItem.Condition;

            if (IconImage != null && CurrentItem.uiVersion != null)
            {
                IconImage.sprite = CurrentItem.uiVersion;
            }
        }
        else
        {
            // Try to get the first item if CurrentItem is null
            if (LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null &&
                LevelManager.Instance.PickedUpItems.Count > 0)
            {
                CurrentItem = LevelManager.Instance.PickedUpItems[0];
                UpdateCaseFile(); // Recursive call with safety
                return;
            }
            else
            {
                // No items available, hide the case file or show empty state
                Debug.Log("No items in PickedUpItems list");

                // Disable all the text fields and icon
                if (IconImage != null) IconImage.sprite = null;
                if (TitleText != null) TitleText.text = "";
                if (DescriptionText != null) DescriptionText.text = "";
                if (LocationText != null) LocationText.text = "";
                if (ConditionText != null) ConditionText.text = "";
                return;
            }
        }

        // Update text fields with null checks
        if (TitleText != null) TitleText.text = Title;
        if (DescriptionText != null) DescriptionText.text = Description;
        if (LocationText != null) LocationText.text = Location;
        if (ConditionText != null) ConditionText.text = Condition;

        CheckLeftAndRight();
    }

    private void CheckLeftAndRight()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.PickedUpItems == null)
        {
            Left.SetActive(false);
            Right.SetActive(false);
            return;
        }

        int currentIndex = LevelManager.Instance.PickedUpItems.IndexOf(CurrentItem);
        bool LeftActive = currentIndex > 0;
        bool RightActive = currentIndex < LevelManager.Instance.PickedUpItems.Count - 1 && currentIndex >= 0;

        if (Left != null) Left.SetActive(LeftActive);
        if (Right != null) Right.SetActive(RightActive);
    }

    public void GoStart()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null &&
            LevelManager.Instance.PickedUpItems.Count > 0)
        {
            CurrentItem = LevelManager.Instance.PickedUpItems[0];
            UpdateCaseFile();
        }
    }

    public void GoLeft()
    {
        Debug.Log("Go left");
        if (CurrentItem != null && LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null)
        {
            int currentIndex = LevelManager.Instance.PickedUpItems.IndexOf(CurrentItem);
            if (currentIndex > 0)
            {
                Sounds.Instance.PlaySFX("PageTurn");
                CurrentItem = LevelManager.Instance.PickedUpItems[currentIndex - 1];
                UpdateCaseFile();
            }
        }
    }

    public void GoRight()
    {
        if (CurrentItem != null && LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null)
        {
            int currentIndex = LevelManager.Instance.PickedUpItems.IndexOf(CurrentItem);
            if (currentIndex < LevelManager.Instance.PickedUpItems.Count - 1 && currentIndex >= 0)
            {
                Sounds.Instance.PlaySFX("PageTurn");
                CurrentItem = LevelManager.Instance.PickedUpItems[currentIndex + 1];
                UpdateCaseFile();
            }
        }
    }

    public void ToggleShow()
    {
        Debug.Log("Toggling Case File");
        active = !active;
        Sounds.Instance.PlaySFX("PageTurn");

        gameObject.SetActive(active);

        if (active)
        {
            PlayerMovement.Instance.enabled = false;

            // Ensure we have the latest data when showing
            if (CursorHandler.Instance != null)
            {
                CursorHandler.Instance.SetCursorToDefault();
            }

            if (LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null &&
                LevelManager.Instance.PickedUpItems.Count == 0)
            {
                isEmpty.SetActive(true);
                notEmpty.SetActive(false);
                return;
            }
            else
            {
                isEmpty.SetActive(false);
                notEmpty.SetActive(true);
            }

            // Refresh the case file with current data
            if (LevelManager.Instance != null && LevelManager.Instance.PickedUpItems != null &&
                LevelManager.Instance.PickedUpItems.Count > 0 && CurrentItem == null)
            {
                CurrentItem = LevelManager.Instance.PickedUpItems[0];
            }

            UpdateCaseFile();
        }
        else
        {
            PlayerMovement.Instance.enabled = true;
        }
    }
}