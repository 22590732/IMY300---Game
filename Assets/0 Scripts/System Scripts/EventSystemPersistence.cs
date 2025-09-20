using UnityEngine;

public class EventSystemPersistence : MonoBehaviour
{
    public static EventSystemPersistence Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
