using UnityEngine;

public class AllEnemiesDefeatedCondition : LevelCondition
{
    public override bool IsMet()
    {
        return GameObject.FindGameObjectsWithTag("Enemy").Length == 0;
    }
}