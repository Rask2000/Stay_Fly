
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    [Header("Movement")]
    [SerializeField] private float groundSpeed = 2f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float turnSpeed = 180f;

    [Header("Tilt")]
    [SerializeField] private float tiltAngle = 20f;
    [SerializeField] private float tiltSpeed = 5f;

    [Header("Flight")]
    [SerializeField] private float fallAcceleration = 6f;
    [SerializeField] private float liftAcceleration = 14f;
    [SerializeField] private float maxFallSpeed = 8f;
    [SerializeField] private float maxRiseSpeed = 6f;

    private Vector2 moveInput;
    private Quaternion heading;
    private float currentTilt;
    private bool fly;
    private float verticalVel;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        heading = transform.rotation;
    }
//taking directional vector from the input
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        float steering = moveInput.x; //x axis makes L R
        float throttle = moveInput.y;//y axis makes for forwards and backwards

        // how much should it turn?
        float turnAmount = steering * turnSpeed * Time.fixedDeltaTime;
        heading *= Quaternion.AngleAxis(turnAmount, Vector3.up);

        //using just the x axis for the tilt, with tilt agle being how much it should.
        float targetTilt = -steering * tiltAngle;
//lerping towards the anlge, with tiltspeed being a variable that tells how fast
        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            tiltSpeed * Time.fixedDeltaTime
        );

        Quaternion tilt = Quaternion.AngleAxis(
            currentTilt,
            Vector3.forward
        );

        Quaternion finalRotation = heading * tilt;

        // rotating
        rb.MoveRotation(finalRotation);
        rb.angularVelocity = Vector3.zero;

        // checking that a key is pressed and whether spacebar is, and stores that bool in fly
        fly = Keyboard.current != null &&
              Keyboard.current.spaceKey.isPressed;

        // mkaing sure that its not building up speed when something blocks it, so we dont generate more downfall when already on the floor for example.
        if (verticalVel < 0f && rb.linearVelocity.y > verticalVel)
        {
            verticalVel = rb.linearVelocity.y;
        }
        else if (verticalVel > 0f && rb.linearVelocity.y < verticalVel)
        {
            verticalVel = rb.linearVelocity.y;
        }

        // fly or fall
        if (fly)
        {
            verticalVel += liftAcceleration * Time.fixedDeltaTime;
        }
        else
        {
            verticalVel -= fallAcceleration * Time.fixedDeltaTime;
        }

        verticalVel = Mathf.Clamp(
            verticalVel,
            -maxFallSpeed,
            maxRiseSpeed
        );

        // horizontal movement
        Vector3 horizontal =
            finalRotation * Vector3.forward * throttle * moveSpeed;

        

        // velocity
        rb.linearVelocity = new Vector3(
            horizontal.x, 
            verticalVel,
            horizontal.z 
        );
    }
}
