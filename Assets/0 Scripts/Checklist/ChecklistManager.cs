using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ChecklistManager : MonoBehaviour
{

    public List<string> checkList = new List<string>();

    [Header("Checklist UI")]
    [SerializeField] private GameObject ChecklistUI;
    [SerializeField] private GameObject ChecklistParent;
    [SerializeField] private GameObject checkListPrefab;
    public static ChecklistManager Instance;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(this.gameObject);

            InitializeChecklist();
            if (EventManager.Instance != null)
                EventManager.Instance.AddListener(gameObject);

            if (ChecklistUI != null)
                ChecklistUI.SetActive(false);
        }
    }

    public void InitializeChecklist(List<string> objectiveList = null)
    {
        try
        {
            checkList.Clear();
            for (int i = 0; i < 5; i++)
            {
                if (objectiveList != null && objectiveList.Count > i)
                {
                    checkList.Add(objectiveList[i]);
                    // register an event for each objective in the list
                    EventManager.Instance.RegisterEvent(objectiveList[i]);
                }
            }
        ;
        }
        catch (System.Exception ex)
        {
            Debug.LogError("Error initializing checklist: " + ex.Message);
        }

    }

    public void OnEventCompleted(Event completedEvent)
    {
        RemoveChecklistObjective(completedEvent.EventName);
    }

    // Removes the completed event/objective from the checklist
    public void RemoveChecklistObjective(string eventName)
    {
        for (int i = checkList.Count - 1; i >= 0; i--)
        {
            if (!string.IsNullOrEmpty(checkList[i]) && checkList[i] == eventName)
            {
                checkList.RemoveAt(i);
                Debug.Log($"Removed checklist objective: {eventName}");
            }
        }
    }

    public void ToggleChecklistUI()
    {
        if (ChecklistUI != null)
        {
            bool isActive = !ChecklistUI.activeSelf;
            ChecklistUI.SetActive(isActive);
            if (isActive)
            {
                UpdateUI();
            }
        }
    }

    // Update the Checklist UI
    public void UpdateUI()
    {
        Debug.Log("Is Checklist Parent null? " + (ChecklistParent == null));

        if (ChecklistParent == null || checkListPrefab == null) return;

        // Remove all existing children
        foreach (Transform child in ChecklistParent.transform)
        {
            Destroy(child.gameObject);
        }

        // Instantiate a prefab for each checklist item
        List<string> entries = new List<string>();
        foreach (string value in checkList)
        {
            entries.Add(value);
        }

        foreach (string entry in entries)
        {
            GameObject newItem = Instantiate(checkListPrefab, ChecklistParent.transform);
            TextMeshProUGUI textComponent = newItem.GetComponentInChildren<TextMeshProUGUI>();
            if (textComponent != null)
            {
                textComponent.text = entry;
            }
        }
    }
}