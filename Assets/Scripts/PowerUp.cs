using UnityEngine;

public class PowerUp : Collectible // INHERITANCE
{
    public int bonusScore = 50;

    protected override void Collect(PlayerController player) // POLYMORPHISM
    {
        Debug.Log("Power-up collected!");
        ScoreManager.instance.AddScore(bonusScore);
    }
}
