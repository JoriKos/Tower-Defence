using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Save : MonoBehaviour
{
    [SerializeField] private Global _global;
    [SerializeField] private SaveData _saveData = new();
    public SaveData SaveData { get { return _saveData; } }
    private string _saveFilePath;

    public string SaveFilePath { get { return _saveFilePath; } }

    private void Awake()
    {
        _saveFilePath = Application.persistentDataPath + "/PlayerData.json";
    }

    private void OnApplicationQuit()
    {
        SaveToFile();
    }

    // Save data locally
    public void SaveGameData()
    {

        SaveToFile();
    }

    // Save to external file
    public void SaveToFile()
    {
        string jsonData = JsonUtility.ToJson(_saveData);

        File.WriteAllText(_saveFilePath, jsonData);
    }

    // Apply values in save file to game
    public void GetFromSaveFile()
    {
        if (!File.Exists(_saveFilePath))
            return;

        string loadedPlayerData = File.ReadAllText(_saveFilePath);
        _saveData = JsonUtility.FromJson<SaveData>(loadedPlayerData);
    }

    // Create first-time save file data
    public void CreateInitialData()
    {

    }

    // DEVONLY
    public void DisplaySaveData()
    {
 
    }
}