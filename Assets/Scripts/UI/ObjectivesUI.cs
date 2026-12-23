using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectivesUI : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TMP_Text objectiveText;
    [TextArea] [SerializeField] private string levelObjective = "Defeat all enemies and reach the exit!";
    [SerializeField] private float introDuration = 5f;

    private float introTimer;

    private void Start()
    {
        Debug.Log("is this attached");
        introTimer = introDuration;
        if(objectiveText != null)
        {
            objectiveText.text = levelObjective;
        }
    }

    private void Update()
    {
        

        if(panel == null) return;

        if(GameManager.Instance != null && GameManager.Instance.State != GameState.Playing)
        {
            panel.SetActive(false);
            return;
        }
        if (introTimer > 0f)
            introTimer -= Time.deltaTime;

        bool holdingTab = Keyboard.current.tabKey.isPressed;
        Debug.Log("holding tab" + holdingTab);
        panel.SetActive(introTimer > 0f || holdingTab);
    }   
}
