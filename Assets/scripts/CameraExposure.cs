using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraExposure : MonoBehaviour
{
    //just to make it easy to drop on the component in inspector
    [SerializeField] private Volume volume;

//making a color adjustments variable
    private ColorAdjustments colorAdjustments;

    void Start()
    {
        //find the color adjustments and save it in the field colorAdjustmens
        volume.profile.TryGet(out colorAdjustments);
    }


    void Update()
    {
        //safety
        if (colorAdjustments == null)
            return;

//i create a variable for the brightness, and initialise at 0 for no added brightness
        float strongestExposure = 0f;

//going through the lamps that has the lamp attractor script
        foreach (LampAttractor lamp in LampAttractor.AllLamps)
        {
            //this methods checks the distance to a lamp or every lamp actually but as were inside the loop it as lamp for this current running through
            float distance = Vector3.Distance(
                transform.position,
                lamp.transform.position
            );

//the lamp has a range, if the fly is out of the range it doesn add exposure, if it is in range then we enter the statement
            if (distance < lamp.ExposureRadius)
            {
                //distance over radius is how far the fly is from the lamp as a fraction (kept under 0 this way, so we can keep it 0-1) this is subtracted away from 1
                float closeness = 1f - (distance / lamp.ExposureRadius);

//the closer we are the smaller the fraction, resulting closeness to be closer to 1 which is multiplicated to MaxExposure with 1 being max.
                float exposure = closeness * lamp.MaxExposure;

//chooses the one of the two that is stronger and updates it in the variable
                strongestExposure = Mathf.Max(
                    strongestExposure,
                    exposure
                );
            }
        }
//setting it to the value
        colorAdjustments.postExposure.value = strongestExposure;
    }
}