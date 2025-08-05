using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    public bool gameIsPaused = false;


    [Header("List all Road Objects in the Scene")]
    public List<GameObject> roads;

    [Header("Speed of the Road on the Z Axis")]
    public float RoadRunningSpeed = 10f;

    private float offsetForNewRoadTile = 50f;                   // Distance between the Road Objects to still touch


    [Header("List all obstacle Prefabs")]

    public List<GameObject> obstaclesToChooseFrom;              // All Obstacles possible to 
    private List<GameObject> obstaclesInstantiated = new();     // All Active Obstacles
    private List<GameObject> obstaclesDeactivated = new();      // All Deactivated Obstacles

    [Header("Amount of Chances to Spawn an Obstacle")]
    private int spawnInterval = 11;             // Supposed to Increase lastSpawnZ to prevent Spawning in each other
    private int lastSpawnZ = 44;               // Spawn Position of the obstacle on the Z Axis
    public int spawnChanceRerollCount = 4;     // Amount of Rerolls if an Ostacle will be Activated/Instantiated


    [Header("Player Running Lane's X Positions")]
    public int[] lanes = { -3, 0, 3 };          // The Lanes the Player can walk on


    //=================================================================================
    //              Moving Road Functions
    //=================================================================================
    // Start is called before the first frame update
    void Start()
    {

        roads = roads.OrderBy(r => r.transform.position.z).ToList();
    }

    void FixedUpdate()
    {
        if (gameIsPaused == false)
        {
            // Move Roads ++++++++++++++++++++++++++++++++++++++++++++
            foreach (GameObject element in roads)
            {
                Vector3 roadMove = Time.fixedDeltaTime * RoadRunningSpeed * transform.forward;
                element.transform.position -= roadMove;
            }

            // Move Obstacles +++++++++++++++++++++++++++++++++++++++
            if (obstaclesInstantiated.Count > 0)
            {
                for (int i = obstaclesInstantiated.Count - 1; i >= 0; i--)
                {
                    if (obstaclesInstantiated[i] != null)
                    {
                        Vector3 obstacleMove = Time.fixedDeltaTime * RoadRunningSpeed * transform.forward;
                        obstaclesInstantiated[i].transform.position -= obstacleMove;

                        // Deactivate Obstacles that are behind the Player
                        if (obstaclesInstantiated[i].transform.position.z < -10)
                        {
                            obstaclesInstantiated[i].SetActive(false);
                            obstaclesDeactivated.Add(obstaclesInstantiated[i]);
                            obstaclesInstantiated.RemoveAt(i);
                        }
                    }
                }
            }
        }
    }


    // ========================================================================================================================================
    //          Public Functions Called in SpawnManager Script via PlayerSpawnTrigger (PlayerCollider Prefab)
    // ========================================================================================================================================

    public void ExtendRoad()
    {
        GameObject replaceRoad = roads[0];
        roads.Remove(replaceRoad);
        float newZposition = roads[roads.Count - 1].transform.position.z + offsetForNewRoadTile;
        replaceRoad.transform.position = new Vector3(0, 0, newZposition);
        roads.Add(replaceRoad);
    }

    public void IncreaseSpeed()
    {
        RoadRunningSpeed += 0.1f;
    }

    public void SpawnObstacle()
    {
        lastSpawnZ += spawnInterval;

        for (int i = 0; i < spawnChanceRerollCount; i++)    //Rerolls for Spawn Chance
        {
            if (Random.Range(0, 2) == 0)                    //Chance to Spawn an obstacle
            {
                GameObject obstacle = obstaclesToChooseFrom[Random.Range(0, obstaclesToChooseFrom.Count)];
                int obstacleXPosition = lanes[Random.Range(0, lanes.Length)];
                GameObject newObstacle = obstaclesDeactivated.FirstOrDefault(o => !o.activeSelf);

                if (newObstacle == null)
                {
                    // If there is no inactives Obstacle, create a new one
                    newObstacle = Instantiate(obstacle, new Vector3(obstacleXPosition, obstacle.transform.localScale.y / 2, lastSpawnZ), Quaternion.AngleAxis(180, Vector3.up));
                    obstaclesInstantiated.Add(newObstacle);
                }

                // If there are inactive Obstacles, activate it
                newObstacle.transform.position = new Vector3(obstacleXPosition, obstacle.transform.localScale.y / 2, lastSpawnZ);
                newObstacle.SetActive(true);
                obstaclesDeactivated.Remove(newObstacle);
                obstaclesInstantiated.Add(newObstacle);
            }
        }

        if (lastSpawnZ > 219)
        {
            // Reduce lastSpawnZ to prevent to long periods without obstacles
            lastSpawnZ -= 109;
        }
    }
}
