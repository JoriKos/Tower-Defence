using System.IO;
using TMPro;
using UnityEngine;
using Newtonsoft.Json;
using System.Collections.Generic;
using UnityEditor.Overlays;

public class SaveAndLoadMaps : MonoBehaviour
{
    [SerializeField] private string _mapFileName, _mapFilePath;
    [SerializeField] private TMP_InputField _inputField;

    // Lists all saved maps, including custom maps.
    // Key (first string) = map's name (i.e., TestMap)
    // Value (second string) = json file location (i.e., Application.persistantDataPath/maps/TestMap.json)
    private Dictionary<string, string> _mapList = new Dictionary<string, string>();
    private string _mapListFile;

    // Map is stored in a two-dimensional array, each holds an int representing the tile type.
    // POSSIBLE TODO: Change size of map grid based on what the user wants to make, or create a map grid size at runtime.
    private int[,] _mapGrid = new int[10, 10];

    public int[,] MapGrid { get { return _mapGrid; } }

    private void Awake()
    {
        _mapList.Add("TestMap", Application.persistentDataPath + "/maps/" + "TestMap.json"); // First entry always the test map

        _mapListFile = Application.persistentDataPath + "/maps/MapList.json";

        // Set to dummy name at first.
        _mapFileName = "emptyFile";

        _mapGrid = ReadMapDataFromFile("TestMap");

        _mapList = GetMapListFromFile();

        if (_mapList == null)
            Debug.Log("No map list in files");
    }

    /// <summary>
    /// Get the map grid from a given map file.
    /// </summary>
    /// <param name="mapName">Map's file name</param>
    /// <returns>Map's grid in two-dimensional array</returns>
    public int[,] ReadMapDataFromFile(string mapName)
    {
        MapData mapDataFromFile;

        string loadedMap = File.ReadAllText(_mapList[mapName]);

        mapDataFromFile = JsonConvert.DeserializeObject<MapData>(loadedMap);

        return mapDataFromFile._map._mapGrid;
    }

    /// <summary>
    /// Saves a map to a file, adds it to the map list, exports the map list to file.
    /// </summary>
    /// <param name="mapData">Locally-saved map data to export</param>
    public void SaveMapToFile(MapData mapData)
    {
        string jsonData = JsonConvert.SerializeObject(mapData);

        File.WriteAllText(_mapFilePath, jsonData);

        // Save to map list, and export map list to file
        _mapList.Add(_mapFileName, _mapFilePath);
        ExportMapList();
    }

    /// <summary>
    /// Set the map name for the map currently being created.
    /// </summary>
    public void SetMapName()
    {
        // TODO: Set map file name visible in the map editor somewhere so the creator knows what the current name is.

        _mapFileName = _inputField.text;
        _mapFilePath = Application.persistentDataPath + "/maps/" + _mapFileName + ".json";

        // Change map name back to prevent accidental overriding on the new name. Shouldn't happen, but can't hurt.
        _mapFileName = "emptyFile";
    }

    /// <summary>
    /// Saves the map grid to local data. Used for UI events.
    /// </summary>
    public void SaveMapGridToFile()
    {
        MapData data = new();

        data._map._mapGrid = _mapGrid;

        SaveMapToFile(data);
    }

    /// <summary>
    /// Export the map list from local variable to local file
    /// </summary>
    private void ExportMapList()
    {
        string jsonData = JsonConvert.SerializeObject(_mapList);

        File.WriteAllText(_mapListFile, jsonData);
    }

    /// <summary>
    /// Import the map list from local file to local variable
    /// </summary>
    /// <returns>string string dictionary with map name, map file path Key Value pair</returns>
    private Dictionary<string, string> GetMapListFromFile()
    {
        if (!File.Exists(_mapListFile))
            return null; // No map list exists, but should ship with the game

        Dictionary<string,string> mapDataFromFile;

        string mapList = File.ReadAllText(_mapListFile);
        mapDataFromFile = JsonUtility.FromJson<Dictionary<string,string>>(mapList);

        return mapDataFromFile;
        
    }
}