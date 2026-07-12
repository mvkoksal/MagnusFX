using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(LineRenderer))]
public class MagnusBallSimulator : MonoBehaviour
{
    [Header("Initial Conditions")]
    public float speed = 36.685f;
    public float directionAngleDeg = 0f;
    public float elevationAngleDeg = 15f;
    public float spinRps = 9.206f;
    public int spinSign = 1;

    [Header("Ball Parameters")]
    public float mass = 0.43f;
    public float radius = 0.11f;
    public float airDensity = 1.2f;
    public float dragCoefficient = 0.25f;
    public float gravity = 9.81f;
    public float magnusScale = 1.0f;

    [Header("Simulation")]
    public float timeStep = 0.01f;
    public float maxTime = 5f;
    public int maxPoints = 1000;
    public bool stopAtGround = true;
    public bool playOnStart = false;
    // Input keys to control the simulation at runtime
    public KeyCode startKey = KeyCode.Space;
    public KeyCode resetKey = KeyCode.R;

    [Header("References")]
    public Transform launchPoint;
    public LineRenderer tangentLine;

    public Rigidbody rb;

    [Header("Input sliders")]
    public Slider speedSlider;
    public Slider directionAngleDegSlider;
    public Slider elevationAngleDegSlider;
    public Slider spinRpsSlider;

    [Header("UI Toggles")]
    public Toggle lineToggle;
    public Toggle cameraToggle;

    private TMP_Text speedText;
    private TMP_Text directionText;
    private TMP_Text elevationText;
    private TMP_Text spinText;

    [Header("Goal Camera")]
    public Camera goalCamera;

    private LineRenderer trajectoryLine;

    private Vector3 initialStartPosition;
    private Vector3 currentPosition;
    private Vector3 currentVelocity;
    private Vector3 omega;
    private bool isSimulating = false;

    private float Area => Mathf.PI * radius * radius;
    private float MagnusCoeff => 0.5f * Mathf.PI * radius * radius * radius * airDensity * magnusScale; // Fm=0.5*pi*r^3*rho*Cd
    public float groundHeight;

    public bool IsSimulating => isSimulating;

    void Awake()
    {
        // Initialize line renderers and store initial launch position
        trajectoryLine = GetComponent<LineRenderer>();

        if (trajectoryLine != null)
        {
            trajectoryLine.useWorldSpace = true;
        }

        if (tangentLine != null)
        {
            tangentLine.useWorldSpace = true;
        }

        initialStartPosition = launchPoint != null ? launchPoint.position : transform.position;
    }

    void Start()
    {
        // Setup UI bindings, sync sliders with values
        isSimulating = false;
        transform.position = initialStartPosition;

        speedText = speedSlider.GetComponentInChildren<TMP_Text>();
        directionText = directionAngleDegSlider.GetComponentInChildren<TMP_Text>();
        elevationText = elevationAngleDegSlider.GetComponentInChildren<TMP_Text>();
        spinText = spinRpsSlider.GetComponentInChildren<TMP_Text>();

        lineToggle.onValueChanged.AddListener(OnLineToggleChanged);
        cameraToggle.onValueChanged.AddListener(OnCameraToggleChanged);

        if (speedSlider != null)
        {
            speedSlider.onValueChanged.AddListener(SetSpeed);
            speedSlider.value = speed; // sync slider with current value

            if (speedText != null)
            {
                speedText.text = "Speed: " + speedSlider.value + " m/s";
            }
        }

        if (directionAngleDegSlider != null)
        {
            directionAngleDegSlider.onValueChanged.AddListener(SetDirection);
            directionAngleDegSlider.value = directionAngleDeg; // Sync slider with current value

            if (directionText != null)
            {
                directionText.text = "Direction: " + directionAngleDegSlider.value + " deg";
            }
        }

        if (elevationAngleDegSlider != null)
        {
            elevationAngleDegSlider.onValueChanged.AddListener(SetElevation);
            elevationAngleDegSlider.value = elevationAngleDeg; // Sync slider with current value

            if (elevationText != null)
            {
                elevationText.text = "Elevation: " + elevationAngleDegSlider.value + " deg";
            }
        }

        if (spinRpsSlider != null)
        {
            spinRpsSlider.onValueChanged.AddListener(SetSpin);
            spinRpsSlider.value = spinRps; // Sync slider with current value

            if (spinText != null)
            {
                spinText.text = "Spin: " + spinRpsSlider.value + " rps";
            }
        }

        RedrawTrajectory();

        if (playOnStart)
        {
            Launch();
        }
    }

    void Update()
    {
        // Runtime input: start and reset the simulation
        if (Input.GetKeyDown(startKey))
        {
            Launch();
        }

        if (Input.GetKeyDown(resetKey))
        {
            ResetBall();
        }

        if (!isSimulating) return;

        float remaining = Time.deltaTime;

        while (remaining > 0f)
        {
            if (!isSimulating) return;
            float dt = Mathf.Min(timeStep, remaining);

            Vector3 acc = CalculateAcceleration(currentVelocity, omega);
            currentVelocity += acc * dt;
            currentPosition += currentVelocity * dt;

            transform.position = currentPosition;

            // Stop simulation when ball hits ground and transfer velocity to Rigidbody
            if (stopAtGround && transform.position.y < groundHeight)
            {
                rb.linearVelocity = currentVelocity;
                ResetBall();
                StopSimulation();
                break;
            }

            remaining -= dt;
        }
    }

    [ContextMenu("Launch")]
    public void Launch()
    {
        // Initialize simulation state (position, velocity, spin) and start simulation
        isSimulating = false;

        currentPosition = GetStartPosition();
        currentVelocity = CalculateInitialVelocity(speed, directionAngleDeg, elevationAngleDeg);

        float omegaMag = 2f * Mathf.PI * spinRps;
        omega = new Vector3(0f, spinSign * omegaMag, 0f);
        rb.angularVelocity = omega; 

        transform.position = currentPosition;
        isSimulating = true;
    }

    [ContextMenu("Stop")]
    public void StopSimulation()
    {
        isSimulating = false;
    }

    [ContextMenu("Reset Ball")]
    public void ResetBall()
    {
        // Reset ball position, velocity, and redraw trajectory
        isSimulating = false;
        transform.position = GetStartPosition();
        rb.angularVelocity = new Vector3(0f, 0f, 0f);
        rb.linearVelocity = new Vector3(0f, 0f, 0f);
        RedrawTrajectory();
    }

    [ContextMenu("Redraw Trajectory")]
    public void RedrawTrajectory()
    {
        // Compute trajectory path using physics equations
        Vector3 startPos = GetStartPosition();
        Vector3 pos = startPos;
        Vector3 vel = CalculateInitialVelocity(speed, directionAngleDeg, elevationAngleDeg);

        float omegaMag = 2f * Mathf.PI * spinRps;
        Vector3 localOmega = new Vector3(0f, spinSign * omegaMag, 0f);

        Vector3[] points = new Vector3[maxPoints];
        int count = 0;
        float t = 0f;

        while (t < maxTime && count < maxPoints)
        {
            points[count] = pos;
            count++;

            Vector3 acc = CalculateAcceleration(vel, localOmega);
            vel += acc * timeStep;
            pos += vel * timeStep;
            t += timeStep;

            if (stopAtGround && pos.y < 0f)
            {
                break;
            }
        }


        trajectoryLine.positionCount = count;
        for (int i = 0; i < count; i++)
        {
            trajectoryLine.SetPosition(i, points[i]);
        }

        DrawInitialTangent(startPos);
    }

    private void DrawInitialTangent(Vector3 startPos)
    {
        if (tangentLine == null) return;

        Vector3 v0 = CalculateInitialVelocity(speed, directionAngleDeg, elevationAngleDeg);
        Vector3 dir = v0.normalized;

        float tangentLength = 40f;
        Vector3 endPos = startPos + dir * tangentLength;

        tangentLine.positionCount = 2;
        tangentLine.SetPosition(0, startPos);
        tangentLine.SetPosition(1, endPos);
    }

    private Vector3 CalculateAcceleration(Vector3 velocity, Vector3 omegaVector)
    {
        // Computes total acceleration from drag, Magnus effect, and gravity
        float speedNow = velocity.magnitude;

        Vector3 dragForce = Vector3.zero;
        if (speedNow > 1e-6f)
        {
            dragForce = -0.5f * airDensity * dragCoefficient * Area * speedNow * velocity;
        }

        Vector3 magnusForce = MagnusCoeff * Vector3.Cross(omegaVector, velocity);
        Vector3 gravityForce = new Vector3(0f, -mass * gravity, 0f);

        return (dragForce + magnusForce + gravityForce) / mass;
    }

    private Vector3 CalculateInitialVelocity(float speedValue, float directionDeg, float elevationDeg)
    {
        // Converts spherical launch angles into 3D velocity vector
        float dir = directionDeg * Mathf.Deg2Rad;
        float elev = elevationDeg * Mathf.Deg2Rad;

        float horizontal = speedValue * Mathf.Cos(elev);

        float vz = horizontal * Mathf.Cos(dir);
        float vx = horizontal * Mathf.Sin(dir);
        float vy = speedValue * Mathf.Sin(elev);

        return new Vector3(vx, vy, vz);
    }

    private Vector3 GetStartPosition()
    {
        return launchPoint != null ? launchPoint.position : initialStartPosition;
    }

    public void SetSpeed(float value)
    {
        speed = value;
        RedrawTrajectory();

        if (speedText != null)
        {
            speedText.text = "Speed: " + value.ToString("F2") + " m/s";
        }
    }

    public void SetDirection(float value)
    {
        directionAngleDeg = value;

        if (directionAngleDeg <= 90f)
        {
            spinSign = 1;
        }

        if (directionAngleDeg > 90f)
        {
            spinSign = -1;
        }

        RedrawTrajectory();

        if (directionText != null)
        {
            directionText.text = "Direction: " + value.ToString("F2") + " deg";
        }
    }

    public void SetElevation(float value)
    {
        elevationAngleDeg = value;
        RedrawTrajectory();

        if (elevationText != null)
        {
            elevationText.text = "Elevation: " + value.ToString("F2") + " deg";
        }
    }

    public void SetSpin(float value)
    {
        spinRps = value;
        RedrawTrajectory();

        if (spinRpsSlider != null)
        {
            spinText.text = "Spin: " + value.ToString("F2") + " rps";
        }
    }

    public void OnLineToggleChanged(bool isOn)
    {
        tangentLine.enabled = isOn;
        trajectoryLine.enabled = isOn;
        RedrawTrajectory();
    }

    public void OnCameraToggleChanged(bool isOn)
    {
        if (goalCamera != null)
        {
            goalCamera.enabled = isOn;
        }
    }
}