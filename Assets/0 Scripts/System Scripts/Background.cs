using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Background : MonoBehaviour
{
    public static Background Instance;
    private SpriteRenderer spriteRenderer;

    [Header("Scene Backgrounds")]
    public Sprite Lobby1;
    public Sprite Lobby2;
    public Sprite Rooftop;
    public Sprite Pub;
    public Sprite Passage;

    [Header("Point And Click Backgrounds")]
    public Sprite HotelRoom;
    public Sprite StaffRoom;
    public Sprite Chapel;

    [Header("Lobby 1 Scale & Position")]
    public float Lobby1Scale;
    public Vector3 Lobby1Position;

    [Header("Lobby 2 Scale & Position")]
    public float Lobby2Scale;
    public Vector3 Lobby2Position;

    [Header("Rooftop Scale & Position")]
    public float RooftopScale;
    public Vector3 RooftopPosition;

    [Header("Pub Scale & Position")]
    public float PubScale;
    public Vector3 PubPosition;

    [Header("Chapel Scale & Position")]
    public float ChapelScale;
    public Vector3 ChapelPosition;

    [Header("Hotel Room Scale & Position")]
    public float HotelRoomScale;
    public Vector3 HotelRoomPosition;

    [Header("Staff Room Scale & Position")]
    public float StaffRoomScale;
    public Vector3 StaffRoomPosition;

    [Header("Passage Scale & Position")]
    public float PassageScale;
    public Vector3 PassagePosition;

    public Dictionary<string, (Sprite sprite, Vector3 scale, Vector3 position, Vector3 PlayerScale)> PositionAndScale;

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

        InitDictionary();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }
    private void InitDictionary()
    {
        PositionAndScale = new Dictionary<string, (Sprite sprite, Vector3 scale, Vector3 position, Vector3 PlayerScale)>
        {
            { "Lobby1", (Lobby1, new Vector3(Lobby1Scale, Lobby1Scale, Lobby1Scale), Lobby1Position, new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "Lobby2", (Lobby2, new Vector3(Lobby2Scale, Lobby2Scale, Lobby2Scale), Lobby2Position, new Vector3(0.2917688f, 0.2917688f, 0.2917688f)) },
            { "Rooftop", (Rooftop, new Vector3(0.145826f, 0.2035011f, 0.03392602f), RooftopPosition, new Vector3(0.3468703f, 0.3468703f, 0.3468703f)) },
            { "Pub", (Pub, new Vector3(0.1777154f, 0.2036787f, 0.73785f), PubPosition, new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "Chapel", (Chapel, new Vector3(0.1486475f, 0.1669174f, 0.1479412f), ChapelPosition, new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "LillianRoom", (HotelRoom, new Vector3(0.2129718f, 0.2129718f, 0.2129718f), new Vector3(-0.2011f, 0.4107f, 0.03392602f), new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "DetectiveRoom", (HotelRoom, new Vector3(0.2128557f, 0.2128557f, 0.2128557f), new Vector3(-0.1997f, 0.3957f, 0.03392602f), new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "Room1", (HotelRoom, new Vector3(0.2128557f, 0.2128557f, 0.2128557f), new Vector3(-0.201f, 0.3902f, 0.03392602f), new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "Room2", (HotelRoom, new Vector3(0.2130033f, 0.2130033f, 0.2130033f), new Vector3(0.1052f, 0.42f, 0.03392602f), new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "StaffRoom", (StaffRoom, new Vector3(StaffRoomScale, StaffRoomScale, StaffRoomScale), StaffRoomPosition, new Vector3(0.4646f, 0.4646f, 0.4646f)) },
            { "Passage", (Passage, new Vector3(PassageScale, PassageScale, PassageScale), PassagePosition, new Vector3(0.4646f, 0.4646f, 0.4646f)) },
        };
    }

    public void SetBackground(string sceneName)
    {
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found on Background GameObject.");
            return;
        }

        if (PositionAndScale.TryGetValue(sceneName, out var settings))
        {
            spriteRenderer.sprite = settings.sprite;
            transform.localScale = settings.scale;
            transform.position = settings.position;
            PlayerMovement.Instance.gameObject.transform.localScale = settings.PlayerScale;
            CameraFollowPlayer.Instance.UpdateBackground(settings.sprite);
        }
        else
        {
            Debug.LogWarning($"No background settings found for scene: {sceneName}");
        }
    }
}
