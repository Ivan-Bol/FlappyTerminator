using UnityEngine;
using System;

[RequireComponent(typeof(Rigidbody2D))]
public class Enemy : Item
{
    [SerializeField] private Health _health;
    [SerializeField] private EnemyAttacker _attacker;

    public event Action<Enemy> EnemyDied;

    private void OnEnable()
    {
        _health.PersonDied += Release;
    }

    private void OnDisable()
    {
        _health.PersonDied -= Release;
    }

    public override void Release()
    {
        _attacker.Reset();
        _health.Reset();
        EnemyDied?.Invoke(this);
    }
}