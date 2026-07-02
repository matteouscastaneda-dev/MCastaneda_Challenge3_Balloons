using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManagerX : MonoBehaviour
{
    [Header("PlayerReference")]
    [SerializeField] private GameObject PlayerRef;
    private PlayerControllerX playerControllerScript;

    public GameObject[] objectPrefabs;
    private float spawnDelay = 2;
    private float spawnInterval = 1.5f;

    // Start is called before the first frame update
    void Start()
    {
        playerControllerScript = PlayerRef.GetComponent<PlayerControllerX>();
        InvokeRepeating("SpawnObjects", spawnDelay, spawnInterval);
    }

    // Spawn obstacles
    void SpawnObjects()
    {
        // Set random spawn location and random object index
        Vector3 spawnLocation = new Vector3(30, Random.Range(5, 15), 0);
        int index = Random.Range(0, objectPrefabs.Length);

        //Passing the playerControllerScript to spawnedPrefabs
        if (!playerControllerScript.gameOver)
        {
            GameObject newSpawn = Instantiate(objectPrefabs[index], spawnLocation, objectPrefabs[index].transform.rotation);

            MoveLeftX moveLeftScript = newSpawn.GetComponent<MoveLeftX>();

            if(moveLeftScript != null)
            {
                moveLeftScript.SetPlayerController(playerControllerScript);
            }    

        }

    }
}
