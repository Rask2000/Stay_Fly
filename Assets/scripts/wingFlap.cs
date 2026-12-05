using UnityEngine;

public class wingFlap : MonoBehaviour
{
    [SerializeField] public Transform leftWing;
    [SerializeField] public Transform rightWing;
    [SerializeField] private Transform wingRPivot;
    [SerializeField] private Transform wingLPivot;
    private Quaternion leftStartRotation;
    private Quaternion rightStartRotation;

    public float speed = 30f;
    public float angle = 25f;

    private int floorContacts = 0;   // NEW: how many floor colliders we're touching

    void Start()
    {
        rightStartRotation = wingRPivot.localRotation;
        leftStartRotation = wingLPivot.localRotation;
    }

    // NEW
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("floor"))
            floorContacts++;
    }

    // NEW
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("floor"))
            floorContacts = Mathf.Max(0, floorContacts - 1);
    }

    void Update()
    {
        // NEW: on the floor, rest the wings in their starting pose and stop flapping
        if (floorContacts > 0)
        {
            wingRPivot.localRotation = rightStartRotation;
            wingLPivot.localRotation = leftStartRotation;
            return;
        }

        float flap = Mathf.Sin(Time.time * speed) * angle;

        wingRPivot.localRotation = rightStartRotation * Quaternion.Euler(0, flap, 0);
        wingLPivot.localRotation = leftStartRotation * Quaternion.Euler(0, -flap, 0);
    }
}