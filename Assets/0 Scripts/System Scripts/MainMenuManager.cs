using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;

    void Awake()
    {
        Sounds.Instance.PlayMusic("MainTheme");
    }

    public void StartNewGame()
    {
        Sounds.Instance.PlaySFX("ButtonClick");
        SceneChanger.Instance.targetScene = "Lobby1";
        SceneChanger.Instance.ChangeScene();
        PlayerMovement.Instance.transform.position = new Vector3(-4.04f, -1.55f, 0.00708681f);
        PlayerMovement.Instance.transform.localScale = new Vector3(0.4646f, 0.4646f, 0.4646f);
    }

    public void ContinueGame()
    {
        Sounds.Instance.PlaySFX("ButtonClick");
        // Load saved game logic here
        SceneChanger.Instance.targetScene = "Lobby1";
        SceneChanger.Instance.ChangeScene();
        PlayerMovement.Instance.transform.position = new Vector3(-4.04f, -1.93f, 0.00708681f);
        PlayerMovement.Instance.transform.localScale = new Vector3(0.4646f, 0.4646f, 0.4646f);
    }

    public void ShowSettings()
    {
        Debug.Log("Show settings");
        Sounds.Instance.PlaySFX("ButtonClick");
        settingsPanel.SetActive(true);
    }

    public void HideSettings()
    {
        Sounds.Instance.PlaySFX("ButtonClick");
        settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Sounds.Instance.PlaySFX("ButtonClick");
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}