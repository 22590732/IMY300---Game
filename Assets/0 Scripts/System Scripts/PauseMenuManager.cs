using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject settingsPanel;

    private bool isPaused = false;

    void Awake()
    {
        // REMOVED: gameObject.SetActive(false);
        // Instead, ensure the panels are disabled
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    void Start()
    {
        Debug.Log("PauseMenuManager Start() called");
        Debug.Log("PauseMenuPanel assigned: " + (pauseMenuPanel != null));
        Debug.Log("SettingsPanel assigned: " + (settingsPanel != null));
        Debug.Log("GameObject active: " + gameObject.activeSelf);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("Escape pressed. GameObject active: " + gameObject.activeSelf);
            Debug.Log("Time scale: " + Time.timeScale);
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        pauseMenuPanel.SetActive(isPaused);
        Time.timeScale = isPaused ? 0f : 1f;
        Debug.Log("Toggling pause");

        if (Sounds.Instance != null)
        {
            Sounds.Instance.PlaySFX("ButtonClick");
        }
    }

    public void ShowSettings()
    {
        if (Sounds.Instance != null) Sounds.Instance.PlaySFX("ButtonClick");
        settingsPanel.SetActive(true);
        pauseMenuPanel.SetActive(false);
    }

    public void HideSettings()
    {
        if (Sounds.Instance != null) Sounds.Instance.PlaySFX("ButtonClick");
        settingsPanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        if (Sounds.Instance != null) Sounds.Instance.PlaySFX("ButtonClick");
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    public void SaveGame()
    {
        if (Sounds.Instance != null) Sounds.Instance.PlaySFX("ButtonClick");
        // Save game logic here
        Debug.Log("Game saved!");
    }
}