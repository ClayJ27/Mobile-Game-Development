using UnityEngine;

public class EndlessSpawning : MonoBehaviour
{

    public float timeSurvived;
    public float timeSinceSpawn;
    public float spawnIntervals;
    public int score;
    public GameObject pollutionPattern1;
    public GameObject pollutionPattern2;
    public GameObject pollutionPattern3;
    public GameObject pollutionPattern4;
    public GameObject pollutionPattern5;
    public GameObject pollutionSpawner;
    public GameObject fishSpawner;
    public GameObject fish;
    int enemySelector;
    int patternSelector;
    GameObject selectedPattern;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnIntervals = 20;
        timeSurvived = 0;
        timeSinceSpawn = 20;
        enemySelector = 0;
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
            
            if(enemySelector == 1)
            {
                patternSelector = Random.Range(1, 6);

                if (patternSelector == 1)
                {
                    selectedPattern = pollutionPattern1;
                }
                else if (patternSelector == 2)
                {
                    selectedPattern = pollutionPattern2;
                }
                else if (patternSelector == 3)
                {
                    selectedPattern = pollutionPattern3;
                }
                else if (patternSelector == 4)
                {
                    selectedPattern = pollutionPattern4;
                }
                else if (patternSelector == 5)
                {
                    selectedPattern = pollutionPattern5;
                }

                Transform pollutionPosition = pollutionSpawner.transform;
                Instantiate(selectedPattern, pollutionPosition.position, pollutionPosition.rotation); //Creates the selected pollution pattern at the attached spawn location
            }
            else if(enemySelector == 2)
            {
                Transform fishPosition = fishSpawner.transform;
                Instantiate(fish, fishPosition.position, fishPosition.rotation); //Creates a fish at the attached spawn location
            }
        }
    }


}
