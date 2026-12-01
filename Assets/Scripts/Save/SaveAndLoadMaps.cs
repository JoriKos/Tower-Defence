using System.IO;
using TMPro;
using UnityEngine;
using Newtonsoft.Json;

public class SaveAndLoadMaps : MonoBehaviour
{
    [SerializeField] private string _mapFileName, _mapFilePath;
    [SerializeField] private TMP_InputField _inputField;
    
    // Map is stored in a two-dimensional array, each holds an int representing the tile type.
    // POSSIBLE TODO: Change size of map grid based on what the user wants to make, or create a map grid at runtime.
    private int[,] _mapGrid = new int[10, 10];

    private void Awake()
    {
        // Set to dummy name at first.
        _mapFileName = "emptyFile";

        // Fill array with standard tiles at first
        for (int i = 0; i < _mapGrid.GetLength(0); i++)
        {
            for (int j = 0; j < _mapGrid.GetLength(1); j++)
            {
                _mapGrid[i, j] = (int)TileType.Standard;
            }
        }
    }

    public int[,] GetMapGrid()
    {
        return _mapGrid;
    }

    public void ReadMapDataFromFile(MapData mapData)
    {
        _mapGrid = mapData._map._mapGrid;
    }

    public void SaveMapToFile(MapData mapData)
    {
        string jsonData = JsonConvert.SerializeObject(mapData);

        File.WriteAllText(_mapFilePath, jsonData);
    }

    public void SetMapName()
    {
        _mapFileName = _inputField.text;
        _mapFilePath = Application.persistentDataPath + "/" + _mapFileName + ".json";

        // Change map name back to prevent accidental overriding on the new name. Shouldn't happen, but can't hurt.
        _mapFileName = "emptyFile";
    }

    public void SaveMapGridToData()
    {
        MapData data = new();

        data._map._mapGrid = _mapGrid;

        SaveMapToFile(data);
    }
}