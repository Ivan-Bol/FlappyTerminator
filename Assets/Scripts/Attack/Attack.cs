using UnityEngine;
using System;

public class Attack : Item
{
    [SerializeField] private float _damage;
    [SerializeField] private string _maskName;

    public event Action<Attack> AttackReleased;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer(_maskName) && collision.gameObject.TryGetComponent(out Health health))
        {
            health.TakeDamage(_damage);

            AttackReleased?.Invoke(this);
        }
    }

    public override void Release()
    {
        AttackReleased?.Invoke(this);
    }
}