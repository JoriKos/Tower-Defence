using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int _width, _height;
    [SerializeField] private Tile _selectedTile;
    [SerializeField] private List<GameObject> _tilePrefabs;
    [SerializeField] private int[,] _mapGrid;
    [SerializeField] private SaveAndLoadMaps _mapSaver;
    public Tile SelectedTile { set { _selectedTile = value; } get { return _selectedTile; } }

    private void Awake()
    {
        _mapGrid = _mapSaver.MapGrid;
        GenerateGrid();
    }

    private void GenerateGrid()
    {
        for (int x = 0; x < _width; x++)
        {
            for (int z = 0; z < _height; z++)
            {
                GameObject tilePrefab;

                tilePrefab = _tilePrefabs[_mapGrid[x, z]];

                GameObject newTile = Instantiate(tilePrefab, new Vector3(x, 0, z), Quaternion.identity);
                newTile.name = $"Tile {x} {z}";

                //Spawn as child
                newTile.transform.parent = transform;

                Tile mapTile = newTile.GetComponent<Tile>();
                mapTile.InitialiseTile();
            }
        }
    }
}
