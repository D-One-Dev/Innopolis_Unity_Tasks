using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static bool IsPaused { get; private set; }

    public event Action<bool> PauseStateChanged;
    public event Action<int> KillsChanged;
    public event Action<int> HealthChanged;
    public event Action<string> PlayerNameChanged;
    public event Action<float> SpeedMultiplierChanged;

    [SerializeField] private string playerName = "Player";
    [SerializeField] private float speedMultiplier = 1f;

    private int _kills;
    private int _health;

    public string PlayerName => playerName;
    public float SpeedMultiplier => speedMultiplier;
    public int Kills => _kills;
    public int Health => _health;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        IsPaused = false;
        Time.timeScale = 1f;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetPaused(bool paused)
    {
        if (IsPaused == paused) return;

        IsPaused = paused;
        Time.timeScale = paused ? 0f : 1f;
        PauseStateChanged?.Invoke(paused);
    }

    public void TogglePause()
    {
        SetPaused(!IsPaused);
    }

    public void AddKill()
    {
        _kills++;
        KillsChanged?.Invoke(_kills);
    }

    public void SetHealth(int health)
    {
        _health = health;
        HealthChanged?.Invoke(_health);
    }

    public void SetPlayerName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) newName = "Player";
        if (playerName == newName) return;

        playerName = newName;
        PlayerNameChanged?.Invoke(playerName);
    }

    public void SetSpeedMultiplier(float multiplier)
    {
        multiplier = Mathf.Clamp(multiplier, 0.1f, 5f);
        if (Mathf.Approximately(speedMultiplier, multiplier)) return;

        speedMultiplier = multiplier;
        SpeedMultiplierChanged?.Invoke(speedMultiplier);
        BroadcastSpeedChange(speedMultiplier);
    }

    public void BroadcastSpeedChange(float multiplier)
    {
        PlayerCharacter player = FindFirstObjectByType<PlayerCharacter>();
        if (player != null) player.BroadcastMessage("OnSpeedChanged", multiplier, SendMessageOptions.DontRequireReceiver);

        WanderingAI[] enemies = FindObjectsByType<WanderingAI>(FindObjectsSortMode.None);
        foreach (WanderingAI enemy in enemies)
        {
            enemy.BroadcastMessage("OnSpeedChanged", multiplier, SendMessageOptions.DontRequireReceiver);
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
