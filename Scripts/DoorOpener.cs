using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpener : MonoBehaviour
{
    private GameObject lever1, lever2, lever3, lever4, witch; 
    private Transform door; 
    private bool doorOpened = false;
    private float duration = 2.0f; // Duration of the door opening in seconds
    private AudioSource audioSource;
    private bool isaudio = false;

    void Start()
    { 
        lever1 = GameObject.FindGameObjectWithTag("Lever1");
        lever2 = GameObject.FindGameObjectWithTag("Lever2");
        lever3 = GameObject.FindGameObjectWithTag("Lever3");
        lever4 = GameObject.FindGameObjectWithTag("Lever4");
        witch = GameObject.FindGameObjectWithTag("witch");
        door = GameObject.FindGameObjectWithTag("Door1").transform;

        audioSource = GetComponent<AudioSource>();

    }

    void Update()
    {
        if (doorOpened) return; // Prevent checking again if the door is already opened


        if (CheckLeverRotation(lever1, -50f) && CheckLeverRotation(lever2, 30f) && CheckLeverRotation(lever3, -50f)
        && CheckLeverRotation(lever4, -50f))
        {

            witch.transform.position = new Vector3(33.67f, -6.14f, -15.88f);
            
            StartCoroutine(RotateDoor(new Vector3(0, -120, 0), duration)); // Rotate the door by -120 degrees on Y axis

            doorOpened = true; // This check only succeeds once
            
        }
        
    }

    IEnumerator RotateDoor(Vector3 byAngles, float inTime)
    {
        
        Quaternion closedPosition = door.rotation;
        // Calculating the 'open' position based on the provided angles
        Quaternion openPosition = Quaternion.Euler(door.eulerAngles + byAngles);

        yield return RotateTo(openPosition, inTime);

        // Close and open the door twice
        for (int i = 0; i < 3; i++)
        {
            // Close the door
            yield return RotateTo(closedPosition, inTime);
            // Open the door
            yield return RotateTo(openPosition, inTime);
        }

    }

    IEnumerator RotateTo(Quaternion targetRotation, float duration)
    {
        audioSource.Play();
        var fromAngle = door.rotation;
        for (var t = 0f; t < 1; t += Time.deltaTime / duration)
        {
            door.rotation = Quaternion.Lerp(fromAngle, targetRotation, t);
            yield return null;
        }
        door.rotation = targetRotation; 
    }


    bool CheckLeverRotation(GameObject lever, float targetRotation)
    {
        float currentRotation = NormalizeAngle(lever.transform.localEulerAngles.x);
        targetRotation = NormalizeAngle(targetRotation);

        return Mathf.Approximately(currentRotation, targetRotation) ||
               (currentRotation > targetRotation - 1f && currentRotation < targetRotation + 1f);
    }

    float NormalizeAngle(float angle)
    {
        angle = (angle > 180) ? angle - 360 : angle;
        return angle;
    }
}
