using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Journal : MonoBehaviour
{
    [Header("Page References")]
    [SerializeField] private GameObject leftPageContainer;
    [SerializeField] private GameObject rightPageContainer;

    [Header("Page Prefabs")]
    [SerializeField] private GameObject lockedPagePrefab;
    [SerializeField] private GameObject unlockedPagePrefab;
    [SerializeField] private GameObject currentPagePrefab;
    [SerializeField] private GameObject completedPagePrefab;

    [Header("Navigation")]
    [SerializeField] private Button previousButton;
    [SerializeField] private Button nextButton;
    [SerializeField] private Button exitButton;

    private int currentLeftPageLevel = 1;
    public bool isOpen = false;

    public static Journal Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        currentLeftPageLevel = 1;
        isOpen = true;
        ToggleJournal();
    }

    public void ToggleJournal()
    {
        // Debug.Log("Toggling Journal to " + (isOpen ? "closed" : "open"));
        isOpen = !isOpen;

        gameObject.SetActive(isOpen);

        if (isOpen)
        {
            PlayerMovement.Instance.enabled = false;
            Sounds.Instance.PlaySFX("PageTurn");
            UpdatePages();
        }
        else
        {
            PlayerMovement.Instance.enabled = true;
        }

    }

    private void UpdatePages()
    {
        ClearPageContainers();

        // Left page
        GameObject leftPage = CreatePageForLevel(currentLeftPageLevel);
        leftPage.transform.SetParent(leftPageContainer.transform, false);

        // Right page
        if (currentLeftPageLevel + 1 <= GetMaxLevels())
        {
            GameObject rightPage = CreatePageForLevel(currentLeftPageLevel + 1);
            rightPage.transform.SetParent(rightPageContainer.transform, false);
        }

        // Navigation
        previousButton.gameObject.SetActive(currentLeftPageLevel > 1);
        nextButton.gameObject.SetActive(currentLeftPageLevel + 1 < GetMaxLevels());
    }

    private GameObject CreatePageForLevel(int level)
    {
        LevelManager lm = LevelManager.Instance;
        if (lm == null || level < 1 || level > lm.levels.Count)
        {
            Debug.LogError("Invalid level index in Journal: " + level);
            return null;
        }

        LevelState state = lm.levels[level - 1].state; // levels is 0-based, your index is 1-based
        GameObject page = null;

        switch (state)
        {
            case LevelState.Locked:
                page = Instantiate(lockedPagePrefab);
                LockedPage lockedPage = page.GetComponent<LockedPage>();
                lockedPage.SetLevelInfo($"LEVEL {level}", "Locked");
                break;

            case LevelState.Unlocked:
                page = Instantiate(unlockedPagePrefab);
                UnlockedPage unlockedPage = page.GetComponent<UnlockedPage>();
                unlockedPage.SetLevelInfo($"LEVEL {level}", GetLevelName(level), level);
                break;

            case LevelState.Current:
                page = Instantiate(currentPagePrefab);
                CurrentPage currentPage = page.GetComponent<CurrentPage>();
                currentPage.SetLevelInfo($"LEVEL {level}", GetLevelName(level));
                SetAnswers(currentPage, level);
                break;

            case LevelState.Completed:
                page = Instantiate(completedPagePrefab);
                CurrentPage completedPage = page.GetComponent<CurrentPage>();
                completedPage.SetLevelInfo($"LEVEL {level}", GetLevelName(level));
                SetAnswers(completedPage, level);
                break;
        }

        return page;
    }

    private void ClearPageContainers()
    {
        foreach (Transform child in leftPageContainer.transform)
            Destroy(child.gameObject);
        foreach (Transform child in rightPageContainer.transform)
            Destroy(child.gameObject);
    }

    private int GetMaxLevels()
    {
        return LevelManager.Instance != null ? LevelManager.Instance.levels.Count : 0;
    }

    private string GetLevelName(int level)
    {
        return $"Level {level} Name"; // replace with real names if needed
    }

    private void SetAnswers(CurrentPage page, int level)
    {
        switch (level)
        {
            case 1:
                page.SetQuestions(
                    "Who was the victim?",
                    new[] { "Theodore ", "Terrence", "Thatcher" },
                    0,
                    "Who was the last person to see the victim?",
                    new[] { "The Kid", "Lillian", "Reverend Poole" },
                    0,
                    "What did the victim drink the night of his death?",
                    new[] { "Wine", "Beer", "Whiskey" },
                    0
                );
                break;
            case 2:
                page.SetQuestions(
                    "Who claims to have seen the bartender holding the laudanum?",
                    new[] { "The kid", "The Receptionist", "The Bartender" },
                    0,
                    "What was the result of interrogating the bartender?",
                    new[] {
                        "The bartender claims to not know what laudanum is",
                        "The bartender puts laudanum in drinks when the client asks for it",
                        "The player doesn't know"
                    },
                    1,
                    "What is the Receptionist's alibi?",
                    new[] { "Lobby", "Staff Room", "Her bedroom" },
                    2
                );
                break;
            case 3:
                page.SetQuestions(
                    "Question 1",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0,
                    "Question 2",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0,
                    "Question 3",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0
                );
                break;
            case 4:
                page.SetQuestions(
                    "Question 1",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0,
                    "Question 2",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0,
                    "Question 3",
                    new[] { "Answer 1", "Answer 2", "Answer 3" },
                    0
                );
                break;
        }
    }

    public void PreviousPage()
    {
        Debug.Log("Calling Previous Page");
        if (currentLeftPageLevel > 1)
        {
            Sounds.Instance.PlaySFX("PageTurn");
            currentLeftPageLevel -= 1;
            UpdatePages();
        }
    }

    public void NextPage()
    {
        Debug.Log("Calling Next Page");
        if (currentLeftPageLevel + 1 <= GetMaxLevels())
        {
            Sounds.Instance.PlaySFX("PageTurn");
            currentLeftPageLevel += 1;
            UpdatePages();
        }
    }

    public void UpdateUnlockedLevel(int newCurrentLevel)
    {
        if (LevelManager.Instance == null) return;

        for (int i = 0; i < LevelManager.Instance.levels.Count; i++)
        {
            if (i + 1 < newCurrentLevel)
            {
                // Everything before is completed
                LevelManager.Instance.levels[i].SetState(LevelState.Completed);
            }
            else if (i + 1 == newCurrentLevel)
            {
                // This is the active level
                LevelManager.Instance.levels[i].SetState(LevelState.Current);
            }
            else if (LevelManager.Instance.levels[i].state == LevelState.Current)
            {
                // Safety: no future levels should still be marked current
                LevelManager.Instance.levels[i].SetState(LevelState.Locked);
            }
        }

        UpdatePages();
    }

    public void ConfirmLevel()
    {
        // Look for CurrentPage on the right page first
        CurrentPage currentPage = rightPageContainer.GetComponentInChildren<CurrentPage>();

        // If not found, check the left page
        if (currentPage == null)
            currentPage = leftPageContainer.GetComponentInChildren<CurrentPage>();

        if (currentPage != null)
        {
            if (currentPage.AreAnswersCorrect())
            {
                int currentLevelIndex = LevelManager.Instance.currentLevelIndex;
                Level currentLevel = LevelManager.Instance.levels.Find(l => l.levelIndex == currentLevelIndex);

                if (currentLevel != null)
                {
                    currentLevel.SetState(LevelState.Completed);

                    // Unlock the next level if it exists
                    Level nextLevel = LevelManager.Instance.levels.Find(l => l.levelIndex == currentLevelIndex + 1);
                    if (nextLevel != null)
                    {
                        nextLevel.SetState(LevelState.Unlocked);
                    }

                    LevelManager.Instance.currentLevelIndex++;
                    LevelManager.Instance.LoadLevel(LevelManager.Instance.currentLevelIndex);

                    currentLeftPageLevel++;
                    UpdatePages();
                }
                else
                {
                    Debug.LogError($"No level found with levelIndex {currentLevelIndex}");
                }
            }
            else
            {
                ToggleJournal();
                GameOver.Instance.ResetLevel();
            }
        }
        else
        {
            Debug.LogWarning("No CurrentPage found on either side of the journal.");
        }
    }


    public void ReloadLevel()
    {
        LevelManager.Instance.LoadLevel(LevelManager.Instance.currentLevelIndex);
        // Reset the current level's state to unlocked
        Level currentLevel = LevelManager.Instance.levels.Find(l => l.levelIndex == LevelManager.Instance.currentLevelIndex);
        if (currentLevel != null)
        {
            currentLevel.SetState(LevelState.Unlocked);
        }

        UpdatePages();

        ToggleJournal();

        SceneChanger.Instance.targetScene = "Lobby1";
        PlayerMovement.Instance.transform.position = new Vector3(-4.04f, -1.93f, 0.00708681f);
        PlayerMovement.Instance.transform.localScale = new Vector3(0.4646f, 0.4646f, 0.4646f);
    }
}
