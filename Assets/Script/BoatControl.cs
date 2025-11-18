using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BoatControl : MonoBehaviour
{
    [Header("Movement (Arcade)")]
    public float maxForwardSpeed = 20f;
    public float maxReverseSpeed = 8f;
    public float acceleration = 10f; // how fast velocity reaches target
    public float decelerationFactor = 2f;

    [Header("Turning (Arcade)")]
    public float turnSpeed = 90f; // deg/sec at full throttle
    public float minSpeedForTurn = 0.1f; // still allow some turning when almost idle

    [Header("Input")]
    public string verticalAxis = "Vertical";
    public string horizontalAxis = "Horizontal";

    Rigidbody rb;
    float currentForwardSpeed = 0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.freezeRotation = false;
    }

    void FixedUpdate()
    {
        HandleArcadeMovement();
        HandleArcadeTurn();
    }

    void HandleArcadeMovement()
    {
        float v = Input.GetAxisRaw(verticalAxis);
        float target = 0f;
        if (v > 0.01f) target = v * maxForwardSpeed;
        else if (v < -0.01f) target = v * maxReverseSpeed;

        // smooth speed change
        currentForwardSpeed = Mathf.MoveTowards(currentForwardSpeed, target, acceleration * Time.fixedDeltaTime);
        // apply velocity directly (local z)
        Vector3 vel = transform.forward * currentForwardSpeed;
        // keep existing vertical velocity (gravity/buoyancy)
        vel.y = rb.velocity.y;
        rb.velocity = vel;
    }

    void HandleArcadeTurn()
    {
        float h = Input.GetAxis(horizontalAxis);
        float speedFactor = Mathf.Clamp01(Mathf.Abs(currentForwardSpeed) / (maxForwardSpeed * 0.5f));
        // allow some turning even at low speed
        float effectiveTurn = Mathf.Lerp(0.5f, 1f, speedFactor);
        float yaw = h * turnSpeed * effectiveTurn * Time.fixedDeltaTime;

        // rotate smoothly
        Quaternion deltaRot = Quaternion.Euler(0f, yaw, 0f);
        rb.MoveRotation(rb.rotation * deltaRot);
    }
}
