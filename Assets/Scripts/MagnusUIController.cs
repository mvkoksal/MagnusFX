using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MagnusUIController : MonoBehaviour
{
    [Header("Simulator")]
    public MagnusBallSimulator simulator;

    [Header("Sliders")]
    public Slider speedSlider;
    public Slider directionSlider;
    public Slider elevationSlider;
    public Slider spinSlider;

    [Header("Labels")]
    public TMP_Text speedValueText;
    public TMP_Text directionValueText;
    public TMP_Text elevationValueText;
    public TMP_Text spinValueText;

    void Start()
    {
        if (simulator == null) return;

        if (speedSlider != null)
        {
            speedSlider.value = simulator.speed;
            speedSlider.onValueChanged.AddListener(OnSpeedChanged);
        }

        if (directionSlider != null)
        {
            directionSlider.value = simulator.directionAngleDeg;
            directionSlider.onValueChanged.AddListener(OnDirectionChanged);
        }

        if (elevationSlider != null)
        {
            elevationSlider.value = simulator.elevationAngleDeg;
            elevationSlider.onValueChanged.AddListener(OnElevationChanged);
        }

        if (spinSlider != null)
        {
            spinSlider.value = simulator.spinRps;
            spinSlider.onValueChanged.AddListener(OnSpinChanged);
        }

        RefreshLabels();
    }

    public void OnSpeedChanged(float value)
    {
        simulator.SetSpeed(value);
        RefreshLabels();
    }

    public void OnDirectionChanged(float value)
    {
        simulator.SetDirection(value);
        RefreshLabels();
    }

    public void OnElevationChanged(float value)
    {
        simulator.SetElevation(value);
        RefreshLabels();
    }

    public void OnSpinChanged(float value)
    {
        simulator.SetSpin(value);
        RefreshLabels();
    }

    public void OnLaunchButton()
    {
        if (simulator.IsSimulating) return; // Do now allow the ball to be launched while the simulation is running
        simulator.ResetBall();
        simulator.Launch();
    }

    public void OnResetButton()
    {
        simulator.ResetBall();
        simulator.RedrawTrajectory();
    }

    private void RefreshLabels()
    {
        if (simulator == null) return;

        if (speedValueText != null)
            speedValueText.text = simulator.speed.ToString("F1") + " m/s";

        if (directionValueText != null)
            directionValueText.text = simulator.directionAngleDeg.ToString("F1") + "°";

        if (elevationValueText != null)
            elevationValueText.text = simulator.elevationAngleDeg.ToString("F1") + "°";

        if (spinValueText != null)
            spinValueText.text = simulator.spinRps.ToString("F1") + " rps";
    }
}