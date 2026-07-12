using JetBrains.Annotations;
using UnityEngine;
using TMPro;

public class SceneManager : MonoBehaviour
{

    public GameObject mainCamera;
    public GameObject aimPoint;
    public GameObject wall;
    public GameObject ball;
    private Rigidbody ballRb;
    public GameObject launchPoint;

    private GameObject wall0;
    private GameObject wall1;
    private GameObject wall2;
    private float dir1 = 1f;
    private float dir2 = -1f;

    public GameObject goalie;
    public int aimPointCounter = 3;
    public int currentLevel = 0;

    public bool goalieMove = false;
    public bool wallsMove = false;
    public float dir = 1f;

    public float minHorizontal = -6.7f;
    public float maxHorizontal = 7f;
    public float goalieSpeed = 10f;

    public float wallsMinHorizontal = -6.5f;
    public float wallsMaxHorizontal = 0f;

    public TMP_Text levelText;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ballRb = ball.GetComponent<Rigidbody>();
        goalie.SetActive(false);
        // Show beginning screen
        // Call NextLevel() when the user clicks Begin

        NextLevel();
        
    }

    // Update is called once per frame
    void Update()
    {
        // Progress to next level when all aim points are destroyed
        if (aimPointCounter == 0)
        {
            if(currentLevel >= 6)
            {
                ClearFreePlayObjects();
                NextLevel();
            } else
            {
                currentLevel++;
                NextLevel();
            } 
        }

        // For level 2, move goalie back and forth within bounds
        if (goalieMove)
        {
            goalie.transform.position += Vector3.forward * goalieSpeed * Time.deltaTime * dir;

            if (goalie.transform.position.z <= minHorizontal)
            {
                dir = 1;
            } else if (goalie.transform.position.z >= maxHorizontal)
            {
                dir = -1;
            }
        }

        // For level 3, move walls within bounds
        if (wallsMove)
        {
            wall1.transform.position += Vector3.forward * goalieSpeed * Time.deltaTime * dir1;
            wall2.transform.position += Vector3.forward * goalieSpeed * Time.deltaTime * dir2;
            //WALL1
            if (wall1.transform.position.z <= wallsMinHorizontal)
            {
                dir1 = 1;
            }
            else if (wall1.transform.position.z >= wallsMaxHorizontal)
            {
                dir1 = -1;
            }
            //WALL2
            if (wall2.transform.position.z <= wallsMinHorizontal)
            {
                dir2 = 1;
            }
            else if (wall2.transform.position.z >= wallsMaxHorizontal)
            {
                dir2 = -1;
            }
        }
    }

    // Spawn random aim points and update counter
    public void GenerateAimPoints(int aimPointCount)
    {
        float minVertical = 0.5f;
        float maxVertical = 4.3f;
        
       
        for(int i=0; i<aimPointCount; i++)
        {
            Vector3 newPos = new Vector3(47f, Random.Range(minVertical, maxVertical), Random.Range(minHorizontal, maxHorizontal));
            Instantiate(aimPoint,  newPos, aimPoint.transform.rotation);

        }
        aimPointCounter = aimPointCount;
    }

    private void NextLevel()
    {
        // reset ball position at the beginning of each level
        ball.transform.position = new Vector3(10f, 0.5f, 0.3f);

        if(currentLevel != 6)
        {
            levelText.text = "Level: " + (currentLevel + 1);
        }
        
        ballRb.angularVelocity = new Vector3(0f, 0f, 0f);
        if (currentLevel == 0)
        {
            GenerateAimPoints(3);

        } else if (currentLevel == 1)
        {
            GenerateAimPoints(3);
            wall0 = Instantiate(wall, new Vector3(25f, 0.8f, -3.1f), wall.transform.rotation);

        } else if (currentLevel == 2)
        {
            Destroy(wall0);
            GenerateAimPoints(3);
            goalie.SetActive(true);
            goalieMove = true;
        } else if (currentLevel == 3)
        {
            GenerateAimPoints(3);
            goalieMove = false;
            goalie.SetActive(false);

            wall1 = Instantiate(wall, new Vector3(25.1f, 0.8f, -0.5f), wall.transform.rotation);
            wall2 = Instantiate(wall, new Vector3(28.74f, 0.8f, -6f), wall.transform.rotation);
            wallsMove = true;
        } else if (currentLevel == 4)
        {
            wallsMove = false;
            Destroy(wall1);
            Destroy(wall2);

            GenerateAimPoints(3);

            launchPoint.transform.position = new Vector3(10f, 0.5f, 20f);
            mainCamera.transform.position = new Vector3(-25f, 7f, 30f);
            mainCamera.transform.rotation = Quaternion.Euler(5f, 110f, 0f);

        } else if (currentLevel == 5)
        {
            GenerateAimPoints(3);

            launchPoint.transform.position = new Vector3(10f, 0.5f, -20f);
            mainCamera.transform.position = new Vector3(-25f, 7f, -30f);
            mainCamera.transform.rotation = Quaternion.Euler(5f, 70f, 0f);
        } else
        {
            //Free Play
            levelText.text = "Free Play";

            int launchAngle = Random.Range(1, 4);
            if(launchAngle == 1)
            {
                // Middle perspective
                launchPoint.transform.position = new Vector3(-0.3f, 0.5f, 0.2f);
                mainCamera.transform.position = new Vector3(-40f, 8f, 0f);
                mainCamera.transform.rotation = Quaternion.Euler(5f, 90f, 0f);
            } else if (launchAngle == 2)
            {
                // Left perspective
                launchPoint.transform.position = new Vector3(10f, 0.5f, 20f);
                mainCamera.transform.position = new Vector3(-25f, 7f, 30f);
                mainCamera.transform.rotation = Quaternion.Euler(5f, 110f, 0f);
            } else
            {
                // Right perspective
                launchPoint.transform.position = new Vector3(10f, 0.5f, -20f);
                mainCamera.transform.position = new Vector3(-25f, 7f, -30f);
                mainCamera.transform.rotation = Quaternion.Euler(5f, 70f, 0f);
            }

               
            int aimPointCount = Random.Range(1, 5);
            GenerateAimPoints(aimPointCount);

            // randomly enable goalie
            int isGoalieActive = Random.Range(1, 3);
            if (isGoalieActive == 1)
            {
                goalie.SetActive(true);
                goalieMove = true;
            }

            //randomly spawn walls
            int isWallsActive = Random.Range(1, 3);
            if (isWallsActive == 1)
            {
                wall1 = Instantiate(wall, new Vector3(25.1f, 0.8f, -0.5f), wall.transform.rotation);
                wall2 = Instantiate(wall, new Vector3(28.74f, 0.8f, -6f), wall.transform.rotation);
                wallsMove = true;
            }
        }

    }

    // Cleanup dynamic objects before restarting level cycle
    private void ClearFreePlayObjects()
    {
        // Destroy walls if they exist
        if (wall1 != null) Destroy(wall1);
        if (wall2 != null) Destroy(wall2);

        // Disable goalie
        goalie.SetActive(false);
        goalieMove = false;

        wallsMove = false;
    }
}
