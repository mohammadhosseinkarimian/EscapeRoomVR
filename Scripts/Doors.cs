using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Doors : MonoBehaviour
{
    private Transform door;
    private Transform door2;
    private bool doorOpened = false;
    private float duration = 2.0f;
    public GameObject cameraRig;
    private GameObject witch;

    // Start is called before the first frame update
    void Start()
    {
        door = GameObject.FindGameObjectWithTag("Left").transform;
        door2 = GameObject.FindGameObjectWithTag("Right").transform;
        witch = GameObject.FindGameObjectWithTag("witch");
    }

    // Update is called once per frame
    void Update()
    {
        if (doorOpened) return;

        if (cameraRig.transform.position.z >= -8.3f)
        {


            StartCoroutine(RotateDoor(new Vector3(0, 120, 0), duration)); // Rotate the door by 120 degrees on Y axis

            doorOpened = true;
            witch.SetActive(false);
        }
    }
    IEnumerator RotateDoor(Vector3 byAngles, float inTime)
    {
        var fromAngle = door.rotation;
        var toAngle = Quaternion.Euler(door.eulerAngles + byAngles);
        for (var t = 0f; t < 1; t += Time.deltaTime / inTime)
        {
            door.rotation = Quaternion.Lerp(fromAngle, toAngle, t);
            yield return null;
        }
        door.rotation = toAngle; 

        fromAngle = door2.rotation;
        toAngle = Quaternion.Euler(door2.eulerAngles - byAngles);
        for (var t = 0f; t < 1; t += Time.deltaTime / inTime)
        {
            door2.rotation = Quaternion.Lerp(fromAngle, toAngle, t);
            yield return null;
        }
        door2.rotation = toAngle;
    }
}
