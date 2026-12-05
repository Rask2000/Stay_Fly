using UnityEngine;

public class LampAttractor : MonoBehaviour
{
    private float attractionRadius = 16f;
    private float attractionForce = 120f;

    private Transform player;
    private Rigidbody playerRb;

    [Header("Light Exposure")]
    [SerializeField] private float exposureRadius = 5f;
    private float maxExposure = 8f;

public float ExposureRadius => exposureRadius;
    public float MaxExposure => maxExposure;

    public static readonly System.Collections.Generic.List<LampAttractor> AllLamps
        = new System.Collections.Generic.List<LampAttractor>();

    void Start()
    {
        //this script is on the lamps, and looks for objects with the tag player
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

//if it finds is, it sets variables with position and rb component
        if (playerObject != null)
        {
            player = playerObject.transform;
            playerRb = playerObject.GetComponent<Rigidbody>();
        }
    }

    void FixedUpdate()
    {
        //safety
        if (player == null || playerRb == null)
            return;
//getting the directs between lamp and player
        Vector3 direction = transform.position - player.position; 

    // magnitude of that direction varible is its lenght, meaning that it tells the distance bewtween the object and the player.
        float distance = direction.magnitude;

//if that distance is smaller than the set attraction radius, then it uses a rb method add force, that pushes rigidbodies taking in account its mass.
        if (distance < attractionRadius)
        {
            direction.Normalize();

            playerRb.AddForce(
                direction * attractionForce,
                ForceMode.Force
            );
        }
    }

    //if something has this script it adds itself to the list, removes it too below.
    void OnEnable()
    {
        AllLamps.Add(this);
    }

    void OnDisable()
    {
        AllLamps.Remove(this);
    }
}
