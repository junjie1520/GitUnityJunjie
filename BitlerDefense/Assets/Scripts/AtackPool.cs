using System.Collections.Generic;
using UnityEngine;

public class AtackPool : MonoBehaviour
{
    [SerializeField] private GameObject _atackPrefab;
    [SerializeField] private int _initialSize = 30;
    private List<AtackBehaviour> _pool = new List<AtackBehaviour>();

    void Awake()
    {
        for (int i = 0; i < _initialSize; i++) 
        {
            CreateAtack();
        }
    }

    private AtackBehaviour CreateAtack()
    {
        AtackBehaviour atack = Instantiate(_atackPrefab).GetComponent<AtackBehaviour>();
        atack.gameObject.SetActive(false);
        _pool.Add(atack);
        return atack;
    }

    public AtackBehaviour Get(Vector3 position)
    {
        AtackBehaviour atack = null;
        foreach (AtackBehaviour a in _pool)
        {
            if (!a.gameObject.activeSelf) { atack = a; break; }
        }
        if (atack == null) atack = CreateAtack();

        atack.transform.position = position;
        atack.gameObject.SetActive(true);
        return atack;
    }
}