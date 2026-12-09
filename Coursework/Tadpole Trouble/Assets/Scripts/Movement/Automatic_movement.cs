using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Automatic_movement : MonoBehaviour
{
    public float currentSpeed;
    public float defaultSpeed;
    Rigidbody2D rb;
    public InputActionReference speed_up;
    public bool boosting; //Determines if the player has the speed boost applied or not
    public bool can_boost;
    private float boost_cooldown = 1f; //Forces the player to wait 1 second between changing speeds
    private float since_boost = 0f;

    void Awake() => rb = GetComponent<Rigidbody2D>();


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultSpeed = 2;
        currentSpeed = defaultSpeed;
        boosting = false; //Player starts the game at default speed
        can_boost = true; //Player can speed up the frame the game starts
    }

    // Update is called once per frame
    void Update()
    {
        rb.transform.Translate(new Vector2(0f, currentSpeed) * Time.deltaTime);
        if (speed_up.action.WasPressedThisFrame() && !boosting && can_boost)
        {
            can_boost = false;
            since_boost = 0;
            boosting = true;
            currentSpeed = defaultSpeed * 3;
        }
        if (speed_up.action.WasPressedThisFrame() && boosting && !can_boost)
        {
            boosting = false;
            currentSpeed = defaultSpeed;
        }
        if (!can_boost)
        {
            since_boost += Time.deltaTime;
            if (since_boost >= boost_cooldown)
            {
                can_boost = true;
            }
        }


    }


}