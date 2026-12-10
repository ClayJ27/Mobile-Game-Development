using UnityEngine;
using UnityEngine.Audio;

public class fishSpawner : MonoBehaviour
{

    public GameObject fish;
    public Transform spawnPos; //Determines the location where fish spawn at


    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Spawner"))
        {
            Instantiate(fish, spawnPos.position, spawnPos.rotation); //Creates a fish at the attached spawn location

        }

    }
}
