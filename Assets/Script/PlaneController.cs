using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlaneController : MonoBehaviour
{
    [Header("Plane Stats")]
    public float throttleIncrement = 20f;  // % per second
    public float maxThrust = 100f;        // acceleration units when using Acceleration mode
    public float responsiveness = 10f;

    [Header("Lift (aero)")]
    public float liftCoefficient = 0.02f;
    public float minSpeedForLift = 5f;
    public bool useSquaredSpeedForLift = true;

    [Header("Thrust direction")]
    [Tooltip("Assign an empty child transform pointing to the plane's nose (forward). If null, uses this.transform")]
    public Transform thrustTransform;

    [Header("Mouse control")]
    public bool useMouseControl = true;
    public float mouseSensitivity = 2.0f;   // how strongly mouse affects pitch/roll
    public bool invertMouseY = false;
    public float mouseSmoothing = 5f;       // higher = smoother / slower response
    public bool mouseRollFromX = true;      // use Mouse X for roll; otherwise roll from A/D keys

    [Header("Keyboard fallback")]
    public bool allowKeyboard = true; // W/S/A/D fallback mapping if desired

    [Header("Yaw / Throttle Input")]
    public bool yawWithKeys = true; // Q/E
    public bool throttleWithMouseWheel = true; // use mouse wheel to adjust throttle

    [Header("Debug")]
    public bool enableDebugGizmos = true;
    public Color thrustColor = Color.red;
    public Color forwardColor = Color.blue;
    public Color liftColor = Color.green;

    // runtime fields
    Rigidbody rb;
    float throttle = 0f; // 0..100
    float targetRoll = 0f, targetPitch = 0f;
    float currentRoll = 0f, currentPitch = 0f;
    float yaw = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (thrustTransform == null)
            thrustTransform = transform;
    }

    private void Update()
    {
        ReadInputs();
    }

    private void ReadInputs()
    {
        // --- throttle ---
        if (Input.GetKey(KeyCode.Space))
            throttle += throttleIncrement * Time.deltaTime;
        else if (Input.GetKey(KeyCode.LeftControl))
            throttle -= throttleIncrement * Time.deltaTime;

        if (throttleWithMouseWheel)
        {
            float wheel = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(wheel) > 0.0001f)
                throttle += wheel * throttleIncrement * 5f; // wheel small -> scale
        }

        throttle = Mathf.Clamp(throttle, 0f, 100f);

        // --- yaw ---
        yaw = 0f;
        if (yawWithKeys)
        {
            if (Input.GetKey(KeyCode.Q)) yaw = -1f;
            if (Input.GetKey(KeyCode.E)) yaw = 1f;
        }

        // --- pitch & roll target from mouse or keyboard ---
        if (useMouseControl)
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            float pitchInput = (invertMouseY ? mouseY : -mouseY) * mouseSensitivity;
            float rollInput = mouseRollFromX ? (-mouseX * mouseSensitivity) : 0f;

            targetPitch = Mathf.Clamp(pitchInput, -1f, 1f);
            targetRoll = Mathf.Clamp(rollInput, -1f, 1f);

            if (allowKeyboard)
            {
                if (Input.GetKey(KeyCode.W)) targetPitch = 1f;
                if (Input.GetKey(KeyCode.S)) targetPitch = -1f;
                if (!mouseRollFromX)
                {
                    if (Input.GetKey(KeyCode.A)) targetRoll = -1f;
                    if (Input.GetKey(KeyCode.D)) targetRoll = 1f;
                }
            }
        }
        else // keyboard-only mapping
        {
            targetRoll = 0f;
            targetPitch = 0f;
            if (allowKeyboard)
            {
                if (Input.GetKey(KeyCode.A)) targetRoll = -1f;
                if (Input.GetKey(KeyCode.D)) targetRoll = 1f;
                if (Input.GetKey(KeyCode.W)) targetPitch = 1f;
                if (Input.GetKey(KeyCode.S)) targetPitch = -1f;
            }
        }

        // Smooth current values towards targets
        currentPitch = Mathf.Lerp(currentPitch, targetPitch, Time.deltaTime * mouseSmoothing);
        currentRoll = Mathf.Lerp(currentRoll, targetRoll, Time.deltaTime * mouseSmoothing);
    }

    private void FixedUpdate()
    {
        ApplyThrust();
        ApplyTorqueControls();
        ApplyLift();
        ApplyDamping();
    }

    private void ApplyThrust()
    {
        float tNorm = throttle / 100f;
        Vector3 accel = thrustTransform.forward * maxThrust * tNorm;
        rb.AddForce(accel, ForceMode.Acceleration);
        if (enableDebugGizmos) Debug.DrawRay(thrustTransform.position, accel * 0.1f, thrustColor, 0.1f);
    }

    private void ApplyTorqueControls()
    {
        float response = (rb.mass / 10f) * responsiveness;

        // yaw
        rb.AddTorque(transform.up * yaw * response, ForceMode.Force);

        // pitch -> rotate around local right axis
        rb.AddTorque(transform.right * currentPitch * response, ForceMode.Force);

        // roll -> rotate around local forward axis
        rb.AddTorque(transform.forward * -currentRoll * response, ForceMode.Force);
    }

    private void ApplyLift()
    {
        float forwardSpeed = Vector3.Dot(rb.velocity, thrustTransform.forward);
        forwardSpeed = Mathf.Max(0f, forwardSpeed);
        if (forwardSpeed < minSpeedForLift) return;

        float liftMag = useSquaredSpeedForLift ? liftCoefficient * forwardSpeed * forwardSpeed : liftCoefficient * forwardSpeed;
        Vector3 lift = thrustTransform.up * liftMag;
        rb.AddForce(lift, ForceMode.Force);
        if (enableDebugGizmos) Debug.DrawRay(thrustTransform.position, lift * 0.1f, liftColor, 0.1f);
    }

    private void ApplyDamping()
    {
        rb.AddForce(-rb.velocity * 0.01f, ForceMode.Force);
        rb.AddTorque(-rb.angularVelocity * 0.05f, ForceMode.Force);
    }

    private void OnDrawGizmos()
    {
        if (!enableDebugGizmos || !Application.isPlaying) return;
        if (rb == null) rb = GetComponent<Rigidbody>();
        Gizmos.color = forwardColor;
        Vector3 origin = (thrustTransform != null) ? thrustTransform.position : transform.position;
        Vector3 fwd = (thrustTransform != null) ? thrustTransform.forward : transform.forward;
        Gizmos.DrawLine(origin, origin + fwd * 3f);
    }
}
