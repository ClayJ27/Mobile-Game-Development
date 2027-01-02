using System;
using System.Runtime.InteropServices;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class player_movement : MonoBehaviour
{
    public float horizontalSpeed;
    public float verticalSpeed;
    public Vector3 tilt;
    Rigidbody2D rb;
    float xInput;
    float yInput;
    //public Animator animations;
    public InputActionReference move;
    //public InputActionReference restart;
    public InputActionReference pause;
    //public InputActionReference menu;
    //public InputActionReference close; //Closing the pause menu
    private Vector2 _moveDirection;
    private Vector2 screenBounds;
    public GameObject pauseMenu;
    //public GameObject settingsMenu;
    public GameObject buttonDisplay;
    public bool paused;
    public bool menuOpen;
    public bool gyroEnabled;
    public Image tiltButton;
    public Image joystick;
    public Image resetButton;



    void Awake() => rb = GetComponent<Rigidbody2D>();



    void Start()
    {
        paused = false; //starts the game unpaused
        menuOpen = false; //starts the game with the settings menu closed

        //Makes it so the tilt controls option is only available on compatible devices
        if (UnityEngine.InputSystem.Accelerometer.current != null)
        {
            tiltButton.gameObject.SetActive(true);
        }
        else
        {
            tiltButton.gameObject.SetActive(false);
        }

        //Only shows the on-screen joystick if tilt controls are disabled
        if (!gyroEnabled)
        {
            joystick.gameObject.SetActive(true);
            resetButton.gameObject.SetActive(false);
        }
        else
        {
            joystick.gameObject.SetActive(false);
            resetButton.gameObject.SetActive(true);
        }

        screenBounds = Camera.main.ScreenToWorldPoint(new Vector2(Screen.width, Screen.height));
    }

    // Update is called once per frame
    void Update()
    {
        if (paused == true)
        {
        pauseMenu.SetActive(true);
        buttonDisplay.SetActive(false);
        Time.timeScale = 0;
        }
        else
        {
        pauseMenu.SetActive(false);
        buttonDisplay.SetActive(true);
        Time.timeScale = 1;
        }
        //if (menuOpen == true)
        //{
        //settingsMenu.SetActive(true);
        //buttonDisplay.SetActive(false);
        //Time.timeScale = 0;
        //}
        //else
        //{
        //settingsMenu.SetActive(false);
        //buttonDisplay.SetActive(true);
        //Time.timeScale = 1;
        //}
        if (!gyroEnabled)
        {
            _moveDirection = move.action.ReadValue<Vector2>();
        }
        else
        {
            //Scripting help from https://www.youtube.com/watch?v=yyBp6YA21N0&t=7s
            tilt = Accelerometer.current.acceleration.ReadValue();
            //tilt = Input.acceleration.x; // Get horizontal acceleration input without inverting direction

            // Clamp position within specified range
            float clampedX = Mathf.Clamp(transform.position.x, -7.5f, 7.5f);
            transform.position = new Vector2(clampedX, transform.position.y);
        }
        //if (restart.action.triggered)
        //{
        //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); //Reloads the game when restart button is pressed
        //}
        if (pause.action.triggered)
        { 
            if (paused == false)
            {
                paused = true;
            }
            else
            {
                paused = false;
            }
        }
        //if (menu.action.triggered)
        //{
        //menuOpen = true;
        //}
        //if (close.action.triggered)
        //{
        //menuOpen = false;
        //}
    }


    void FixedUpdate()
    {
        //Help with code for setting animations comes from https://www.youtube.com/watch?v=AdQz2wStdLY&t=1s
        if (!gyroEnabled)
        {
            rb.linearVelocity = new Vector2(_moveDirection.x * horizontalSpeed, 0f);
        }
        else
        {
            //Ensures the player only moves horizontally by only taking X axis movement, prevents player from falling instead of rising
            tilt[1] = 0;
            tilt[2] = 0;
            rb.linearVelocity = tilt * horizontalSpeed;
        }

        //Coding help from https://www.youtube.com/watch?v=qnr42UXQ0kc&t=5s
        float clampedX = Mathf.Clamp(transform.position.x, -screenBounds.x, screenBounds.x);
        Vector2 playerPosition = transform.position;
        playerPosition.x = clampedX;
        transform.position = playerPosition;
    }


    void OnApplicationPause(bool pauseStatus)
    {
        paused = true;
    }

    void OnApplicationFocus(bool hasFocus)
    {

        if (hasFocus)
        {
            paused = false;
        }
        else
        {
            paused = true;
        }
    }

    public void changeGyro()
    {
        if (!gyroEnabled)
        {
            InputSystem.EnableDevice(Accelerometer.current);
            gyroEnabled = true;
            resetButton.gameObject.SetActive(true);
            joystick.gameObject.SetActive(false);
        }
        else
        {
            InputSystem.DisableDevice(Accelerometer.current);
            gyroEnabled = false;
            resetButton.gameObject.SetActive(false);
            joystick.gameObject.SetActive(true);
        }
    }


    public void resetGyro() 
    {
        tilt[0] = 0; //Resets X axis accelerometer movement
    }
}