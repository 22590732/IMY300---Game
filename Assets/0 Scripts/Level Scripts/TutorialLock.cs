using System.Collections.Generic;
using UnityEngine;

public class TutorialLock : MonoBehaviour
{
    [SerializeField] List<GameObject> BlockedObjects;

    public static TutorialLock Instance;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        EventManager.Instance.AddListener(gameObject);
        EventManager.Instance.RegisterEvent("SpokeToInspector");
        LockTutorial();
    }

    public void OnEventCompleted(Event completedEvent)
    {
        if (completedEvent.EventName == "SpokeToInspector")
        {
            foreach (GameObject obj in BlockedObjects)
            {
                if (obj != null)
                    obj.SetActive(true);
            }
        }
    }

    void LockTutorial()
    {
        foreach (GameObject obj in BlockedObjects)
        {
            obj.SetActive(false);
        }
    }
}
