using UnityEngine;

public class HeroTracker : MonoBehaviour
{
    [SerializeField] private Hero _hero;
    [SerializeField] private float _offset;

    private void Update()
    {
        Vector3 position = transform.position;
        position.x = _hero.transform.position.x + _offset;
        transform.position = position;
    }
}