using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class Spawner<T> : MonoBehaviour where T : Item
{
    [SerializeField] protected T Prefab;
    [SerializeField] protected int MaxSize;
    [SerializeField] protected int Capacity;

    protected ObjectPool<T> Pool;
    protected List<T> Items;

    protected void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: () => Create(),
            actionOnGet: (item) => ActionOnGet(item),
            actionOnRelease: (item) => ActionOnRelease(item),
            actionOnDestroy: (item) => Destroy(item),
            collectionCheck: true,
            defaultCapacity: Capacity,
            maxSize: MaxSize);

        Items = new List<T>();
    }

    protected virtual T Create()
    {
        T item = Instantiate(Prefab);
        Items.Add(item);

        return item;
    }

    protected virtual void ActionOnGet(T item)
    {
        item.gameObject.SetActive(true);
    }

    protected virtual void ActionOnRelease(T item)
    {
        item.gameObject.SetActive(false);
    }

    public virtual void GetItem(Vector3 position, Quaternion rotation)
    {
        Pool.Get().Initialize(position, rotation);
    }

    protected virtual void ReleaseItem(T item)
    {
        Pool.Release(item);
    }

    public virtual void Reset()
    {
        for (int i = 0; i < Items.Count; i++)
            Items[i].Release();

        Pool.Clear();
    }
}