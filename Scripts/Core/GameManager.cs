using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;

/// <summary>
/// Central game manager using Singleton pattern.
/// Handles scene management, game initialization, and global events.
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("GameManager");
                    _instance = go.AddComponent<GameManager>();
                }
            }
            return _instance;
        }
    }

    // Events
    public static event Action<string> OnSceneChangeRequested;
    public static event Action<string> OnGameStateChanged;
    public static event Action OnPlayerInitialized;

    // Game States
    public enum GameState
    {
        MainMenu,
        Loading,
        InGame,
        Paused,
        InHub,
        BuildMode
    }

    private GameState _currentState = GameState.MainMenu;
    public GameState CurrentState => _currentState;

    // Player data
    private PlayerData _playerData;
    public PlayerData PlayerData => _playerData;

    // Configuration
    [SerializeField] private float volumeMaster = 1f;
    [SerializeField] private float volumeMusic = 0.7f;
    [SerializeField] private float volumeSFX = 0.8f;

    private bool _isInitialized = false;

    private void Awake()
    {
        // Singleton implementation
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        InitializeGame();
    }

    private void Start()
    {
        Debug.Log("[GameManager] Game started");
    }

    /// <summary>
    /// Initialize the game and load player data
    /// </summary>
    private void InitializeGame()
    {
        Debug.Log("[GameManager] Initializing game...");
        
        // Load player data from storage
        _playerData = PlayerDataManager.LoadPlayerData();
        
        if (_playerData == null)
        {
            Debug.Log("[GameManager] No existing player data found. Creating new player.");
            _playerData = new PlayerData();
        }
        else
        {
            Debug.Log($"[GameManager] Loaded player: {_playerData.displayName}");
        }

        // Initialize audio settings
        SetVolume(volumeMaster, volumeMusic, volumeSFX);

        _isInitialized = true;
        OnPlayerInitialized?.Invoke();
    }

    /// <summary>
    /// Change the current game state
    /// </summary>
    public void ChangeGameState(GameState newState)
    {
        if (_currentState == newState)
            return;

        _currentState = newState;
        Debug.Log($"[GameManager] Game state changed to: {newState}");
        OnGameStateChanged?.Invoke(newState.ToString());
    }

    /// <summary>
    /// Request scene change
    /// </summary>
    public void LoadScene(string sceneName)
    {
        Debug.Log($"[GameManager] Loading scene: {sceneName}");
        ChangeGameState(GameState.Loading);
        OnSceneChangeRequested?.Invoke(sceneName);
        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// Load scene asynchronously
    /// </summary>
    public void LoadSceneAsync(string sceneName)
    {
        Debug.Log($"[GameManager] Loading scene asynchronously: {sceneName}");
        ChangeGameState(GameState.Loading);
        StartCoroutine(LoadSceneAsyncCoroutine(sceneName));
    }

    private System.Collections.IEnumerator LoadSceneAsyncCoroutine(string sceneName)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        
        while (!operation.isDone)
        {
            Debug.Log($"[GameManager] Loading progress: {operation.progress * 100}%");
            yield return null;
        }

        Debug.Log($"[GameManager] Scene loaded: {sceneName}");
    }

    /// <summary>
    /// Set game volume levels
    /// </summary>
    public void SetVolume(float master, float music, float sfx)
    {
        volumeMaster = Mathf.Clamp01(master);
        volumeMusic = Mathf.Clamp01(music);
        volumeSFX = Mathf.Clamp01(sfx);

        Debug.Log($"[GameManager] Volume set - Master: {master}, Music: {music}, SFX: {sfx}");
    }

    /// <summary>
    /// Pause the game
    /// </summary>
    public void PauseGame()
    {
        ChangeGameState(GameState.Paused);
        Time.timeScale = 0f;
        Debug.Log("[GameManager] Game paused");
    }

    /// <summary>
    /// Resume the game
    /// </summary>
    public void ResumeGame()
    {
        if (_currentState != GameState.Paused)
            return;

        ChangeGameState(GameState.InGame);
        Time.timeScale = 1f;
        Debug.Log("[GameManager] Game resumed");
    }

    /// <summary>
    /// Quit the game
    /// </summary>
    public void QuitGame()
    {
        Debug.Log("[GameManager] Quitting game");
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public bool IsInitialized => _isInitialized;
}
