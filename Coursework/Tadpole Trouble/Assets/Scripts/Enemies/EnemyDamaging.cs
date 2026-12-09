using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;

public class EnemyDamaging : MonoBehaviour
{

    public player_movement playerMovement;
    public Automatic_movement automaticMovement;
    public SpriteRenderer playerSprite;
    public GameObject gameOver;
    public GameObject buttonDisplay;
    public AudioSource audioSource;
    public AudioClip deathSound;
    public bool dead;


    void Start()
    {
        dead = false; 
        gameOver.SetActive(false);
    }


    void Update()
    {
        if (dead == true)
        {
            gameOver.SetActive(true);
            buttonDisplay.SetActive(false);
            Time.timeScale = 0;
        }
    }


    void OnTriggerEnter2D(Collider2D other) 
    {
        if (other.CompareTag("Enemy"))
        {
            Handheld.Vibrate();
            Destroy(other.gameObject);
            playerSprite.enabled = false;
            playerMovement.enabled = false;
            automaticMovement.enabled = false;
            audioSource.PlayOneShot(deathSound);
            dead = true;

        }

    }
}
