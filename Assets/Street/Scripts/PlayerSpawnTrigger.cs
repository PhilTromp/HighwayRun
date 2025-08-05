using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawnTrigger : MonoBehaviour
{
    [Header("Insert the instantiated SpawnManager Object here")]
    public SpawnManager spawnManager;
    [Header("Insert the instantiated GamePlayManager Object here")]
    public GamePlayManager gamePlayManager;


    /* ## HANDLE THE COLLISIONS: 
                -> WITH THE SPAWN-TRIGGER (ROAD Object)
                -> WITH THE OBSTACLES (CAR Object)
    */
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RoadEndPoint"))
        {
            // When the Player hits the invisible Road ChildObject NextSpawnPoint the instantiated Road Objects in the List
            // -> see SpawnManager.cs
            spawnManager.SpawnTriggerEnter();
        }

        if (other.CompareTag("Obstacle"))
        {
            // When the Player hits an Object tagged Obstacle (CarObject)
            gamePlayManager.ResetGame();
        }
    }
}
