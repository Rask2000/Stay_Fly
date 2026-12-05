
using UnityEngine;
using UnityEngine.InputSystem;

public class FlyMovement : MonoBehaviour
{
    //a bunch of fileds (serialized), so that they could easily be set and tested in the inspector.
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 180f;



    [Header("Flight")]
    [SerializeField] private float fallAcceleration = 6f;
    [SerializeField] private float liftAcceleration = 14f;
    [SerializeField] private float maxFallSpeed = 8f;
    [SerializeField] private float maxRiseSpeed = 6f;


    private Vector2 moveInput; 
    private Quaternion heading; 
    private bool fly;
    private float verticalVel;

//save starting rotation
    void Start()
    {
        heading = transform.rotation;
    }

//taking directional vector from the input
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }


    void Update()
    {
        float steering = moveInput.x; //x axis makes L R
        float throttle = moveInput.y; //y axis makes for forwards and backwards

        // how much should it turn?
        float turnAmount = steering * turnSpeed * Time.deltaTime;

        heading *= Quaternion.AngleAxis(
            turnAmount,
            Vector3.up
        );
//turns 
        transform.rotation = heading;

        // checking that a key is pressed and whether spacebar is, and stores that bool in fly
        fly = Keyboard.current != null &&
              Keyboard.current.spaceKey.isPressed;

        // the horizontal movement
        Vector3 movement = transform.forward * throttle;
        movement.y = 0f;

        transform.position += movement * moveSpeed * Time.deltaTime;

        

        // fly and fall
        if (fly)
        {
            verticalVel += liftAcceleration * Time.deltaTime;
        }
        else
        {
            verticalVel -= fallAcceleration * Time.deltaTime;
        }

        verticalVel = Mathf.Clamp(
            verticalVel,
            -maxFallSpeed,
            maxRiseSpeed
        );

        // vertical movement
        transform.position +=
            Vector3.up * verticalVel * Time.deltaTime;
    }
}
