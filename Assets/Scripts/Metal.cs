using UnityEngine;

public class MetalObject : Collectible // INHERITANCE
{
    public int polarityType = 1; // 1 = positive (blue)
    public int scoreValue = 10;

    protected override void Collect(PlayerController player) // POLYMORPHISM
    {
        if (player.GetPolarity() == polarityType)
        {
            Debug.Log("Correct: Metal absorbed!");
            ScoreManager.instance.AddScore(scoreValue);
        }
        else
        {
            Debug.Log("Wrong polarity on metal! Lose a life.");
            ScoreManager.instance.LoseLife(1);
        }
    }
}
