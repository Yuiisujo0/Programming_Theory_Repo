using UnityEngine;
// commit test 1 – added comment for INHERITANCE

//INHERITANCE
// Base class (abstract)
public abstract class Collectible : MonoBehaviour
{
    public float lifeTime = 5f;

    private void Start()
    {
        // Auto-destroy after lifetime
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();

            // ABSTRACTION: Collectible doesn’t care what type it is,
            // it just calls Collect(), which each child overrides.
            Collect(player);

            Destroy(gameObject); 
        }
    }

    // POLYMORPHISM: each child will override this differently
    protected abstract void Collect(PlayerController player);
}
