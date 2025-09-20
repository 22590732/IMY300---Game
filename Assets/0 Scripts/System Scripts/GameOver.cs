using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.UI;
using Unity.VisualScripting;

public class GameOver : MonoBehaviour
{
    public static GameOver Instance;
    public int strikes;
    [SerializeField] private Image fadeImage;
    [SerializeField] private GameObject overlay;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

    }

    public void IncreaseStrikes()
    {
        strikes++;
    }


    public void ResetLevel()
    {
        IncreaseStrikes();
        fadeImage = GetComponent<Image>();

        if (strikes < 3)
        {
            // foreach (ItemData item in LevelManager.Instance.PickedUpItems)
            // {
            //     LevelManager.Instance.PickedUpItems.Remove(item);
            // }

            // LevelManager.Instance.LoadLevel(LevelManager.Instance.currentLevelIndex);

            PlayerMovement.Instance.ResetVelocity();

            StartCoroutine(ChangeLevel());
        }
        else
        {
            StartCoroutine(EndTheGame());
        }


    }

    IEnumerator EndTheGame()
    {
        StartCoroutine(FadeToBlack());
        yield return new WaitForSeconds(2f);
        StartCoroutine(LoadMainMenuAsync());
    }

    IEnumerator ChangeLevel()
    {
        StartCoroutine(FadeToBlack());
        yield return new WaitForSeconds(2f);
        StartCoroutine(LoadSceneAsync());
        StartCoroutine(FadeOutOfBlack());
        yield return new WaitForSeconds(0.5f);
        overlay.SetActive(true);
    }

    IEnumerator FadeToBlack()
    {
        overlay.SetActive(false);

        float duration = 1.5f;
        float elapsed = 0f;

        // Ensure starting alpha is 0 (fully transparent)
        Color startColor = fadeImage.color;
        startColor.a = 0f;
        fadeImage.color = startColor;

        // End color is fully opaque (alpha 1, which is 255 in byte terms)
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 1f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = Color.Lerp(startColor, endColor, elapsed / duration);
            yield return null;
        }

        fadeImage.color = endColor;
    }

    private IEnumerator
    LoadSceneAsync()
    {
        // Start loading the scene asynchronously, but don't activate it yet
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Lobby1", LoadSceneMode.Single);
        asyncLoad.allowSceneActivation = false;

        // Start playing the video
        // yield return LoadVideo();

        // Allow the scene to activate after the video ends
        asyncLoad.allowSceneActivation = true;

        // Wait for the scene to finish loading
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        PlayerMovement.Instance.transform.position = new Vector3(-4.04f, -1.93f, 0.00708681f);
        PlayerMovement.Instance.transform.localScale = new Vector3(0.4646f, 0.4646f, 0.4646f);
        Debug.Log("End of scene load");
    }

    private IEnumerator FadeOutOfBlack()
    {
        float duration = 1f;
        float elapsed = 0f;

        // Ensure starting alpha is 1 (fully opaque)
        Color startColor = fadeImage.color;
        startColor.a = 1f;
        fadeImage.color = startColor;

        // End color is fully transparent (alpha 0)
        Color endColor = new Color(startColor.r, startColor.g, startColor.b, 0f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            fadeImage.color = Color.Lerp(startColor, endColor, elapsed / duration);
            yield return null;
        }

        fadeImage.color = endColor;
    }

    private IEnumerator LoadMainMenuAsync()
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
        asyncLoad.allowSceneActivation = false;

        // Wait for the fade to complete
        yield return FadeOutOfBlack();

        asyncLoad.allowSceneActivation = true;

        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        Debug.Log("Main Menu Loaded");
    }

}
