using UnityEngine;

public class FPSInput : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float crouchHeight;
    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private AudioClip jumpClip;
    [SerializeField] private float walkStepInterval = 0.5f;
    [SerializeField] private float sprintStepInterval = 0.3f;
    [SerializeField] private float sprintStepVolume = 1.5f;

    private InputSystem_Actions _input;

    private bool _crouch;
    private float _nextStepTime;

    private void Awake()
    {
        _input = new InputSystem_Actions();

        _input.Player.Jump.performed += ctx => Jump();
        if (audioSource == null)
            Debug.LogWarning("FPSInput: assign an AudioSource to hear footsteps and jump sounds.", this);
        if (jumpClip == null)
            Debug.LogWarning("FPSInput: assign a jump clip.", this);
        if (footstepClips == null || footstepClips.Length == 0)
            Debug.LogWarning("FPSInput: assign at least one footstep clip.", this);
    }

    private void OnEnable() => _input.Enable();
    private void OnDisable() => _input.Disable();

    private void Update()
    {
        if (GameManager.IsPaused)
        {
            rb.linearVelocity = new Vector3(0f, rb.linearVelocity.y, 0f);
            return;
        }

        float multiplier = GetComponentInParent<PlayerCharacter>()?.SpeedMultiplier ?? 1f;
        Vector2 input = _input.Player.Move.ReadValue<Vector2>();
        bool sprinting = _input.Player.Sprint.ReadValue<float>() > 0f;
        Vector2 movement = input * movementSpeed * multiplier;
        if (sprinting) movement *= 2;
        else if (_crouch) movement /= 2;
        rb.linearVelocity = rb.transform.forward * movement.y + Vector3.up * rb.linearVelocity.y + rb.transform.right * movement.x;

        CheckCrouch();
        UpdateFootsteps(input, sprinting);
    }

    private void Jump()
    {
        if (GameManager.IsPaused || rb == null) return;
        if (IsGrounded()) PlayClip(jumpClip);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce);
    }

    private void UpdateFootsteps(Vector2 input, bool sprinting)
    {
        bool grounded = IsGrounded();
        if (_crouch || !grounded || input.sqrMagnitude < 0.01f)
        {
            _nextStepTime = 0f;
            return;
        }
        if (Time.time < _nextStepTime || footstepClips == null || footstepClips.Length == 0) return;
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        PlayClip(clip, sprinting ? sprintStepVolume : 1f);
        _nextStepTime = Time.time + (sprinting ? sprintStepInterval : walkStepInterval);
    }

    private void PlayClip(AudioClip clip, float volume = 1f)
    {
        if (clip == null || audioSource == null) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShot(audioSource, clip, volume);
        else audioSource.PlayOneShot(clip, volume);
    }

    private bool IsGrounded()
    {
        if (rb == null) return false;
        Collider bodyCollider = rb.GetComponent<Collider>();
        if (bodyCollider == null) bodyCollider = rb.GetComponentInChildren<Collider>();
        if (bodyCollider == null) return Physics.Raycast(rb.position, Vector3.down, 1f);

        Bounds bounds = bodyCollider.bounds;
        Vector3 rayOrigin = new Vector3(bounds.center.x, bounds.center.y, bounds.center.z);
        float rayDistance = bounds.extents.y + 0.2f;
        return Physics.Raycast(rayOrigin, Vector3.down, rayDistance);
    }

    private void CheckCrouch()
    {
        _crouch = _input.Player.Crouch.ReadValue<float>() > 0;

        if(_crouch) playerTransform.localScale = new Vector3(playerTransform.localScale.x, crouchHeight, playerTransform.localScale.z);
        else playerTransform.localScale = Vector3.one;
    }
}
