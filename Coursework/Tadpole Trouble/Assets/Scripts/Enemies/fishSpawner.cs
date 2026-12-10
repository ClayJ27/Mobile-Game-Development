using UnityEngine;
using UnityEngine.Audio;

public class fishSpawner : MonoBehaviour
{

    public GameObject fish;
   // public Transform spawnPos; //Determines the location where fish spawn at


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Spawner"))
        {
            Transform spawnPosition = other.GetComponent<SpawnPoint>().spawnPos;
            Instantiate(fish, spawnPosition.position, spawnPosition.rotation); //Creates a fish at the attached spawn location

        }

    }
}
