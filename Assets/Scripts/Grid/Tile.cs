using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public enum TileType
{
    Undefined, // Should never be this
    Standard,
    Path,
    Inaccessible
}

public class Tile : MonoBehaviour
{
    // Serialized
    [SerializeField] private Color _baseColour, _offsetColour, _overrideColour;
    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private GridManager _gridManager;
    [SerializeField] private TowerManager _towerManager;
    [SerializeField] private Transform _attachPoint;
    [SerializeField] private GameObject _currentTower;
    [SerializeField] private Economy _econ;
    [SerializeField] private bool _canPlaceOn;
    [SerializeField] private TileType _type;
    [SerializeField] private Global _global;

    // Private
    private bool _isOffSet;

    // Properties
    public TileType TType { get { return _type; } set { _type = value; } }

    private void Awake()
    {
        _gridManager = GameObject.Find("GridManager").GetComponent<GridManager>();
        _towerManager = GameObject.Find("TowerManager").GetComponent<TowerManager>();
        GameObject gameManagerObject = GameObject.Find("GameManager");
        _econ = gameManagerObject.GetComponent<Economy>();
        _global= gameManagerObject.GetComponent<Global>();
    }

    private void OnMouseOver()
    {
        _renderer.material.color = Color.yellow;
        _gridManager.SelectedTile = this;
    }

    private void OnMouseExit()
    {
        _gridManager.SelectedTile = null;
        _renderer.material.color = _isOffSet ? _offsetColour : _baseColour;
    }

    private void OnMouseDown() 
    { 
        // Left click -> place currently selected tower
        
        if (Input.GetMouseButtonDown(0))
        {
            //If a tower is selected, no tower has been placed, not hovering over a gameobject, and we have the money
            if (_towerManager.CurrentTower && !_currentTower && EventSystem.current.IsPointerOverGameObject() == false &&
                _econ.GetMoney() >= _econ.TowerCost[_towerManager.CurrentTower.name])
            {
                //Place tower and subtract money
                _currentTower = Instantiate(_towerManager.CurrentTower, _attachPoint.position, Quaternion.identity);
                _currentTower.name = _towerManager.CurrentTower.name;
                _econ.AddMoney(-_currentTower.GetComponent<TowerBase>().Value);
            }
            else //Replace with error of some kind
                return;
        }
    }

    public void InitialiseTile(bool isOffSet)
    {
        _baseColour = _global.TileColours[(double)_type];
        _offsetColour = _global.TileColours[(double)_type + 0.5];
        Debug.Log(_global.TileColours[(double)_type + 0.5]);
        Debug.Log(_offsetColour);

        _isOffSet = isOffSet;

        // TODO: Add override support
        _renderer.material.color = isOffSet ? _offsetColour : _baseColour;
    }
}
