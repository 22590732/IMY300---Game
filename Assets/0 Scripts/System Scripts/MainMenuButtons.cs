using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuButtons : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Sprite original;
    public Sprite hover;
    public Button button;
    // AUDIO
    [SerializeField] private AudioClip hoverSFX;

    public void OnPointerEnter(PointerEventData pointerEventData)
    {
        button.image.sprite = hover;
        Debug.Log("Pointing");
    }

    public void OnPointerExit(PointerEventData pointerEventData)
    {
        button.image.sprite = original;
        Debug.Log("No more pointing");
    }
}
