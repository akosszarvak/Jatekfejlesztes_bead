using UnityEngine;
using UnityEngine.InputSystem;

public class PauseUI : MonoBehaviour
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

      private void Update()
    {
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.State != GameState.Playing && GameManager.Instance.State != GameState.Paused)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            GameManager.Instance.TogglePause();
    }

    private void HandleStateChanged(GameState state)
    {
        if (panel != null)
            panel.SetActive(state == GameState.Paused);
    }

      public void OnResumeClicked() => GameManager.Instance.TogglePause();
    public void OnRestartClicked() => GameManager.Instance.RestartCurrentLevel();
    public void OnMainMenuClicked() => GameManager.Instance.TriggerMainMenu();
}
