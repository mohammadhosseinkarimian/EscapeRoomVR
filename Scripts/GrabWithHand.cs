using System.Collections.Generic;
using UnityEngine;

public class GrabWithHand : MonoBehaviour
{
    private Dictionary<string, Transform> taggedObjectsTransforms = new Dictionary<string, Transform>();
    private Dictionary<string, bool> isHoldingObjects = new Dictionary<string, bool>()
    {
        { "Letter1", false },
        { "Letter2", false },
        { "Letter3", false },
        { "Letter4", false },
        { "life", false },
        { "death", false }
    };

    private Transform handTransform;

    void Start()
    {
        taggedObjectsTransforms["Letter1"] = FindObjectWithTag("Letter1");
        taggedObjectsTransforms["Letter2"] = FindObjectWithTag("Letter2");
        taggedObjectsTransforms["Letter3"] = FindObjectWithTag("Letter3");
        taggedObjectsTransforms["Letter4"] = FindObjectWithTag("Letter4");
        taggedObjectsTransforms["life"] = FindObjectWithTag("life");
        taggedObjectsTransforms["death"] = FindObjectWithTag("death");

        GameObject handGameObject = GameObject.FindGameObjectWithTag("RightHand");
        if (handGameObject != null)
        {
            handTransform = handGameObject.transform;
        }
        else
        {
            Debug.LogError("No GameObject found with the tag 'RightHand'");
        }
    }

    Transform FindObjectWithTag(string tag)
    {
        GameObject obj = GameObject.FindGameObjectWithTag(tag);
        if (obj != null)
        {
            return obj.transform;
        }
        else
        {
            Debug.LogError($"No GameObject found with the tag '{tag}'");
            return null;
        }
    }

    void Update()
    {
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            Debug.Log("Button A is pressed");
            foreach (var kvp in isHoldingObjects)
            {
                if (!kvp.Value && IsPlayerNearObject(kvp.Key))
                {
                    PickUpObject(kvp.Key);
                    break;
                }
            }
        }
        else if (OVRInput.GetUp(OVRInput.Button.One))
        {
            foreach (var kvp in new Dictionary<string, bool>(isHoldingObjects))
            {
                if (kvp.Value)
                {
                    DropObject(kvp.Key);
                }
            }
        }
    }

    bool IsPlayerNearObject(string tag)
    {
        Transform objTransform = taggedObjectsTransforms[tag];
        if (objTransform != null)
        {
            float distanceToObject = Vector3.Distance(objTransform.position, transform.position);
            return distanceToObject <= 0.5f;
        }
        return false;
    }

    void PickUpObject(string tag)
    {
        Transform objTransform = taggedObjectsTransforms[tag];
        if (objTransform != null)
        {
            Rigidbody objRb = objTransform.GetComponent<Rigidbody>();
            if (objRb != null)
            {
                objRb.isKinematic = true;
            }

            objTransform.SetParent(handTransform);
            objTransform.localPosition = Vector3.zero;
            isHoldingObjects[tag] = true;
        }
    }

    void DropObject(string tag)
    {
        Transform objTransform = taggedObjectsTransforms[tag];
        if (objTransform != null)
        {
            Rigidbody objRb = objTransform.GetComponent<Rigidbody>();
            if (objRb != null)
            {
                objTransform.SetParent(null);

                objRb.isKinematic = false;
                objRb.useGravity = true;

                Vector3 controllerVelocity = OVRInput.GetLocalControllerVelocity(OVRInput.Controller.RTouch);
                objRb.velocity = controllerVelocity;

                Vector3 controllerAngularVelocity = OVRInput.GetLocalControllerAngularVelocity(OVRInput.Controller.RTouch);
                objRb.angularVelocity = controllerAngularVelocity;
            }

            isHoldingObjects[tag] = false;
        }
    }

}
