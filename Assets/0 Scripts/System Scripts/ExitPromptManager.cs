using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitPromptManager : MonoBehaviour
{
    public static ExitPromptManager Instance;

    [SerializeField] private GameObject exitPromptPanel;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        // Initially hide the prompt
        HidePrompt();
    }

    void Update()
    {
        if (exitPromptPanel == null) return;

        string currentScene = SceneManager.GetActiveScene().name;
        // Debug.Log("Current scene: '" + currentScene + "'.");

        // FIXED: Show prompt in Pub, Rooftop, AND when in point-and-click mode
        bool isIncludedScene = currentScene == "Pub" || currentScene == "Rooftop";
        bool shouldShowPrompt = isIncludedScene ||
                               (PlayerMovement.Instance != null && PlayerMovement.Instance.InPointAndClick);

        // Debug.Log("Should show prompt: " + shouldShowPrompt +
        //  " (In Pub/Rooftop: " + isIncludedScene +
        //  ", InPointAndClick: " + (PlayerMovement.Instance != null ? PlayerMovement.Instance.InPointAndClick.ToString() : "null") + ")");

        if (shouldShowPrompt)
        {
            exitPromptPanel.SetActive(true);

            // Check for S key press to exit point-and-click mode
            if (Input.GetKeyDown(KeyCode.S))
            {
                HidePrompt();

                if (Sounds.Instance != null)
                {
                    Sounds.Instance.PlaySFX("ButtonClick");
                }
            }
        }
        else
        {
            HidePrompt();
        }
    }

    public void HidePrompt()
    {
        // Hide exit prompt
        if (exitPromptPanel != null && exitPromptPanel.activeSelf)
        {
            exitPromptPanel.SetActive(false);
        }
    }
}