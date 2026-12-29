using UnityEngine;

public class EndlessSpawning : MonoBehaviour
{
    public GameObject pollution;
    public GameObject fish;
    public float timeSurvived;
    public float timeSinceSpawn;
    public float spawnIntervals;
    public int score;
    int enemySelector;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnIntervals = 20;
        timeSurvived = 0;
        timeSinceSpawn = 0;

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
            enemySelector = Random.Range(1, 2);
            
            if(enemySelector == 1)
            {
                //Transform spawnPosition = other.GetComponent<SpawnPoint>().spawnPos;
                //Instantiate(fish, spawnPosition.position, spawnPosition.rotation); //Creates a fish at the attached spawn location
            }
            else
            {
                //Transform spawnPosition = other.GetComponent<SpawnPoint>().spawnPos;
                //Instantiate(fish, spawnPosition.position, spawnPosition.rotation); //Creates a fish at the attached spawn location
            }
        }
    }


}
