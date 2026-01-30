using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float moveForce = 10f;         // how strong the push is
    public float maxSpeed = 8f;          // clamp max velocity a bit

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void FixedUpdate()
    {
        // 1. Get keyboard input (later this is where we plug the balanceboard)
        float inputX = Input.GetAxis("Horizontal"); // A/D or left/right arrows
        float inputZ = Input.GetAxis("Vertical");   // W/S or up/down arrows

        Vector3 inputDir = new Vector3(inputX, 0f, inputZ);

        // 2. Normalize so diagonal isn't faster
        if (inputDir.sqrMagnitude > 1f)
            inputDir.Normalize();

        // 3. Apply force
        rb.AddForce(inputDir * moveForce, ForceMode.Acceleration);

        // 4. (Optional) Limit top speed
        Vector3 horizontalVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (horizontalVel.magnitude > maxSpeed)
        {
            horizontalVel = horizontalVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(horizontalVel.x, rb.linearVelocity.y, horizontalVel.z);
        }
    }
}
