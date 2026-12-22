using TMPro;
using UnityEngine;

public class VictoryUI : MonoBehaviour
{

    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text finalScoreText;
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
        if (panel == null) return;

        bool isVictory = state == GameState.Victory;
        panel.SetActive(isVictory);

        if (isVictory && finalScoreText != null)
            finalScoreText.text = $"Final Score: {GameManager.Instance.Score}";
    }

    public void OnPlayAgainClicked() => GameManager.Instance.StartNewRun(0);
    public void OnMainMenuClicked() => GameManager.Instance.TriggerMainMenu();
}
