using UnityEngine;
using System;

public class Hero : MonoBehaviour
{
    [SerializeField] private HeroHealth _health;
    [SerializeField] private HeroAttacker _attacker;
    [SerializeField] private HeroMover _mover;

    public event Action HeroDied;

    private void OnEnable()
    {
        _health.PersonDied += CompleteGame;
    }

    private void OnDisable()
    {
        _health.PersonDied -= CompleteGame;
    }

    private void CompleteGame()
    {
        HeroDied?.Invoke();
    }

    public void Reset()
    {
        _mover.Reset();
        _attacker.Reset();
        _health.Reset();
    }
}