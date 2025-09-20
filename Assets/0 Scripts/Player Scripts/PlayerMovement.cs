using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance;
    public Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    public bool atLeftBorder = false; // boundaries
    public bool atRightBorder = false; // boundaries
    public bool InPointAndClick = false;

    private bool movementEnabled = true;

    // AUDIO
    [SerializeField] private int currentStepCode = 0;

    [Header("Movement Settings")]
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float maxSpeed = 15f;
    [SerializeField] public float currentSpeed = 0f;

    [Header("Footstep Settings")]
    [SerializeField] private float footstepInterval = 0.4f; // Time between footsteps
    [SerializeField] private float minSpeedForFootsteps = 1f; // Minimum speed to play footsteps
    [SerializeField] private float footstepPitchVariation = 0.2f; // Random pitch variation

    private float footstepTimer = 0f;
    private bool wasMoving = false;

    // Animation
    private bool facingRight = true;

    // Prevent Movement in Dialogue
    public bool inDialogue = false;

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

        atLeftBorder = false;
        atRightBorder = false;
    }

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (!movementEnabled)
        {
            // Reset footstep timer when movement is disabled
            footstepTimer = 0f;
            wasMoving = false;
            return;
        }

        CheckVisibility();

        float horizontalInput = Input.GetAxisRaw("Horizontal");

        if (atLeftBorder || atRightBorder)
        {
            // Allow player to move away from border
            if (atLeftBorder && horizontalInput > 0)
            {
                Move(horizontalInput);
            }
            else if (atRightBorder && horizontalInput < 0)
            {
                Move(horizontalInput);
            }
            else
            {
                Move(horizontalInput);
            }
        }
        else
        {
            Move(horizontalInput);
        }

        // Update animation
        UpdateAnimation(horizontalInput);

        // Handle footstep sounds
        HandleFootsteps();
    }

    private void Move(float horizontalInput)
    {
        if (InPointAndClick)
        {
            return;
        }

        if (horizontalInput != 0 && !(horizontalInput < 0 && atLeftBorder) && !(horizontalInput > 0 && atRightBorder))
        {
            // Apply force WITHOUT Time.deltaTime
            rb.AddForce(new Vector2(horizontalInput * acceleration, 0), ForceMode2D.Force);

            // Clamp velocity
            if (rb.linearVelocity.x > maxSpeed)
                rb.linearVelocity = new Vector2(maxSpeed, rb.linearVelocity.y);
            if (rb.linearVelocity.x < -maxSpeed)
                rb.linearVelocity = new Vector2(-maxSpeed, rb.linearVelocity.y);
        }
        else
        {
            // Friction effect
            if (atLeftBorder || atRightBorder)
                rb.linearVelocity = Vector2.zero;
            else
                rb.linearVelocity = new Vector2(rb.linearVelocity.x * 0.9f, rb.linearVelocity.y);
        }
    }

    private void UpdateAnimation(float horizontalInput)
    {
        // Update speed parameter for blend tree or animation transitions
        float speed = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", speed);

        // Handle flipping sprite based on movement direction
        if (horizontalInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (horizontalInput < 0 && facingRight)
        {
            Flip();
        }
    }

    private void HandleFootsteps()
    {
        float currentSpeed = Mathf.Abs(rb.linearVelocity.x);
        bool isMoving = currentSpeed > minSpeedForFootsteps;

        // Play footstep when starting to move
        if (isMoving && !wasMoving)
        {
            PlayFootstep();
            footstepTimer = 0f;
        }

        // Continuous footsteps while moving
        if (isMoving)
        {
            footstepTimer += Time.deltaTime;

            // Adjust interval based on speed (faster movement = quicker footsteps)
            float adjustedInterval = footstepInterval * (maxSpeed / Mathf.Max(currentSpeed, 1f));

            if (footstepTimer >= adjustedInterval)
            {
                PlayFootstep();
                footstepTimer = 0f;
            }
        }
        else
        {
            footstepTimer = 0f;
        }

        wasMoving = isMoving;
    }

    private void PlayFootstep()
    {
        if (Sounds.Instance != null)
        {
            Sounds.Instance.PlaySFX("PlayerMove");

            // Optional: Add random pitch variation for more natural footsteps
            // You would need to add pitch control to your Sounds script for this

            float randomPitch = 1f + Random.Range(-footstepPitchVariation, footstepPitchVariation);
            Sounds.Instance.SetSFXPitch(randomPitch);
            Sounds.Instance.PlaySFX("PlayerMove");
            Sounds.Instance.ResetSFXPitch(); // Reset to default

        }
    }

    private void Flip()
    {
        // Switch the way the player is labelled as facing
        facingRight = !facingRight;

        // Flip the player sprite by multiplying scale by -1
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void CheckVisibility()
    {
        if (InPointAndClick)
        {
            if (spriteRenderer.enabled)
            {
                spriteRenderer.enabled = false;
            }
        }
        else
        {
            if (!spriteRenderer.enabled)
            {
                spriteRenderer.enabled = true;
            }
        }
    }

    public void SetMovementEnabled(bool enabled)
    {
        movementEnabled = enabled;

        if (!enabled)
        {
            // Stop movement immediately when disabled
            rb.linearVelocity = Vector2.zero;
            animator.SetFloat("Speed", 0f);
            footstepTimer = 0f;
            wasMoving = false;
        }
    }

    public void ResetVelocity()
    {
        rb.linearVelocity = Vector2.zero;
        currentSpeed = 0f;
        animator.SetFloat("Speed", 0f);
        facingRight = true;
        footstepTimer = 0f;
        wasMoving = false;
    }

    public void SpawnAt(Vector3 newPosition)
    {
        transform.position = newPosition;
    }
}