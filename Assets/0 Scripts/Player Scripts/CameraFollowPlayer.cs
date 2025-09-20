using UnityEngine;

public class CameraFollowPlayer : MonoBehaviour
{
    public static CameraFollowPlayer Instance;
    public Transform player;         // The player to follow
    public GameObject background;     // The background sprite or its parent
    private float minX, maxX;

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

    public void UpdateBackground(Sprite newSprite)
    {
        SpriteRenderer bgRenderer = background.GetComponent<SpriteRenderer>();
        bgRenderer.sprite = newSprite;
        RecalculateBounds();
    }

    public void RecalculateBounds()
    {
        float cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        SpriteRenderer bgRenderer = background.GetComponent<SpriteRenderer>();
        float backgroundMinX = bgRenderer.bounds.min.x;
        float backgroundMaxX = bgRenderer.bounds.max.x;

        minX = backgroundMinX + cameraHalfWidth;
        maxX = backgroundMaxX - cameraHalfWidth;
    }

    void Start()
    {
        // Get the camera half-width in world units
        float cameraHalfWidth = Camera.main.orthographicSize * Camera.main.aspect;

        // Get background bounds
        SpriteRenderer bgRenderer = background.GetComponent<SpriteRenderer>();
        float backgroundMinX = bgRenderer.bounds.min.x;
        float backgroundMaxX = bgRenderer.bounds.max.x;

        // Calculate limits so camera doesn't show beyond background
        minX = backgroundMinX + cameraHalfWidth;
        maxX = backgroundMaxX - cameraHalfWidth;
    }

    void LateUpdate()
    {
        Vector3 newPos = transform.position;

        // Follow player's X position
        newPos.x = Mathf.Clamp(player.position.x, minX, maxX);

        transform.position = new Vector3(newPos.x, transform.position.y, transform.position.z);
    }
}
