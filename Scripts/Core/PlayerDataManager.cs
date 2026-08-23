using UnityEngine;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// Manages player data persistence using JSON serialization
/// </summary>
public static class PlayerDataManager
{
    private const string SAVE_FOLDER = "PlayerData";
    private const string PLAYER_DATA_FILE = "player_data.json";
    private const string BACKUP_FOLDER = "Backups";

    /// <summary>
    /// Save player data to disk
    /// </summary>
    public static void SavePlayerData(PlayerData playerData)
    {
        if (playerData == null)
        {
            Debug.LogError("[PlayerDataManager] Cannot save null player data");
            return;
        }

        try
        {
            // Create save folder if it doesn't exist
            string savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
            if (!Directory.Exists(savePath))
            {
                Directory.CreateDirectory(savePath);
            }

            // Create backup before saving new data
            CreateBackup(savePath);

            // Serialize player data to JSON
            string json = JsonUtility.ToJson(playerData, true);
            
            // Save to file
            string filePath = Path.Combine(savePath, PLAYER_DATA_FILE);
            File.WriteAllText(filePath, json);

            Debug.Log($"[PlayerDataManager] Player data saved to: {filePath}");
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[PlayerDataManager] Error saving player data: {ex.Message}");
        }
    }

    /// <summary>
    /// Load player data from disk
    /// </summary>
    public static PlayerData LoadPlayerData()
    {
        try
        {
            string savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
            string filePath = Path.Combine(savePath, PLAYER_DATA_FILE);

            // Check if file exists
            if (!File.Exists(filePath))
            {
                Debug.Log("[PlayerDataManager] No save file found");
                return null;
            }

            // Read and deserialize JSON
            string json = File.ReadAllText(filePath);
            PlayerData playerData = JsonUtility.FromJson<PlayerData>(json);

            Debug.Log($"[PlayerDataManager] Player data loaded from: {filePath}");
            return playerData;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[PlayerDataManager] Error loading player data: {ex.Message}");
            return null;
        }
    }

    /// <summary>
    /// Create a backup of current save file
    /// </summary>
    private static void CreateBackup(string savePath)
    {
        try
        {
            string backupPath = Path.Combine(savePath, BACKUP_FOLDER);
            if (!Directory.Exists(backupPath))
            {
                Directory.CreateDirectory(backupPath);
            }

            string sourceFile = Path.Combine(savePath, PLAYER_DATA_FILE);
            if (File.Exists(sourceFile))
            {
                string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string backupFile = Path.Combine(backupPath, $"player_data_{timestamp}.json");
                File.Copy(sourceFile, backupFile, true);
                Debug.Log($"[PlayerDataManager] Backup created: {backupFile}");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"[PlayerDataManager] Error creating backup: {ex.Message}");
        }
    }

    /// <summary>
    /// Delete player data
    /// </summary>
    public static void DeletePlayerData()
    {
        try
        {
            string savePath = Path.Combine(Application.persistentDataPath, SAVE_FOLDER);
            string filePath = Path.Combine(savePath, PLAYER_DATA_FILE);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Debug.Log("[PlayerDataManager] Player data deleted");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[PlayerDataManager] Error deleting player data: {ex.Message}");
        }
    }

    /// <summary>
    /// Get save file path
    /// </summary>
    public static string GetSaveFilePath()
    {
        return Path.Combine(Application.persistentDataPath, SAVE_FOLDER, PLAYER_DATA_FILE);
    }
}
