using UnityEngine;
using UnityEngine.UI;
using System;

/// <summary>
/// Individual game card UI component
/// </summary>
public class GameCard : MonoBehaviour
{
    [SerializeField] private Text gameNameText;
    [SerializeField] private Text creatorText;
    [SerializeField] private Text playerCountText;
    [SerializeField] private Text ratingText;
    [SerializeField] private Image thumbnailImage;
    [SerializeField] private Button playButton;

    private GameData _gameData;

    public event Action<string> OnPlayClicked;

    private void OnEnable()
    {
        if (playButton != null)
        {
            playButton.onClick.AddListener(OnPlayButtonClicked);
        }
    }

    private void OnDisable()
    {
        if (playButton != null)
        {
            playButton.onClick.RemoveListener(OnPlayButtonClicked);
        }
    }

    /// <summary>
    /// Set game data and update UI
    /// </summary>
    public void SetGameData(GameData gameData)
    {
        _gameData = gameData;

        if (gameNameText != null) gameNameText.text = gameData.gameName;
        if (creatorText != null) creatorText.text = $"By {gameData.creator}";
        if (playerCountText != null) playerCountText.text = $"{gameData.playerCount} Players";
        if (ratingText != null) ratingText.text = $"⭐ {gameData.rating:F1}";

        Debug.Log($"[GameCard] Set game data: {gameData.gameName}");
    }

    /// <summary>
    /// Handle play button click
    /// </summary>
    private void OnPlayButtonClicked()
    {
        if (_gameData != null)
        {
            Debug.Log($"[GameCard] Play button clicked for: {_gameData.gameName}");
            OnPlayClicked?.Invoke(_gameData.gameId);
        }
    }
}
