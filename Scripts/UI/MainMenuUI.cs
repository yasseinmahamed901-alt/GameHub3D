using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// Main Menu UI Manager - Handles all main menu interactions and navigation
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button discoverButton;
    [SerializeField] private Button createButton;
    [SerializeField] private Button avatarButton;
    [SerializeField] private Button friendsButton;
    [SerializeField] private Button inventoryButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button profileButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;

    // Panels
    [SerializeField] private CanvasGroup mainMenuPanel;
    [SerializeField] private CanvasGroup discoverPanel;
    [SerializeField] private CanvasGroup avatarPanel;
    [SerializeField] private CanvasGroup settingsPanel;

    // Featured games section
    [SerializeField] private ScrollRect featuredGamesScroll;
    [SerializeField] private Transform gameCardContainer;
    [SerializeField] private GameObject gameCardPrefab;

    // Continue playing section
    [SerializeField] private ScrollRect continuePlayingScroll;
    [SerializeField] private Transform continueGameContainer;

    // Player info display
    [SerializeField] private Text playerNameText;
    [SerializeField] private Text playerLevelText;
    [SerializeField] private Text playerCoinsText;
    [SerializeField] private Image playerAvatarImage;
    [SerializeField] private Slider playerXPSlider;

    // Animations
    private CanvasGroup _currentPanel;
    private float _panelAnimationDuration = 0.3f;

    private PlayerData _playerData;
    private List<GameData> _featuredGames = new List<GameData>();
    private List<GameHistory> _continuePlayingGames = new List<GameHistory>();

    private void Start()
    {
        Debug.Log("[MainMenuUI] Starting Main Menu");
        
        // Get player data
        _playerData = GameManager.Instance.PlayerData;
        if (_playerData == null)
        {
            Debug.LogError("[MainMenuUI] Player data not found!");
            return;
        }

        // Setup button listeners
        SetupButtonListeners();

        // Update UI with player data
        UpdatePlayerInfo();

        // Load featured games
        LoadFeaturedGames();

        // Load continue playing games
        LoadContinuePlayingGames();

        // Show main menu panel
        ShowPanel(mainMenuPanel);
    }

    /// <summary>
    /// Setup all button click listeners
    /// </summary>
    private void SetupButtonListeners()
    {
        playButton.onClick.AddListener(OnPlayClicked);
        discoverButton.onClick.AddListener(OnDiscoverClicked);
        createButton.onClick.AddListener(OnCreateClicked);
        avatarButton.onClick.AddListener(OnAvatarClicked);
        friendsButton.onClick.AddListener(OnFriendsClicked);
        inventoryButton.onClick.AddListener(OnInventoryClicked);
        shopButton.onClick.AddListener(OnShopClicked);
        profileButton.onClick.AddListener(OnProfileClicked);
        settingsButton.onClick.AddListener(OnSettingsClicked);
        quitButton.onClick.AddListener(OnQuitClicked);

        Debug.Log("[MainMenuUI] Button listeners setup completed");
    }

    /// <summary>
    /// Update player info display
    /// </summary>
    private void UpdatePlayerInfo()
    {
        playerNameText.text = _playerData.displayName;
        playerLevelText.text = $"Level {_playerData.level}";
        playerCoinsText.text = _playerData.coins.ToString();
        playerXPSlider.value = _playerData.xp / _playerData.totalXpRequired;

        Debug.Log($"[MainMenuUI] Updated player info: {_playerData.displayName}, Level: {_playerData.level}");
    }

    /// <summary>
    /// Load featured games (placeholder data for now)
    /// </summary>
    private void LoadFeaturedGames()
    {
        // This will be populated with actual game data from server
        GameData[] featuredGameList = new GameData[]
        {
            new GameData { gameId = "1", gameName = "Obstacle Course", playerCount = 42, rating = 4.5f, creator = "Admin" },
            new GameData { gameId = "2", gameName = "Racing Championship", playerCount = 128, rating = 4.7f, creator = "Admin" },
            new GameData { gameId = "3", gameName = "Survival Arena", playerCount = 67, rating = 4.3f, creator = "Admin" },
            new GameData { gameId = "4", gameName = "Hide & Seek", playerCount = 89, rating = 4.6f, creator = "Admin" }
        };

        _featuredGames.Clear();
        foreach (var game in featuredGameList)
        {
            _featuredGames.Add(game);
            CreateGameCard(game, gameCardContainer);
        }

        Debug.Log($"[MainMenuUI] Loaded {_featuredGames.Count} featured games");
    }

    /// <summary>
    /// Load continue playing games from game history
    /// </summary>
    private void LoadContinuePlayingGames()
    {
        _continuePlayingGames.Clear();
        
        // Get last 5 games from history
        for (int i = Mathf.Max(0, _playerData.gameHistory.Count - 5); i < _playerData.gameHistory.Count; i++)
        {
            _continuePlayingGames.Add(_playerData.gameHistory[i]);
        }

        Debug.Log($"[MainMenuUI] Loaded {_continuePlayingGames.Count} games to continue playing");
    }

    /// <summary>
    /// Create a game card UI element
    /// </summary>
    private void CreateGameCard(GameData gameData, Transform parent)
    {
        GameObject cardInstance = Instantiate(gameCardPrefab, parent);
        GameCard gameCard = cardInstance.GetComponent<GameCard>();
        
        if (gameCard != null)
        {
            gameCard.SetGameData(gameData);
            gameCard.OnPlayClicked += (id) => PlayGame(id);
            Debug.Log($"[MainMenuUI] Created game card for: {gameData.gameName}");
        }
    }

    /// <summary>
    /// Show a panel with fade animation
    /// </summary>
    private void ShowPanel(CanvasGroup panel)
    {
        if (_currentPanel != null)
        {
            StartCoroutine(FadeOutPanel(_currentPanel));
        }

        _currentPanel = panel;
        StartCoroutine(FadeInPanel(panel));
    }

    /// <summary>
    /// Fade in panel
    /// </summary>
    private System.Collections.IEnumerator FadeInPanel(CanvasGroup panel)
    {
        panel.alpha = 0f;
        panel.gameObject.SetActive(true);
        
        float elapsedTime = 0f;
        while (elapsedTime < _panelAnimationDuration)
        {
            elapsedTime += Time.deltaTime;
            panel.alpha = Mathf.Clamp01(elapsedTime / _panelAnimationDuration);
            yield return null;
        }
        
        panel.alpha = 1f;
    }

    /// <summary>
    /// Fade out panel
    /// </summary>
    private System.Collections.IEnumerator FadeOutPanel(CanvasGroup panel)
    {
        float elapsedTime = 0f;
        while (elapsedTime < _panelAnimationDuration)
        {
            elapsedTime += Time.deltaTime;
            panel.alpha = 1f - Mathf.Clamp01(elapsedTime / _panelAnimationDuration);
            yield return null;
        }
        
        panel.alpha = 0f;
        panel.gameObject.SetActive(false);
    }

    // Button click handlers
    private void OnPlayClicked()
    {
        Debug.Log("[MainMenuUI] Play clicked - Loading hub world");
        GameManager.Instance.ChangeGameState(GameManager.GameState.InHub);
        GameManager.Instance.LoadScene("GameHub");
    }

    private void OnDiscoverClicked()
    {
        Debug.Log("[MainMenuUI] Discover clicked");
        ShowPanel(discoverPanel);
    }

    private void OnCreateClicked()
    {
        Debug.Log("[MainMenuUI] Create clicked");
        GameManager.Instance.ChangeGameState(GameManager.GameState.BuildMode);
        GameManager.Instance.LoadScene("BuildMode");
    }

    private void OnAvatarClicked()
    {
        Debug.Log("[MainMenuUI] Avatar clicked");
        ShowPanel(avatarPanel);
    }

    private void OnFriendsClicked()
    {
        Debug.Log("[MainMenuUI] Friends clicked");
        // TODO: Show friends panel
    }

    private void OnInventoryClicked()
    {
        Debug.Log("[MainMenuUI] Inventory clicked");
        // TODO: Show inventory panel
    }

    private void OnShopClicked()
    {
        Debug.Log("[MainMenuUI] Shop clicked");
        // TODO: Show shop panel
    }

    private void OnProfileClicked()
    {
        Debug.Log("[MainMenuUI] Profile clicked");
        // TODO: Show profile panel
    }

    private void OnSettingsClicked()
    {
        Debug.Log("[MainMenuUI] Settings clicked");
        ShowPanel(settingsPanel);
    }

    private void OnQuitClicked()
    {
        Debug.Log("[MainMenuUI] Quit clicked");
        GameManager.Instance.QuitGame();
    }

    /// <summary>
    /// Play a specific game
    /// </summary>
    private void PlayGame(string gameId)
    {
        Debug.Log($"[MainMenuUI] Playing game: {gameId}");
        GameManager.Instance.ChangeGameState(GameManager.GameState.InGame);
        GameManager.Instance.LoadScene("Game");
    }
}

/// <summary>
/// Game data structure
/// </summary>
[System.Serializable]
public class GameData
{
    public string gameId;
    public string gameName;
    public string description;
    public string creator;
    public int playerCount;
    public float rating;
    public int likes;
    public string thumbnailUrl;
    public string genre;
}
