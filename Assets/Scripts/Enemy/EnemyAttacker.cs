using System.Collections;
using UnityEngine;

public class EnemyAttacker : Attacker
{
    [SerializeField] private float _time;

    private void Start()
    {
        StartCoroutine(SpawnAttack());
    }

    private IEnumerator SpawnAttack()
    {
        var wait = new WaitForSeconds(_time);
        bool isWork = true;

        while (isWork)
        {
            Attack();

            yield return wait;
        }
    }
}