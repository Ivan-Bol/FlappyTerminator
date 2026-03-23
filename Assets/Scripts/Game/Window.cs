using System;
using UnityEngine;
using UnityEngine.UI;

public class Window : MonoBehaviour
{
    [SerializeField] private CanvasGroup _group;
    [SerializeField] private Button _button;

    public event Action ButtonClicked;

    private void OnEnable()
    {
        _button.onClick.AddListener(OnButtonClick);
    }

    private void OnDisable()
    {
        _button.onClick.RemoveListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        ButtonClicked?.Invoke();
    }

    public void Close()
    {
        _group.alpha = 0f;
        _button.interactable = false;
    }

    public void Open()
    {
        _group.alpha = 1;
        _button.interactable = true;
    }
}