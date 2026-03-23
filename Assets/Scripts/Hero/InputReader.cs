using UnityEngine;
using System;

public class InputReader : MonoBehaviour
{
    private const KeyCode FlyUpKey = KeyCode.Space;
    private const KeyCode AttackKey = KeyCode.Mouse1;

    public event Action FlyUpKeyPressed;
    public event Action AttackKeyPressed;

    private void Update()
    {
        if (Input.GetKeyDown(AttackKey))
            AttackKeyPressed?.Invoke();

        if (Input.GetKeyDown(FlyUpKey))
            FlyUpKeyPressed?.Invoke();
    }
}