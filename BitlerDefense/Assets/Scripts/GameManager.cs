using System;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private BaseBehaviour _base;
    [SerializeField] private TurretPlacementManager _tpManager;
    [SerializeField] private DataSaveLoad _dataSaveLoader;
    private int _money;
    private int MinesL1;
    private int MinesL2;
    private int MinesL3;
    private bool _levelEnded;
    public event Action<int> OnMoneyChange;
    public event Action<string> OnGameSaveLoad;
    public event Action<bool> OnGameEnd;
    
    void Start()
    {
        if (_dataSaveLoader.HasSave())
        {
            SaveData saveData = _dataSaveLoader.Load();
            Load(saveData);
        }
        else
        {
            Init();
        }
    }
    void OnEnable() 
    {
        _waveManager.OnWaveComplete += SaveStatus;
        _waveManager.OnLevelComplete += LevelEnd; 
        _base.OnBaseDestroyed += LevelEnd;
        _tpManager.OnMinePlaceOrUpgrade += MinePlacedOrUpgraded;
    }
    void OnDisable() 
    { 
        _waveManager.OnWaveComplete -= SaveStatus;
        _waveManager.OnLevelComplete -= LevelEnd; 
        _base.OnBaseDestroyed -= LevelEnd;
        _tpManager.OnMinePlaceOrUpgrade -= MinePlacedOrUpgraded;
    }
    private void Load(SaveData data)
    {
        OnGameSaveLoad?.Invoke("Game Loaded!");
        Time.timeScale = 1f;
        _waveManager.StartWave(data.wave);
        _base.HP = data.HPBase;
        _money = data.money;
        foreach(SaveData.ConstructionData constructionData in data.constructionDatas)
        {
            _tpManager.LoadTurret(constructionData);
        }
        OnMoneyChange?.Invoke(_money);
        StartCoroutine(AddMoney());
    }
    private void Init()
    {
        MinesL1 = 0;
        MinesL2 = 0;
        MinesL3 = 0;
        Time.timeScale = 1f;
        _waveManager.StartWave(0);
        _money = 30;
        OnMoneyChange?.Invoke(_money);
        StartCoroutine(AddMoney());
    }

    private IEnumerator AddMoney()
    {
        _money += 5 + (MinesL1*5) + (MinesL2*6) + (MinesL3*7);
        OnMoneyChange?.Invoke(_money);
        yield return new WaitForSeconds(3f);
        StartCoroutine(AddMoney());
    }

    public bool TryBuyTurret(int value)
    {
        if (_money < value) return false;
        _money -= value;
        OnMoneyChange?.Invoke(_money);
        return true;
    }

    private void LevelEnd(bool win)
    {
        if (_levelEnded) return;
        _levelEnded = true;
        Time.timeScale = 0f;
        _dataSaveLoader.Delete();
        StopAllCoroutines();
        OnGameEnd?.Invoke(win);
    }

    private void MinePlacedOrUpgraded(int oldLevel, int newLevel)
    {
        if (oldLevel == 0 && newLevel == 1)
        {
            MinesL1++;
        }else if (oldLevel == 0 && newLevel == 2)
        {
            MinesL2++;
        }else if (oldLevel == 0 && newLevel == 3)
        {
            MinesL3++;
        }else if (oldLevel == 1 && newLevel == 2)
        {
            MinesL1--;
            MinesL2++;
        }else if (oldLevel == 2 && newLevel == 3)
        {
            MinesL2--;
            MinesL3++;
        }else if (oldLevel == 1 && newLevel == 0)
        {
            MinesL1--;
        }else if (oldLevel == 2 && newLevel == 0)
        {
            MinesL2--;
        }else if (oldLevel == 3 && newLevel == 0)
        {
            MinesL3--;
        }
    }

    private void SaveStatus(int wave)
    {
        _dataSaveLoader.Save(new SaveData(_tpManager.Constructions, _base.HP,
        _money, wave));
        OnGameSaveLoad?.Invoke("Game Saved!");
    }
}
