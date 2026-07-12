using UnityEngine;

public class DetectAimPoint : MonoBehaviour
{
    public SceneManager sceneManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sceneManager = GameObject.Find("SceneManager").GetComponent<SceneManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("AimPoint"))
        {
            Destroy(other.gameObject);
            sceneManager.aimPointCounter--;
        } else if(other.CompareTag("Wall") || other.CompareTag("Goalie"))
        {
            GetComponent<MagnusBallSimulator>().ResetBall();
        }
    }
}
