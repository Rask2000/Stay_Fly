using UnityEngine;
using UnityEngine.InputSystem;

public class FlyTilt : MonoBehaviour
{
    [SerializeField] private Transform flyModel;
    [SerializeField] private float tiltAngle = 20f;
    [SerializeField] private float tiltSpeed = 5f;

    private Vector2 moveInput;
    private float currentTilt = 0f;
    private Quaternion startRotation;

//getting the intial rotation
    void Start()
    {
        startRotation = flyModel.localRotation;
    }

//storing the input values from directional vector in the variable
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        //using just the x axis for the tilt, with tilt agle being how much it should.
        float targetTilt = -moveInput.x * tiltAngle;

//lerping towards the anlge, with tiltspeed being a variable that tells how fast
        currentTilt = Mathf.Lerp(
            currentTilt,
            targetTilt,
            tiltSpeed * Time.deltaTime
        );

//applying the til
        flyModel.localRotation =
            startRotation *
            Quaternion.Euler(0f, 0f, currentTilt);
    }
}
