using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public float speed = 3.0f;
    private Transform cameraTransform;

    void Start()
    {
        cameraTransform = GameObject.Find("OVRCameraRig/TrackingSpace/CenterEyeAnchor").transform;
    }

    void Update()
    {
        if (OVRInput.Get(OVRInput.Button.Three))
        {
            Vector3 moveDirection = cameraTransform.forward;
            moveDirection.y = 0;
            moveDirection.Normalize();
            Vector3 nextPosition = transform.position + moveDirection * speed * Time.deltaTime;

            if (!Physics.CheckBox(nextPosition, transform.localScale / 2, Quaternion.identity, LayerMask.GetMask("Obstacle")))
            {
                transform.position = nextPosition;
            }
        }
    }
}
