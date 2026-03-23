using UnityEngine;
using System;

public class CollisionDetector : MonoBehaviour
{
    public event Action CollisionDetected;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent<Ground>(out _))
            CollisionDetected?.Invoke();
    }
}