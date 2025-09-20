using Unity.VisualScripting;
using UnityEngine;

public class CursorHandler : MonoBehaviour
{
    // Set cursor on awake according to type of scene
    public static CursorHandler Instance;

    // public change cursor icon function

    public Texture2D defaultCursor;
    public Texture2D caseFile;
    public Texture2D magnifyingGlass;
    public Vector2 hotSpot = Vector2.zero;
    public CursorMode cursorMode = CursorMode.Auto;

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

    public void SetCursorToDefault()
    {
        // Set hotspot to center of texture
        hotSpot = Vector2.zero;
        Cursor.SetCursor(defaultCursor, hotSpot, cursorMode);
    }

    public void SetCursorToCaseFile()
    {
        // Set hotspot to center of texture
        hotSpot = new Vector2(caseFile.width / 2, caseFile.height / 2);
        Cursor.SetCursor(caseFile, hotSpot, cursorMode);
    }

    public void SetCursorToMagnifyingGlass()
    {
        // Set hotspot to center of texture
        hotSpot = new Vector2(magnifyingGlass.width / 2, magnifyingGlass.height / 2);
        Cursor.SetCursor(magnifyingGlass, hotSpot, cursorMode);
    }
}
