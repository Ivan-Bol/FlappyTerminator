using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] protected float MaxValue;

    protected bool IsDie;
    protected float CurrentValue;

    public event Action PersonDied;

    protected virtual void Start()
    {
        Reset();
    }

    public virtual void TakeDamage(float damage)
    {
        if (IsDie == false)
        {
            CurrentValue = Mathf.Clamp(CurrentValue - Mathf.Abs(damage), 0, MaxValue);

            if (CurrentValue == 0)
                Die();
        }
    }

    protected virtual void Die()
    {
        IsDie = true;
        PersonDied?.Invoke();
    }

    public virtual void Reset()
    {
        CurrentValue = MaxValue;
        IsDie = false;
    }
}