using UnityEngine;

public class ProjectileShooter : MonoBehaviour
{
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float launchSpeed = 15f;
    [SerializeField] private float spawnDistance = 1f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shotClip;

    private Camera _cam;
    private InputSystem_Actions _input;

    void Awake()
    {
        _input = new InputSystem_Actions();

        _input.Player.AttackAlt.performed += ctx => Shoot();
    }

    private void OnEnable()
    {
        _input.Enable();
    }

    private void OnDisable()
    {
        _input.Disable();
    }

    private void Start()
    {
        _cam = Camera.main;
    }

    private void Shoot()
    {
        if (GameManager.IsPaused) return;
        if (projectilePrefab == null) return;
        if (_cam == null) return;
        if (AudioManager.Instance != null) AudioManager.Instance.PlayOneShot(audioSource, shotClip);
        else if (audioSource != null && shotClip != null) audioSource.PlayOneShot(shotClip);

        Transform camTransform = _cam.transform;
        GameObject projectile = Instantiate(projectilePrefab, camTransform.position + camTransform.forward * spawnDistance, camTransform.rotation);

        if (projectile.TryGetComponent(out Rigidbody rb))
        {
            rb.linearVelocity = camTransform.forward * launchSpeed;
        }
    }
}
