using System.Collections.Generic;
using UnityEngine;

public class DialogueData : MonoBehaviour
{
    public static DialogueData Instance;
    public List<string> characterNames;
    public List<Sprite> characterSprites;
    public Dictionary<string, Sprite> characterIcons;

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
            LoadSpritesDictionary();
            DontDestroyOnLoad(gameObject);
        }
    }

    public void LoadSpritesDictionary()
    {
        characterIcons = new Dictionary<string, Sprite>();

        for (int i = 0; i < characterNames.Count; i++)
        {
            characterIcons[characterNames[i]] = characterSprites[i];

            // Debug.Log("Loaded character icon for: " + characterNames[i] + " and the image is " + (characterIcons[characterNames[i]] == null ? "missing" : "present"));
        }
    }
}
