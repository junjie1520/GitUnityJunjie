using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Serializable]
    public struct Wave
    {
        public float _cooldown;
        public List<SOEnemigos> _wave;
    }
    private SpawnerEnemy _spawner;
    [SerializeField]
    private List<Wave> _waves;
    public event Action<bool> OnLevelComplete;
    public event Action<int,int> OnWaveChanged;
    public event Action<int> OnWaveComplete;
    private int _alive;
    private bool _spawnFinish;
    private int _countdown = 10;
    private int _waveNum = 0;

    void Awake()
    {
        _spawner = GetComponent<SpawnerEnemy>();
    }

    public void StartWave(int wavenum)
    {
        _waveNum = wavenum;
        OnWaveChanged?.Invoke(_waveNum+1, _waves.Count);
        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        while (_countdown != 0)
        {
            yield return new WaitForSeconds(1f);
            _countdown--;
        }
        for (;_waveNum != _waves.Count;_waveNum++)
        {
            foreach (var enemy in _waves[_waveNum]._wave)
            {
                EnemyController e = _spawner.Spawn(enemy);
                _alive++;
                e.OnDeath += EnemyDeath;
                yield return new WaitForSeconds(_waves[_waveNum]._cooldown);
            }
            while (_alive != 0)
            {
                yield return new WaitForSeconds(1f);
            }
            yield return new WaitForSeconds(5f);
            OnWaveComplete?.Invoke(_waveNum + 1);
            if (_waveNum + 1 < _waves.Count) OnWaveChanged?.Invoke(_waveNum + 2, _waves.Count);
        }
        _spawnFinish = true;
        CheckEnd();
    }

    private void EnemyDeath(EnemyController e)
    {
        e.OnDeath -= EnemyDeath;
        _alive--;
        CheckEnd();
    }

    private void CheckEnd()
    {
        if (_spawnFinish && _alive == 0)
        {
            OnLevelComplete?.Invoke(true);
        }
    }
}
