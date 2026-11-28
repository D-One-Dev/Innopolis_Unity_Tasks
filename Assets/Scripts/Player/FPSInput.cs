using UnityEngine;

public class FPSInput : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private float movementSpeed;
    [SerializeField] private float jumpForce;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float crouchHeight;

    private InputSystem_Actions _input;

    private bool _crouch;

    private void Awake()
    {
        _input = new InputSystem_Actions();

        _input.Player.Jump.performed += ctx => Jump();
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
        Vector2 movement = _input.Player.Move.ReadValue<Vector2>() * movementSpeed * multiplier;
        if (_input.Player.Sprint.ReadValue<float>() > 0f) movement *= 2;
        else if (_crouch) movement /= 2;
        rb.linearVelocity = rb.transform.forward * movement.y + Vector3.up * rb.linearVelocity.y + rb.transform.right * movement.x;

        CheckCrouch();
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * jumpForce);
    }

    private void CheckCrouch()
    {
        _crouch = _input.Player.Crouch.ReadValue<float>() > 0;

        if(_crouch) playerTransform.localScale = new Vector3(playerTransform.localScale.x, crouchHeight, playerTransform.localScale.z);
        else playerTransform.localScale = Vector3.one;
    }
}
