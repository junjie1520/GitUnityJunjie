using System.Collections.Generic;
using UnityEngine;

public class SpawnerEnemy : MonoBehaviour
{
    [SerializeField]
    private GameObject _enemyPrefab;
    [SerializeField] private int _initialSize = 25;
    private List<EnemyController> _pool = new List<EnemyController>();
    void Awake()
    {
        for (int i = 0; i != _initialSize; i++)
        {
            CreateEnemy();
        }
    }
    private EnemyController CreateEnemy()
    {
        EnemyController enemy = Instantiate(_enemyPrefab, transform.position, Quaternion.identity).GetComponent<EnemyController>();
        enemy.gameObject.SetActive(false);
        _pool.Add(enemy);
        return enemy;
    }
    private EnemyController GetFreeEnemy()
    {
        foreach (EnemyController enemy in _pool)
        {
            if (!enemy.gameObject.activeSelf) return enemy;
        }
        return CreateEnemy();
    }
    public EnemyController Spawn(SOEnemigos enemyType)
    {

        EnemyController enemy = GetFreeEnemy();
        enemy.transform.position = transform.position;
        enemy.gameObject.SetActive(true);
        enemy.Inicializar(enemyType);
        return enemy;
    }
}
