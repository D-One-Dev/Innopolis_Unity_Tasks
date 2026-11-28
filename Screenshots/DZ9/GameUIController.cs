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
    [Header("Audio Settings")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TMP_Text musicVolumeText;
    [SerializeField] private Slider globalVolumeSlider;
    [SerializeField] private TMP_Text globalVolumeText;
    [SerializeField] private Button[] musicTrackButtons = new Button[3];
    [SerializeField] private Button stopMusicButton;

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
        if (AudioManager.Instance != null)
        {
            if (musicVolumeSlider != null)
            {
                musicVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.MusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetMusicVolume);
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
                UpdateMusicVolumeLabel(musicVolumeSlider.value);
            }
            if (globalVolumeSlider != null)
            {
                globalVolumeSlider.SetValueWithoutNotify(AudioManager.Instance.GlobalVolume);
                globalVolumeSlider.onValueChanged.AddListener(AudioManager.Instance.SetGlobalVolume);
                globalVolumeSlider.onValueChanged.AddListener(OnGlobalVolumeChanged);
                UpdateGlobalVolumeLabel(globalVolumeSlider.value);
            }
            for (int i = 0; i < musicTrackButtons.Length; i++)
            {
                int track = i;
                if (musicTrackButtons[i] != null) musicTrackButtons[i].onClick.AddListener(() => AudioManager.Instance?.PlayTrack(track));
            }
            if (stopMusicButton != null) stopMusicButton.onClick.AddListener(() => AudioManager.Instance?.StopMusic());
        }

        Button[] clickableButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        foreach (Button button in clickableButtons)
            button.onClick.AddListener(() => AudioManager.Instance?.PlayButton());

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

    private void OnMusicVolumeChanged(float value)
    {
        if (musicVolumeSlider != null && !Mathf.Approximately(musicVolumeSlider.value, value))
        {
            musicVolumeSlider.SetValueWithoutNotify(value);
        }
        UpdateMusicVolumeLabel(value);
    }

    private void OnGlobalVolumeChanged(float value)
    {
        if (globalVolumeSlider != null && !Mathf.Approximately(globalVolumeSlider.value, value))
        {
            globalVolumeSlider.SetValueWithoutNotify(value);
        }
        UpdateGlobalVolumeLabel(value);
    }

    private void UpdateSpeedLabel(float value)
    {
        if (speedValueText != null) speedValueText.text = $"Speed: {value:0.00}";
    }

    private void UpdateMusicVolumeLabel(float value)
    {
        if (musicVolumeText != null) musicVolumeText.text = $"Music volume: {value:0.00}";
    }

    private void UpdateGlobalVolumeLabel(float value)
    {
        if (globalVolumeText != null) globalVolumeText.text = $"Global volume: {value:0.00}";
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
