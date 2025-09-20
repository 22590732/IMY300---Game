using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Item : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public int sceneToSpawnIn;
    public Vector2 spawnLocation;
    public List<string> attachedConditions = new List<string>();
    public int levelIndex = 1;

    public string Title;
    public string Description;
    public string Location;
    public string Condition;
    public Sprite uiVersion;

    private bool cursorOver = false;
    private bool shouldBeActive = false;

    void Awake()
    {
        // Check if this item should be active based on current level
        shouldBeActive = CheckIfShouldBeActive();

        if (!shouldBeActive)
        {
            gameObject.SetActive(false);
            return;
        }

        // Check if this item has already been picked up
        if (LevelManager.Instance != null && HasBeenPickedUp())
        {
            Destroy(gameObject);
            return;
        }

        Level level = LevelManager.Instance.levels.Find(l => l.levelIndex == levelIndex);
        if (level != null)
        {
            level.items.Add(new ItemData
            {
                Title = Title,
                Description = Description,
                Location = Location,
                Condition = Condition,
                sceneVersion = spriteRenderer.sprite,
                uiVersion = uiVersion,
                attachedConditions = new List<string>(attachedConditions),
                levelIndex = levelIndex,
                sceneToSpawnIn = sceneToSpawnIn,
                spawnLocation = spawnLocation
            });
        }

        PolygonCollider2D poly = gameObject.GetComponent<PolygonCollider2D>();
        if (poly == null)
            poly = gameObject.AddComponent<PolygonCollider2D>();
    }

    private bool CheckIfShouldBeActive()
    {
        if (LevelManager.Instance == null)
            return false;

        // Item should be active if it belongs to the current level
        return levelIndex == LevelManager.Instance.currentLevelIndex;
    }

    private bool HasBeenPickedUp()
    {
        if (LevelManager.Instance == null || LevelManager.Instance.PickedUpItems == null)
            return false;

        // Check if this exact item has already been picked up
        return LevelManager.Instance.PickedUpItems.Exists(item =>
            item.Title == Title &&
            item.levelIndex == levelIndex &&
            item.sceneToSpawnIn == sceneToSpawnIn);
    }

    public void Initialize(Sprite sprite, Vector2 location, int sceneIndex)
    {
        spriteRenderer.sprite = sprite;
        transform.position = location;
        sceneToSpawnIn = sceneIndex;
    }

    void Update()
    {
        if (!shouldBeActive) return;

        if (cursorOver && Input.GetKeyDown(KeyCode.E))
        {
            OnItemClicked();
        }
    }

    void OnMouseEnter()
    {
        if (!shouldBeActive) return;

        cursorOver = true;
        Debug.Log("Cursor entered item: " + Title);
        CursorHandler.Instance.SetCursorToCaseFile();
    }

    void OnMouseExit()
    {
        if (!shouldBeActive) return;

        cursorOver = false;
        if (PlayerMovement.Instance.InPointAndClick)
            CursorHandler.Instance.SetCursorToMagnifyingGlass();
        else
            CursorHandler.Instance.SetCursorToDefault();
    }

    void OnMouseDown()
    {
        if (!shouldBeActive) return;

        OnItemClicked();
    }

    private void OnItemClicked()
    {
        // make a copy to add to item pickup instead of using this
        ItemData itemCopy = new ItemData
        {
            Title = Title,
            Description = Description,
            Location = Location,
            Condition = Condition,
            sceneVersion = spriteRenderer.sprite,
            uiVersion = uiVersion,
            attachedConditions = new List<string>(attachedConditions),
            levelIndex = levelIndex,
            sceneToSpawnIn = sceneToSpawnIn,
            spawnLocation = spawnLocation
        };
        LevelManager.Instance.MoveItemToPickedUp(itemCopy);

        foreach (string condition in attachedConditions)
        {
            DialogueManager.Instance.playerConditions.Add(condition);
        }

        CheckEvents();
        Destroy(gameObject);
    }

    private void CheckEvents()
    {
        // LEVEL 1 ITEMS
        if (Title == "Theodore Ashbury")
        {
            EventManager.Instance.CompleteEvent("LookAtBody");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("LookAtBody") { IsCompleted = true }
            );
        }
        if (Title == "Wine glass")
        {
            EventManager.Instance.CompleteEvent("LookAtWine");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("LookAtWine") { IsCompleted = true }
            );
        }

        // LEVEL 2 ITEMS
        if (Title == "1st Half of Love Letter")
        {
            EventManager.Instance.CompleteEvent("PickUpUpperLetter");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpUpperLetter") { IsCompleted = true }
            );
        }
        if (Title == "Towel")
        {
            EventManager.Instance.CompleteEvent("PickUpTowel");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpTowel") { IsCompleted = true }
            );
        }

        // LEVEL 3 ITEMS
        if (Title == "Laudanum")
        {
            EventManager.Instance.CompleteEvent("PickUpLaudanum");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpLaudanum") { IsCompleted = true }
            );
        }

        // LEVEL 4 ITEMS
        if (Title == "2nd Half of Love Letter")
        {
            EventManager.Instance.CompleteEvent("PickUpLowerLetter");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpLowerLetter") { IsCompleted = true }
            );
        }

        if (Title == "Sermon Notes")
        {
            EventManager.Instance.CompleteEvent("PickUpNotes");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpNotes") { IsCompleted = true }
            );
        }

        if (Title == "Laudanium Prescription")
        {
            EventManager.Instance.CompleteEvent("PickUpPrescription");
            DialogueStateManager.Instance.OnEventCompleted(
                new Event("PickUpPrescription") { IsCompleted = true }
            );
        }
    }
}