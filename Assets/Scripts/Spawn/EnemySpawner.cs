using System.Collections;
using UnityEngine;

public class EnemySpawner : Spawner<Enemy>
{
    [SerializeField] private float _minCoordinateY;
    [SerializeField] private float _maxCoordinateY;
    [SerializeField] private float _time;

    private void Start()
    {
        StartCoroutine(SpawnEnemy());
    }

    protected override void ActionOnGet(Enemy enemy)
    {
        base.ActionOnGet(enemy);
        enemy.EnemyDied += ReleaseItem;
    }

    protected override void ActionOnRelease(Enemy enemy)
    {
        base.ActionOnRelease(enemy);
        enemy.EnemyDied -= ReleaseItem;
    }

    private IEnumerator SpawnEnemy()
    {
        var wait = new WaitForSeconds(_time);
        bool isWork = true;

        while (isWork)
        {
            GetItem(GeneratePosition(), transform.rotation);

            yield return wait;
        }
    }

    private Vector3 GeneratePosition()
    {
        float spawnPositionY = Random.Range(_minCoordinateY, _maxCoordinateY + 1);

        return new Vector3(transform.position.x, spawnPositionY, transform.position.z);
    }
}