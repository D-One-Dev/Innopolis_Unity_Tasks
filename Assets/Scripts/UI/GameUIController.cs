using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GameUIController : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private TMP_Text killsText;
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text healthText;

    [Header("Buttons")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private TMP_InputField nameInput;
    [SerializeField] private Slider speedSlider;
    [SerializeField] private TMP_Text speedValueText;
    [SerializeField] private Button closeSettingsButton;

    private GameManager _gm;

    private void Start()
    {
        _gm = GameManager.Instance;
        if (_gm == null)
        {
            Debug.LogWarning("GameUIController: GameManager not found in scene.");
            return;
        }

        if (settingsButton != null) settingsButton.onClick.AddListener(OpenSettings);
        if (quitButton != null) quitButton.onClick.AddListener(_gm.QuitGame);
        if (closeSettingsButton != null) closeSettingsButton.onClick.AddListener(CloseSettings);

        if (nameInput != null)
        {
            nameInput.text = _gm.PlayerName;
            nameInput.onEndEdit.AddListener(OnNameChanged);
            nameInput.onValueChanged.AddListener(OnNameChanged);
        }

        if (speedSlider != null)
        {
            speedSlider.minValue = 0.5f;
            speedSlider.maxValue = 3f;
            speedSlider.value = _gm.SpeedMultiplier;
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
            UpdateSpeedLabel(_gm.SpeedMultiplier);
        }

        _gm.KillsChanged += UpdateKills;
        _gm.HealthChanged += UpdateHealth;
        _gm.PlayerNameChanged += UpdatePlayerName;
        _gm.SpeedMultiplierChanged += OnSpeedMultiplierChanged;
        _gm.PauseStateChanged += OnPauseStateChanged;

        UpdateKills(_gm.Kills);
        UpdateHealth(_gm.Health);
        UpdatePlayerName(_gm.PlayerName);

        if (settingsPanel != null) settingsPanel.SetActive(false);
        ApplyCursorState(false);
    }

    private void OnDestroy()
    {
        if (_gm == null) return;

        _gm.KillsChanged -= UpdateKills;
        _gm.HealthChanged -= UpdateHealth;
        _gm.PlayerNameChanged -= UpdatePlayerName;
        _gm.SpeedMultiplierChanged -= OnSpeedMultiplierChanged;
        _gm.PauseStateChanged -= OnPauseStateChanged;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            HandleEscape();
        }
    }

    private void HandleEscape()
    {
        if (_gm == null) return;

        if (GameManager.IsPaused)
        {
            if (settingsPanel != null) settingsPanel.SetActive(false);
            _gm.SetPaused(false);
            ApplyCursorState(false);
        }
        else
        {
            _gm.SetPaused(true);
            ApplyCursorState(true);
        }
    }

    private void OpenSettings()
    {
        if (_gm == null) return;

        if (!GameManager.IsPaused)
        {
            _gm.SetPaused(true);
        }

        if (settingsPanel != null) settingsPanel.SetActive(true);
        ApplyCursorState(true);
    }

    private void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        ApplyCursorState(GameManager.IsPaused);
    }

    private void OnNameChanged(string value)
    {
        if (_gm == null) return;
        _gm.SetPlayerName(value);
    }

    private void OnSpeedChanged(float value)
    {
        if (_gm == null) return;
        UpdateSpeedLabel(value);
        _gm.SetSpeedMultiplier(value);
    }

    private void OnSpeedMultiplierChanged(float value)
    {
        if (speedSlider != null && !Mathf.Approximately(speedSlider.value, value))
        {
            speedSlider.SetValueWithoutNotify(value);
        }
        UpdateSpeedLabel(value);
    }

    private void UpdateSpeedLabel(float value)
    {
        if (speedValueText != null) speedValueText.text = $"Speed: {value:0.00}";
    }

    private void UpdateKills(int kills)
    {
        if (killsText != null) killsText.text = $"Kills: {kills}";
    }

    private void UpdateHealth(int health)
    {
        if (healthText != null) healthText.text = $"HP: {health}";
    }

    private void UpdatePlayerName(string playerName)
    {
        if (playerNameText != null) playerNameText.text = playerName;
        if (nameInput != null && nameInput.text != playerName) nameInput.SetTextWithoutNotify(playerName);
    }

    private void OnPauseStateChanged(bool paused)
    {
        ApplyCursorState(paused || (settingsPanel != null && settingsPanel.activeSelf));
    }

    private void ApplyCursorState(bool uiMode)
    {
        Cursor.lockState = uiMode ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = uiMode;
    }
}
