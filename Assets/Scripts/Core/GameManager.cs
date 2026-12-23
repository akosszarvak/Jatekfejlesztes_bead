using System;
using UnityEngine;
using UnityEngine.SceneManagement;


public enum GameState {MainMenu, Playing, Paused, GameOver, Victory};

public class GameManager : MonoBehaviour
{

    public static GameManager Instance {get; private set;}
    public GameState State {get;private set;} = GameState.MainMenu;
    public int Score {get; private set;}

    public RandomService Rng { get; private set; } = new RandomService();

    public event Action<GameState> OnStateChanged;
    public event Action<int> OnScoreChanged;


    [SerializeField] private string[] levelScenes = {"Level1", "Level2", "Level3"};
    private int currentLevelIndex;
    private void Awake()
    {
        if(Instance != null) {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    public void StartNewRun(int startIndex = 0)
    {
        Score = 0;
        OnScoreChanged?.Invoke(Score);
        Rng.Init();
        LoadLevel(startIndex);
    }

    public void LoadLevel(int index)
    {
        currentLevelIndex = index;
        SetState(GameState.Playing);
        SceneManager.LoadScene(levelScenes[currentLevelIndex]);
    }


    public void RestartCurrentLevel() => LoadLevel(currentLevelIndex);
    public void TriggerGameOver() => SetState(GameState.GameOver);

    public void TriggerMainMenu()
    {
        SetState(GameState.MainMenu);
        SceneManager.LoadScene("MainMenu");
    }
    public void CompleteCurrentLevel()
    {
        if(currentLevelIndex + 1 < levelScenes.Length)
        {
            LoadLevel(currentLevelIndex + 1);
        } else
        {
            SetState(GameState.Victory);
        }
    }

    public void TogglePause()
    {
    if (State == GameState.Playing) SetState(GameState.Paused);
    else if (State == GameState.Paused) SetState(GameState.Playing);
    }

    public void SetState(GameState next)
    {
        State = next;
            Time.timeScale = (next == GameState.Paused || next == GameState.GameOver || next == GameState.Victory)
        ? 0f
        : 1f;
        OnStateChanged?.Invoke(State);
    }

    public void AddScore(int amount)
    {
        Score += amount;
        OnScoreChanged?.Invoke(Score);
    }
}
