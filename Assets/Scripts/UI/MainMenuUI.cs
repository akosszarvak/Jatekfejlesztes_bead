using UnityEngine;

public class MainMenuUI : MonoBehaviour
{
 public void OnPlayClicked()
    {
        GameManager.Instance.StartNewRun(0);
    }

    public void OnLevelSelected(int levelIndex)
    {
        GameManager.Instance.StartNewRun(levelIndex);
    }

    public void BackToMainMenuClicked()
    {
        Debug.Log("back to menu clicked");
        GameManager.Instance.TriggerMainMenu();
        
    }

        public void OnQuitClicked()
    {
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}
