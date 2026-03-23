using UnityEngine;

public class HeroHealth : Health
{
    [SerializeField] private CollisionDetector _detector;

    private void OnEnable()
    {
        _detector.CollisionDetected += Die;
    }

    private void OnDisable()
    {
        _detector.CollisionDetected -= Die;
    }
}