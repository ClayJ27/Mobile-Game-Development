using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelCompletion : MonoBehaviour
{
    public GameObject buttonDisplay;
    public GameObject completionMenu;
    public AudioSource audioSource;
    public AudioClip victorySound;
    public Automatic_movement cameraMovement;
    public Automatic_movement backgroundMovement;


    void OnTriggerEnter2D(Collider2D other) // Checks if the player has passed the goal
    {
        if (other.CompareTag("Goal"))
        {
            Handheld.Vibrate();
            audioSource.PlayOneShot(victorySound);
            Time.timeScale = 0;
            buttonDisplay.SetActive(false);
            completionMenu.SetActive(true);
            cameraMovement.enabled = false;
            backgroundMovement.enabled = false;
        }
 
    }

}
