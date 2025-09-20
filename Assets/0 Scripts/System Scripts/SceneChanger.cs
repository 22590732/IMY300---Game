using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChanger : MonoBehaviour
{
    public static SceneChanger Instance;
    [SerializeField] private VideoPlayer videoPlayer;
    public string currentScene;
    public string targetScene;

    public Vector3 SpawnPoint;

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

        // videoPlayer = GetComponent<VideoPlayer>();
        gameObject.SetActive(false);
    }

    public void ChangeScene()
    {
        gameObject.SetActive(true);
        if (currentScene != targetScene)
            StartCoroutine(StartSceneChange());
        currentScene = targetScene;
        Background.Instance.SetBackground(targetScene);
        PlayerMovement.Instance.SpawnAt(SpawnPoint);
        //PlayerMovement.Instance.currentSpeed = 0f;
        //PlayerMovement.Instance.SetMovementEnabled(true);
        PlayerMovement.Instance.ResetVelocity();
        PlayerMovement.Instance.SetMovementEnabled(false);

        if (PlayerMovement.Instance.InPointAndClick)
        {
            ExitPromptManager.Instance.HidePrompt();
        }
    }

    IEnumerator StartSceneChange()
    {
        StartCoroutine(LoadVideo());
        Sounds.Instance.StopMusic();
        Sounds.Instance.StopAmbience();
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(LoadSceneAsync());
    }

    private IEnumerator LoadVideo()
    {
        videoPlayer.time = 0;
        videoPlayer.frame = 0;
        videoPlayer.loopPointReached += OnVideoEnd;
        videoPlayer.Play();

        while (videoPlayer.isPlaying)
        {
            yield return null; // Wait until the video finishes
        }
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        PlayerMovement.Instance.SetMovementEnabled(true);
        gameObject.SetActive(false);
        videoPlayer.loopPointReached -= OnVideoEnd;
        gameObject.SetActive(false);
    }

    private IEnumerator LoadSceneAsync()
    {
        // Start loading the scene asynchronously, but don't activate it yet
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(targetScene, LoadSceneMode.Single);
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

        Debug.Log("End of scene load");
    }
}