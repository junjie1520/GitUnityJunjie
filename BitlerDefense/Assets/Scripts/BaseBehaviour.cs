using System;
using UnityEngine;

public class BaseBehaviour : MonoBehaviour
{
    [SerializeField] private Transform _pivot;
    private float _fullScaleX;
    public event Action<bool> OnBaseDestroyed;
    private int _hp = 10;
    public int HP
    {
        get{return _hp;}
        set{
            _hp = value;
            ChangeBar();
            }
    }

    void Awake()
    {
        _fullScaleX = _pivot.localScale.x;
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (_hp <= 0) return;
        _hp-=collision.gameObject.GetComponent<EnemyController>().Enemy.Damage;
        ChangeBar();
        if (_hp <= 0) OnBaseDestroyed?.Invoke(false);
        collision.gameObject.GetComponent<EnemyController>().Damaged(999);
    }

    private void ChangeBar()
    {
        Vector3 scale = _pivot.localScale;
        scale.x = _fullScaleX * Mathf.Max(0f, (float)_hp / 10);
        _pivot.localScale = scale;
    }
}
