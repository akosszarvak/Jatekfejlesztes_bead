using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    private void Start()
    {
        if (panel != null) panel.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged += HandleStateChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
    }

    private void HandleStateChanged(GameState state)
    {
        if (panel != null)
            panel.SetActive(state == GameState.GameOver);
    }

    public void OnRestartClicked() => GameManager.Instance.RestartCurrentLevel();
    public void OnMainMenuClicked() => GameManager.Instance.TriggerMainMenu();
}