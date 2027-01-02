using UnityEditor;
using UnityEngine;

public class EndlessSpawning : MonoBehaviour
{

    public float timeSurvived;
    public float timeSinceSpawn;
    public float spawnIntervals;
    public int score;
    public GameObject pollution;
    public GameObject pollutionSpawner;
    public GameObject fishSpawner;
    public GameObject fish;
    int enemySelector;
    private Vector2 screenBounds;
    private float minSpawn;
    private float maxSpawn;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnIntervals = 20;
        timeSurvived = 0;
        timeSinceSpawn = 20;
        enemySelector = 0;

        //Gets the correct boundaries for spawning objects for the specific device's screen size
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
        minSpawn = -screenBounds.x;
        maxSpawn = screenBounds.x;
    }

    // Update is called once per frame
    void Update()
    {
        timeSurvived += Time.deltaTime;
        timeSinceSpawn += Time.deltaTime;

        //Increases difficulty the longer the player survives
        if (timeSurvived >= 300)
        {
            spawnIntervals = 3;
        }
        else if (timeSurvived >= 180)
        {
            spawnIntervals = 5;
        }
        else if (timeSurvived >= 90)
        {
            spawnIntervals = 10;
        }
        else if (timeSurvived >= 60)
        {
            spawnIntervals = 15;
        }

        if (timeSinceSpawn >= spawnIntervals)
        {
            timeSinceSpawn = 0;
            enemySelector = Random.Range(1, 3);

            if (enemySelector == 1)
            {
                for (int objectsSpawned = 0; objectsSpawned < 3; objectsSpawned++) //Creates a set of 3 pollution objects at once
                {
                    //Spawns the pollution object from the top of the screen at a random X location on the screen
                    Transform pollutionLocation = pollutionSpawner.transform;
                    Vector3 pollutionPosition = new Vector3(Random.Range(minSpawn, maxSpawn), 0, 0f); // Chooses random spawn location
                    pollutionPosition[1] = pollutionLocation.position.y;
                    Instantiate(pollution, pollutionPosition, Quaternion.identity); //Creates the pollution object at the attached spawn location
                }
            }
            else if(enemySelector == 2)
            {
                Transform fishPosition = fishSpawner.transform;
                Instantiate(fish, fishPosition.position, fishPosition.rotation); //Creates a fish at the attached spawn location
            }
        }
    }


}
