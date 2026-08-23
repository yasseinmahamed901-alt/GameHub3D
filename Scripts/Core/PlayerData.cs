using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// Player data structure - holds all player information
/// </summary>
[System.Serializable]
public class PlayerData
{
    public string playerId = System.Guid.NewGuid().ToString();
    public string username = "Player";
    public string displayName = "Player";
    public string profilePictureUrl = "";
    
    // Avatar data
    public AvatarData avatarData = new AvatarData();
    
    // Currency and progression
    public int coins = 0;
    public int level = 1;
    public float xp = 0f;
    public int totalXpRequired = 100;
    
    // Friends list
    public List<string> friends = new List<string>();
    public List<string> friendRequests = new List<string>();
    
    // Inventory
    public InventoryData inventory = new InventoryData();
    
    // Created games
    public List<string> createdGameIds = new List<string>();
    
    // Settings
    public PlayerSettings settings = new PlayerSettings();
    
    // Game history
    public List<GameHistory> gameHistory = new List<GameHistory>();
    
    // Timestamps
    public long createdAt = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public long lastLoginAt = System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
}

/// <summary>
/// Avatar customization data
/// </summary>
[System.Serializable]
public class AvatarData
{
    public string skinColor = "#F4A460"; // Sandy brown
    public int hairStyle = 0;
    public string hairColor = "#000000";
    public string shirtColor = "#0066CC";
    public string pantsColor = "#333333";
    public string shoesColor = "#000000";
    
    // Accessories
    public List<string> equippedAccessories = new List<string>();
    public List<string> equippedEmotes = new List<string>();
    public string animationStyle = "default";
}

/// <summary>
/// Inventory data
/// </summary>
[System.Serializable]
public class InventoryData
{
    public List<InventoryItem> clothing = new List<InventoryItem>();
    public List<InventoryItem> accessories = new List<InventoryItem>();
    public List<InventoryItem> emotes = new List<InventoryItem>();
    public List<InventoryItem> animations = new List<InventoryItem>();
}

/// <summary>
/// Individual inventory item
/// </summary>
[System.Serializable]
public class InventoryItem
{
    public string itemId;
    public string itemName;
    public string itemType; // clothing, accessory, emote, animation
    public int quantity = 1;
    public bool isEquipped = false;
}

/// <summary>
/// Player settings
/// </summary>
[System.Serializable]
public class PlayerSettings
{
    public bool musicEnabled = true;
    public bool sfxEnabled = true;
    public float masterVolume = 1f;
    public float musicVolume = 0.7f;
    public float sfxVolume = 0.8f;
    public bool showChatMessages = true;
    public bool allowFriendRequests = true;
    public bool allowPrivateMessages = true;
}

/// <summary>
/// Game history entry
/// </summary>
[System.Serializable]
public class GameHistory
{
    public string gameId;
    public string gameName;
    public long playedAt;
    public float playDuration; // in seconds
    public int score = 0;
    public bool won = false;
}
