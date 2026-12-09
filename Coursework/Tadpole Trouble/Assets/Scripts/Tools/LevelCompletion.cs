using UnityEngine;

public class LevelCompletion : MonoBehaviour
{
    public GameObject buttonDisplay;
    public GameObject completionMenu;


    void OnTriggerEnter2D(Collider2D other) // Checks if the player has passed the goal
    {
        if (other.CompareTag("Goal"))
        {
            Handheld.Vibrate();
            Time.timeScale = 0;
            buttonDisplay.SetActive(false);
            completionMenu.SetActive(true);
        }

    }
}
