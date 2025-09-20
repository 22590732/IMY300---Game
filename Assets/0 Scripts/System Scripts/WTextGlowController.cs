using UnityEngine;

public class WSpriteGlowController : MonoBehaviour
{
    [Header("Sprite References")]
    [SerializeField] private SpriteRenderer wSpriteRenderer;
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite glowSprite;

    [Header("Glow Settings")]
    [SerializeField] private float glowDistance = 9f;
    [SerializeField] private Vector3 baseScale = new Vector3(0.1f, 0.1f, 0.1f);

    private Transform playerTransform; // Don't serialize - we'll get it dynamically
    private Color normalColor;
    private Color glowColor;
    private bool isPlayerNear = false;

    void Start()
    {
        Debug.Log("W Sprite Controller Started");

        // Get references if not set in inspector
        if (wSpriteRenderer == null)
            wSpriteRenderer = GetComponent<SpriteRenderer>();

        // ALWAYS get player transform dynamically from PlayerMovement.Instance
        if (PlayerMovement.Instance != null)
        {
            playerTransform = PlayerMovement.Instance.transform;
            // Debug.Log("Found player: " + playerTransform.name + " at: " + playerTransform.position);
        }
        else
        {
            Debug.LogError("PlayerMovement.Instance is null! Cannot find player.");
        }

        // Set the base scale
        transform.localScale = baseScale;

        // Set up colors
        normalColor = new Color(1f, 1f, 1f, 0.9f);
        glowColor = new Color(1f, 1f, 1f, 1f);

        // Set initial state
        SetNormalAppearance();
    }

    void Update()
    {
        // If we don't have a player reference, try to get it again
        if (playerTransform == null)
        {
            if (PlayerMovement.Instance != null)
            {
                playerTransform = PlayerMovement.Instance.transform;
                Debug.Log("Reacquired player: " + playerTransform.name);
            }
            else
            {
                Debug.LogWarning("Still no player found...");
                return;
            }
        }

        if (wSpriteRenderer == null)
        {
            Debug.LogWarning("SpriteRenderer is null");
            return;
        }

        // Check if player is near based on distance only
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);
        bool shouldGlow = distanceToPlayer <= glowDistance;

        // Debug info - show real-time updates
        // Debug.Log($"Player: {playerTransform.position}, W: {transform.position}, Distance: {distanceToPlayer}, Should glow: {shouldGlow}");

        // Update appearance based on player proximity
        if (shouldGlow != isPlayerNear)
        {
            isPlayerNear = shouldGlow;
            Debug.Log("GLOW STATE CHANGED: " + (isPlayerNear ? "GLOWING" : "NORMAL"));
            UpdateAppearance();
        }
    }

    private void UpdateAppearance()
    {
        if (isPlayerNear)
        {
            SetGlowAppearance();
        }
        else
        {
            SetNormalAppearance();
        }
    }

    private void SetNormalAppearance()
    {
        if (wSpriteRenderer != null && normalSprite != null)
        {
            wSpriteRenderer.sprite = normalSprite;
            wSpriteRenderer.color = normalColor;
        }
    }

    private void SetGlowAppearance()
    {
        if (wSpriteRenderer != null && glowSprite != null)
        {
            wSpriteRenderer.sprite = glowSprite;
            wSpriteRenderer.color = glowColor;
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, glowDistance);
    }
}