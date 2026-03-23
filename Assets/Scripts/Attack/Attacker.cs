using UnityEngine;

public class Attacker : MonoBehaviour
{
    [SerializeField] protected AttackSpawner AttackSpawner;

    protected virtual void Attack()
    {
        AttackSpawner.GetItem(transform.position, transform.rotation);
    }

    public virtual void Reset()
    {
        AttackSpawner.Reset();
    }
}