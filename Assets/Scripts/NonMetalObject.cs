using UnityEngine;

public class NonMetalObject : Collectible // INHERITANCE
{
    public int polarityType = -1; // -1 = negative (red)

    protected override void Collect(PlayerController player) // POLYMORPHISM
    {
        if (player.GetPolarity() == polarityType)
        {
            Debug.Log("Correct: Non-metal absorbed!");
            ScoreManager.instance.AddScore(5); // smaller reward than metal
        }
        else
        {
            Debug.Log("Wrong polarity on non-metal! Lose a life.");
            ScoreManager.instance.LoseLife(1);
        }
    }
}
