using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    [SerializeField] private int health = 5;
    [SerializeField] private float speedMultiplier = 1f;

    private int _maxHealth;

    private void Awake()
    {
        _maxHealth = health;
        if (GameManager.Instance != null) GameManager.Instance.SetHealth(health);
    }

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            OnSpeedChanged(GameManager.Instance.SpeedMultiplier);
            GameManager.Instance.SetHealth(health);
        }
    }

    public void Hurt(int damage)
    {
        if (health <= 0) return;

        health = Mathf.Max(0, health - damage);
        Debug.Log($"Player health: {health}");
        if (GameManager.Instance != null) GameManager.Instance.SetHealth(health);

        if (health <= 0) Debug.Log("Player is dead");
    }

    public void OnSpeedChanged(float multiplier) => speedMultiplier = multiplier;

    public float SpeedMultiplier => speedMultiplier;
}
