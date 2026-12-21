using UnityEngine;

public class AllCollectiblesCollectedCondition : LevelCondition
{
    public override bool IsMet()
    {
        return GameObject.FindGameObjectsWithTag("Collectible").Length == 0;
    }
}