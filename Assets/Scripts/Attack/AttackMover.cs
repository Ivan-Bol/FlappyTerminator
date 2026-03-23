using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AttackMover : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private Vector2 _direction;

    private void Update()
    {
        transform.Translate(_direction * _speed * Time.deltaTime);
    }
}