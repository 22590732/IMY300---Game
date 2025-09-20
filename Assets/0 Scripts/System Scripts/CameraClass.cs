using UnityEngine;

public class CameraClass : MonoBehaviour
{
    public static CameraClass Instance;
    public Camera mainCamera;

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
    }
}
