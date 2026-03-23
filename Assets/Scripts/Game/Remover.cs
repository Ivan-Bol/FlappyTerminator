using UnityEngine;

public class Remover : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Attack attack))
        {
            attack.Release();
        }
        else if (collision.gameObject.TryGetComponent(out Enemy enemy))
        {
            enemy.Release();
        }
    }
}