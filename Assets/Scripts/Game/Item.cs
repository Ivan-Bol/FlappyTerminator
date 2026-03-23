using UnityEngine;

public abstract class Item : MonoBehaviour
{
    public abstract void Release();

    public virtual void Initialize(Vector3 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
    }    
}