using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

[RequireComponent(typeof(LineRenderer))]
public class MagnusBallSimulateWithDot : MonoBehaviour
{
    [Header("Initial Conditions")]
    public float speed = 36.685f;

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
    public Slider directionSlider; // Add this
    public Slider elevationSlider; // Add this
    public Slider spinSlider;      // Add this

    public TMP_Text speedText;

    public GameObject hitMarker;
    public Camera cam;

    public MagnusBallSimulator simulator;

    void Start()
    {
        simulator = GetComponent<MagnusBallSimulator>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0)) // left click
        {
            PlaceMarker();
        }
    }

    void PlaceMarker()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if (hit.collider.gameObject == gameObject)
            {
                hitMarker.transform.position = hit.point;
                hitMarker.SetActive(true);

                // Derive all ball parameters from where you clicked
                SetFromContactPoint(hit.point, speed);
            }
        }
    }

    public void SetFromContactPoint(Vector3 hitPoint, float currentSpeed)
    {
        Vector3 ballCenter = transform.position;
        Vector3 hitOffset = hitPoint - ballCenter;

        float horizontalOffset = Vector3.Dot(hitOffset, cam.transform.right) / radius;
        float verticalOffset = Vector3.Dot(hitOffset, Vector3.up) / radius;

        Vector3 camForward = cam.transform.forward;
        camForward.y = 0f;
        camForward.Normalize();


        float deflectionStrength = 10f;
        float deflectionDeg = horizontalOffset * deflectionStrength;

        float baseDirDeg = Mathf.Atan2(camForward.x, camForward.z) * Mathf.Rad2Deg;
        float finalDirDeg = baseDirDeg + deflectionDeg;

        float maxElevation = 33f;
        float centerElevation = 15f;
        float minElevation = 0f;

        float elevation;
        if (verticalOffset <= 0f)
        {
            elevation = Mathf.Lerp(centerElevation, maxElevation, -verticalOffset);
        }
        else
        {
            elevation = Mathf.Lerp(centerElevation, minElevation, verticalOffset);
        }


        float maxSpin = 22f;
        float speedFactor = Mathf.Clamp01(speed / 36.685f); // normalize against your default speed
        horizontalOffset = horizontalOffset / 5;
        float absOffset = Mathf.Abs(horizontalOffset);
        // Debug.Log($"absOffset: {absffset}");
        // float spinFalloff = Mathf.Sin(absOffset * Mathf.PI * 0.35f) + 0.65f * absOffset;
        // float spinFalloff = Mathf.Sin(absOffset * Mathf.PI);
        float finalSpin = -horizontalOffset * maxSpin * speedFactor;
        // Debug.Log($"horizontalOffset: {horizontalOffset}, spinFalloff: {spinFalloff}, finalSpin: {finalSpin}");

        float spinSign = finalSpin >= 0f ? 1 : -1;
        float spinRps = Mathf.Abs(finalSpin);

        // Update the actual Slider UI elements
        directionSlider.value = finalDirDeg;
        elevationSlider.value = elevation;
        spinSlider.value = spinRps;

        simulator.SetDirection(finalDirDeg);
        simulator.SetElevation(elevation);
        simulator.SetSpin(spinRps);

    }
}