using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class TurretPlacementManager : MonoBehaviour
{
    [SerializeField] private Tilemap _tilemap;
    [SerializeField] private Tilemap[] _blockedTilemaps;
    [SerializeField] private InputActionReference _mousePosition;
    [SerializeField] private InputActionReference _mouseClick;
    [SerializeField] private GameObject _constructionPrefab;
    [SerializeField] private GameObject _placementMenu;
    [SerializeField] private GameObject _editMenu;
    [SerializeField] private float _menuSize = 3.5f;
    [SerializeField] private SOConstruction[] _firstLevels;
    [SerializeField] private Button _upgradeButton;
    [SerializeField] private Text _levelLabel;
    [SerializeField] private Text _upgradeLabel;
    [SerializeField] private GameManager _gameManager;
    [SerializeField] private AtackPool _atackPool;
    public event Action<int, int> OnMinePlaceOrUpgrade;
    private List<ConstructionBehaviour> _constructions = new List<ConstructionBehaviour>();
    public ConstructionBehaviour[] Constructions => _constructions.ToArray();
    private Vector3Int _selectedCell;
    private ConstructionBehaviour _selectedConstruction;
    private bool _clickPending;

    private int _mines;
    private int _lasers;
    private int _turrets;
    private int _bombs;
    public event Action<string> OnNotify;

    private void OnEnable()
    {
        _mouseClick.action.performed += OnClick;
        _mousePosition.action.Enable();
        _mouseClick.action.Enable();
    }

    private void OnDisable()
    {
        _mouseClick.action.performed -= OnClick;
        _mouseClick.action.Disable();
        _mousePosition.action.Disable();
        _clickPending = false;
    }

    private void OnClick(InputAction.CallbackContext context)
    {
        _clickPending = true;
    }

    void Start()
    {
        CloseMenus();
    }

    void Update()
    {
        if (!_clickPending)
        {
            return;
        }
        _clickPending = false;

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return; 
        }

        Vector2 mousePosition = _mousePosition.action.ReadValue<Vector2>();
        if (!Camera.main.pixelRect.Contains(mousePosition))
        {
            return;
        }
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mousePosition);
        Vector3Int cell = _tilemap.WorldToCell(mouseWorldPosition);
        SelectCell(cell);
    }

    private bool IsBorderCell(Vector3Int cell)
    {
        Camera cam = Camera.main;
        // primera y última casilla visibles (0.001/0.999 para no coger la de fuera si el borde cae justo en una línea)
        Vector3Int min = _tilemap.WorldToCell(cam.ViewportToWorldPoint(new Vector3(0.001f, 0.001f, 0f)));
        Vector3Int max = _tilemap.WorldToCell(cam.ViewportToWorldPoint(new Vector3(0.999f, 0.999f, 0f)));

        return cell.x <= min.x || cell.x >= max.x || cell.y <= min.y || cell.y >= max.y;
    }

    private bool IsBlocked(Vector3Int cell)
    {
        if (_tilemap.HasTile(cell)) return true;
        foreach (Tilemap layer in _blockedTilemaps)
        {
            if (layer.HasTile(cell)) return true;
        }
        return false;
    }

    public void SelectCell(Vector3Int cell)
    {
        CloseMenus();

        if (IsBorderCell(cell) || IsBlocked(cell))
        {
            return;
        }

        _selectedCell = cell;
        _selectedConstruction = null;
        foreach (ConstructionBehaviour construction in _constructions)
        {
            if (_tilemap.WorldToCell(construction.transform.position) == cell)
            {
                _selectedConstruction = construction;
                break;
            }
        }

        if (_selectedConstruction == null)
        {
            ShowMenu(_placementMenu);
        }
        else
        {
            _upgradeButton.interactable = _selectedConstruction.Level < 3;
            _levelLabel.text = "L." + _selectedConstruction.Level;
            ShowMenu(_editMenu);
        }
    }

    public void Place(int type)
    {
        SOConstruction.ConstructionType t = _firstLevels[type].Type;
        if (!HasRoom(t))
        {
            OnNotify?.Invoke("Max number of turret type: " + t);
        }else if (!_gameManager.TryBuyTurret(_firstLevels[type].Value))
        {
            OnNotify?.Invoke("Insufficient funds!");
        }
        else
        {
            GetCount(t,1);
            Vector3 position = _tilemap.GetCellCenterWorld(_selectedCell);
            GameObject newConstruction = Instantiate(_constructionPrefab, position, Quaternion.identity);
            ConstructionBehaviour construction = newConstruction.GetComponent<ConstructionBehaviour>();
            construction.SetPool(_atackPool);
            construction.Init(_firstLevels[type]);
            _constructions.Add(construction);
            if (construction.Construction.Type == SOConstruction.ConstructionType.Mine)
            {
                OnMinePlaceOrUpgrade?.Invoke(0,construction.Level);
            }
        }
        CloseMenus();
    }

    public void Upgrade()
    {
        if (_selectedConstruction == null || _selectedConstruction.Level == 3)
        {
            return;
        }
        if (_gameManager.TryBuyTurret(_selectedConstruction.Construction.Value*(_selectedConstruction.Level+1)))
        {
            int lastLevel = _selectedConstruction.Level;
            _selectedConstruction.Level++;
            _upgradeButton.interactable = _selectedConstruction.Level < 3;
            _levelLabel.text = "L." + _selectedConstruction.Level;
            if (_selectedConstruction.Construction.Type == SOConstruction.ConstructionType.Mine)
            {
                OnMinePlaceOrUpgrade?.Invoke(lastLevel,_selectedConstruction.Level);
            }
            CloseMenus();
        }
        else
        {
            OnNotify?.Invoke("Insufficient funds!");
            CloseMenus();
        }
    }

    public void Remove()
    {
        if (_selectedConstruction == null)
        {
            return;
        }
        GetCount(_selectedConstruction.Construction.Type,-1);
        _constructions.Remove(_selectedConstruction);
        if (_selectedConstruction.Construction.Type == SOConstruction.ConstructionType.Mine)
        {
            OnMinePlaceOrUpgrade?.Invoke(_selectedConstruction.Level, 0);
        }
        Destroy(_selectedConstruction.gameObject);
        CloseMenus();
    }

    public void CloseMenus()
    {
        _placementMenu.SetActive(false);
        _editMenu.SetActive(false);
        _selectedConstruction = null;
    }

    private void ShowMenu(GameObject menu)
    {
        if (menu == _editMenu)
        {
            if (_selectedConstruction.Level < 3)
            {
                _upgradeLabel.text = (_selectedConstruction.Construction.Value*(_selectedConstruction.Level+1))+"€";
            }
            else
            {
                _upgradeLabel.text = "NA";
            }
        }
        menu.transform.localScale = Vector3.one * (_menuSize / 100f);
        menu.transform.position = _tilemap.GetCellCenterWorld(_selectedCell);
        menu.SetActive(true);
    }

    public void LoadTurret(SaveData.ConstructionData constructionData)
    {
        GameObject newConstruction = Instantiate(_constructionPrefab, constructionData.position, Quaternion.identity);
        ConstructionBehaviour construction = newConstruction.GetComponent<ConstructionBehaviour>();
        construction.SetPool(_atackPool);
        construction.Init(GetConstructionByType(constructionData.type));
        construction.Level = constructionData.level;
        GetCount(construction.Construction.Type,1);
        _constructions.Add(construction);
        if (construction.Construction.Type == SOConstruction.ConstructionType.Mine)
        {
            OnMinePlaceOrUpgrade?.Invoke(0,construction.Level);
        }
    }

    private SOConstruction GetConstructionByType(SOConstruction.ConstructionType type)
    {
        foreach (SOConstruction soc in _firstLevels)
        {
            if (soc.Type == type)
            {
                return soc;
            }
        }
        return null;
    }

    private int GetCount(SOConstruction.ConstructionType type, int change = 0)
    {
        switch (type)
        {
            case SOConstruction.ConstructionType.Projectil: return _turrets += change;
            case SOConstruction.ConstructionType.Laser: return _lasers += change;
            case SOConstruction.ConstructionType.Mine: return _mines += change;
            case SOConstruction.ConstructionType.Bomb: return _bombs += change;
            default: return 0;
        }
    }

    private int GetLimit(SOConstruction.ConstructionType type)
    {
        switch (type)
        {
            case SOConstruction.ConstructionType.Projectil: return 10;
            case SOConstruction.ConstructionType.Laser: return 4;
            case SOConstruction.ConstructionType.Mine: return 5;
            case SOConstruction.ConstructionType.Bomb: return 4;
            default: return 0;
        }
    }

    private bool HasRoom(SOConstruction.ConstructionType type) => GetCount(type) < GetLimit(type);
}
