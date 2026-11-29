using System.Collections;
using UnityEngine;

public class AtackBehaviour : MonoBehaviour
{
    private EnemyController _target;
    private float _speed;
    private int _damage;
    private Rigidbody2D _rigidBody;
    private bool _releasing;

    void Awake()
    {
        _rigidBody = GetComponent<Rigidbody2D>();
    }

    public void Init(EnemyController target, SOAtack SOAtack, int damage, bool isExplode)
    {
        _releasing = false;
        _rigidBody.linearVelocity = Vector2.zero;

        _target = target;
        if (_target != null)
        {
            _target.OnDeath += TargetDied;
        }
        _speed = SOAtack.Speed;
        _damage = damage;
        GetComponent<SpriteRenderer>().sprite = SOAtack.Sprite;
        Animator animator = GetComponent<Animator>();
        if (animator != null && SOAtack.Animation != null) animator.runtimeAnimatorController = SOAtack.Animation;
        if (isExplode)
        {
            animator.Play("ExplosionLata");
            StartCoroutine(ReleaseAfter(0.6f));
        }
    }

    private void TargetDied(EnemyController enemy)
    {
        enemy.OnDeath -= TargetDied;
        _target = null;
    }

    void FixedUpdate()
    {
        if (_releasing) return;
        if (_target == null)
        {
            StartCoroutine(ReleaseAfter(0.6f));
            return;
        }
        Vector2 direction = (_target.transform.position - transform.position).normalized;
        _rigidBody.linearVelocity = direction * _speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (_releasing) return;
        if (collision.TryGetComponent<EnemyController>(out EnemyController enemyScript))
        {
            if (enemyScript.Enemy.Type == SOEnemigos.EnemyType.Phantom) return;
            enemyScript.Damaged(_damage);
            Release();
        }
    }

    private IEnumerator ReleaseAfter(float time)
    {
        _releasing = true;
        yield return new WaitForSeconds(time);
        Release();
    }

    private void Release()
    {
        _releasing = true;
        if (_target != null)
        {
            _target.OnDeath -= TargetDied;
            _target = null;
        }
        gameObject.SetActive(false);
    }
}