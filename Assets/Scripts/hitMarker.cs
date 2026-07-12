using UnityEngine;

public class hitMarker : MonoBehaviour
{
    void Start()
    {
        // Access the Renderer and change the material's color to blue
        GetComponent<Renderer>().material.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
