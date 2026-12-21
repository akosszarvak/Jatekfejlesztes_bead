using UnityEngine;

public class LevelExitTrigger : MonoBehaviour
{
    [SerializeField] private LevelCondition[] conditions;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(!other.CompareTag("Player")) return;

        foreach (LevelCondition condition in conditions)
        {
            if(condition != null && !condition.IsMet())
                return;
        }
        
        GameManager.Instance.CompleteCurrentLevel();
    }

}
