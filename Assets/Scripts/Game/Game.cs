using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Hero _hero;
    [SerializeField] private Window _startWindow;
    [SerializeField] private Window _endWindow;
    [SerializeField] private EnemySpawner _enemySpawner;

    private void Awake()
    {
        Time.timeScale = 0;
        _startWindow.Open();
    }

    private void OnEnable()
    {
        _hero.HeroDied += GameOver;
        _startWindow.ButtonClicked += PlayButtonClick;
        _endWindow.ButtonClicked += RestartButtonClick;
    }

    private void OnDisable()
    {
        _hero.HeroDied -= GameOver;
        _startWindow.ButtonClicked -= PlayButtonClick;
        _endWindow.ButtonClicked -= RestartButtonClick;
    }

    private void StartGame()
    {
        Time.timeScale = 1;
        _hero.Reset();
        _startWindow.Close();
    }

    private void GameOver()
    {
        Time.timeScale = 0;

        _enemySpawner.Reset();
        _endWindow.Open();
    }

    private void PlayButtonClick()
    {
        _startWindow.Close();
        StartGame();
    }

    private void RestartButtonClick()
    {
        _endWindow.Close();
        StartGame();
    }
}