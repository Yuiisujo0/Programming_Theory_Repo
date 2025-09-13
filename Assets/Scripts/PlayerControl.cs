using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody rb;

    private int polarity = 1;

    // Reference to the plane (assign in Inspector)
    public Transform playArea;

    public static bool canMove = false; 

    private float minX, maxX, minZ, maxZ;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;

        // Calculate bounds based on plane scale
        float width = 10f * playArea.localScale.x;
        float depth = 10f * playArea.localScale.z;

        Vector3 center = playArea.position;

        minX = center.x - width / 2f;
        maxX = center.x + width / 2f;
        minZ = center.z - depth / 2f;
        maxZ = center.z + depth / 2f;

        Debug.Log($"Boundaries: X({minX} to {maxX}), Z({minZ} to {maxZ})");
    }

    void Update()
    {
        // ✅ Only allow movement if the flag is true
        if (!canMove) 
        {
            rb.velocity = Vector3.zero;
            return;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0, moveZ) * moveSpeed;
        rb.velocity = move;

        Vector3 clampedPos = transform.position;
        clampedPos.x = Mathf.Clamp(clampedPos.x, minX, maxX);
        clampedPos.z = Mathf.Clamp(clampedPos.z, minZ, maxZ);
        transform.position = clampedPos;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            polarity *= -1;
            GetComponent<Renderer>().material.color = (polarity == 1) ? Color.blue : Color.red;
        }
    }

    public int GetPolarity() => polarity;
}
