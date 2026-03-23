using UnityEngine;

public class HeroAttacker : Attacker
{
    [SerializeField] private InputReader _inputReader;

    private void OnEnable()
    {
        _inputReader.AttackKeyPressed += Attack;
    }

    private void OnDisable()
    {
        _inputReader.AttackKeyPressed -= Attack;
    }
}