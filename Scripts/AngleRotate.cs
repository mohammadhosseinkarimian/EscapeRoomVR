using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AngleRotate : MonoBehaviour
{
    public float rotationSpeed = 30.0f; // Degrees per second
    public float proximityThreshold = 4f; // Distance within which a lever can be interacted with
    private List<GameObject> angels = new List<GameObject>(); // List to hold levers
    private GameObject rightHand; // GameObject to hold the right hand reference
    private float targetRotationY = 0f; // Target rotation around the X-axis for active lever
    private GameObject angel1;
    private GameObject angel2;
    private GameObject angel3;

    void Start()
    {
        rightHand = GameObject.FindGameObjectWithTag("RightHand");
        angel1 = GameObject.FindGameObjectWithTag("angel1");
        angel2 = GameObject.FindGameObjectWithTag("angel2");
        angel3 = GameObject.FindGameObjectWithTag("angel3");
    }

    void Update()
    {

        
            
            if (CheckControllerProximity(angel1))
            {
                if (OVRInput.Get(OVRInput.Button.One))
                {
                    
                    GraduallyRotateLever(angel1, 0f);
                }
            }
            if (CheckControllerProximity(angel2))
            {
                if (OVRInput.Get(OVRInput.Button.One))
                {

                    GraduallyRotateLever(angel2, 90f);
                }
            }
            if (CheckControllerProximity(angel3))
            {
                if (OVRInput.Get(OVRInput.Button.One))
                {

                    GraduallyRotateLever(angel3, 180f);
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
        Quaternion currentRotation = lever.transform.localRotation;
        Quaternion targetRotationQ = Quaternion.Euler(currentRotation.eulerAngles.x, currentRotation.eulerAngles.y+90,  currentRotation.eulerAngles.z);
        lever.transform.localRotation = Quaternion.RotateTowards(currentRotation, targetRotationQ, rotationSpeed * Time.deltaTime);
    }
}