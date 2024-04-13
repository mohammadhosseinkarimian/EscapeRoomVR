using UnityEngine;
using System.Collections.Generic;

public class LeverRotation : MonoBehaviour
{
    public float rotationSpeed = 30.0f; // Degrees per second
    public float proximityThreshold = 0.8f; // Distance within which a lever can be interacted with
    private List<GameObject> levers = new List<GameObject>(); // List to hold levers
    private GameObject rightHand; // GameObject to hold the right hand reference
    private float targetRotationX = 0f; // Target rotation around the X-axis for active lever

    void Start()
    {
        rightHand = GameObject.FindGameObjectWithTag("RightHand");
        levers.Add(GameObject.FindGameObjectWithTag("Lever1"));
        levers.Add(GameObject.FindGameObjectWithTag("Lever2"));
        levers.Add(GameObject.FindGameObjectWithTag("Lever3"));
        levers.Add(GameObject.FindGameObjectWithTag("Lever4"));

    }

    void Update()
    {

        foreach (var lever in levers)
        {
            // Check proximity for each lever
            if (CheckControllerProximity(lever))
            {
                // If "A" button is pressed and the lever is close to the right hand
                if (OVRInput.Get(OVRInput.Button.One))
                {
                    targetRotationX = 30f; // Set target rotation to +30 degrees
                    GraduallyRotateLever(lever, targetRotationX);
                }
                // If "B" button is pressed and the lever is close to the right hand
                else if (OVRInput.Get(OVRInput.Button.Two))
                {
                    targetRotationX = -50f; // Set target rotation to -30 degrees
                    GraduallyRotateLever(lever, targetRotationX);
                }

                // Apply the rotation logic to the lever
                
            }
        }
    }

    bool CheckControllerProximity(GameObject lever)
    {
        // Use the hand's position for the proximity check
        return Vector3.Distance(rightHand.transform.position, lever.transform.position) <= proximityThreshold;
    }

    void GraduallyRotateLever(GameObject lever, float targetRotation)
    {
        // Gradually rotate the lever towards the target rotation
        Quaternion currentRotation = lever.transform.localRotation;
        Quaternion targetRotationQ = Quaternion.Euler(targetRotation, currentRotation.eulerAngles.y, currentRotation.eulerAngles.z);
        lever.transform.localRotation = Quaternion.RotateTowards(currentRotation, targetRotationQ, rotationSpeed * Time.deltaTime);
    }
}


