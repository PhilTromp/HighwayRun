using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public RoadSpawner roadSpawner;
    // public ObstacleSpawner obstacleSpawner;
    // Start is called before the first frame update
    private void Start()
    {
        roadSpawner = GetComponent<RoadSpawner>();
        // obstacleSpawner = GetComponent<ObstacleSpawner>();
    }
    public void SpawnTriggerEnter(){
        roadSpawner.ExtendRoad();
        roadSpawner.SpawnObstacle();
        Debug.Log("jetzt wurde ein auto gespawnt");
        // obstacleSpawner.SpawnObstacle();
    }
}
