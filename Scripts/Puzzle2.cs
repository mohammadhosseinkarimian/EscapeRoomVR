using System.Collections;
using UnityEngine;

public class Puzzle2 : MonoBehaviour
{
    private Transform door;
    public float duration = 2.0f; 
    private bool doorOpened = false;
    private AudioSource audioSource;
    GameObject deathObject;
    GameObject lifeObject;
    private Light lightComponent;
    private Color originalAmbientLight;
    private Color darkAmbientColor;

    private Vector3 gate1Position = new Vector3(24.115f, -5.7f, -6f);
    private Vector3 gate2Position = new Vector3(24.1f, -5.25f, -7.3f);
    public float approachSpeed = 0.01f; // Speed at which the object approaches the player
    private float startDistance = 4f; // Starting distance from the player
    private float endDistance = 1.5f; // Ending distance, after which the object will disappear
    private Transform mainCameraTransform;
    public GameObject cameraRig;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        deathObject = GameObject.FindGameObjectWithTag("death");
        lifeObject = GameObject.FindGameObjectWithTag("life");
        GameObject igniteObject = GameObject.FindGameObjectWithTag("Ignite");
        lightComponent = igniteObject.GetComponent<Light>();
        originalAmbientLight = RenderSettings.ambientLight;
        ColorUtility.TryParseHtmlString("#080808", out darkAmbientColor);
        mainCameraTransform = Camera.main.transform;
        Debug.Log("Start");
        //Debug.Log(lifeObject.transform.position.y);
    }

    void Update()
    {
        if (doorOpened) return;


        if (IsObjectAbove(deathObject, gate1Position) && IsObjectAbove(lifeObject, gate2Position))
        {




            if (!doorOpened)
            {




                doorOpened = true;
                StartCoroutine(FlickerLight());

            }
        }
        
        
    }

   

    IEnumerator FlickerLight()
    {

        Vector3 startPosition = new Vector3(31.42f, -6.023f, -7f);
  
        //startPosition.y = -6.0f;
        Vector3 targetPosition = new Vector3(27.42f, -6.023f, -7);
        transform.position = startPosition;
        gameObject.SetActive(true);
        audioSource.Play();
        float journey = 0f; // Track the journey distance

        while (journey <= 1f)
        {
            lightComponent.enabled = !lightComponent.enabled;
            Debug.Log(journey);
            RenderSettings.ambientLight = lightComponent.enabled ? originalAmbientLight : darkAmbientColor;

            //yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            journey += Time.deltaTime * approachSpeed / Vector3.Distance(startPosition, targetPosition);

            Vector3 newPosition = Vector3.Lerp(startPosition, targetPosition, journey);
            //newPosition.y = -6.023f; // Enforce the y position
            transform.position = new Vector3(newPosition.x,-6.023f, newPosition.z);

            //transform.LookAt(mainCameraTransform);
            yield return null;

        }

        RenderSettings.ambientLight = darkAmbientColor;
        cameraRig.transform.position = new Vector3(21.1f, -5.9f, -16.1f);

        lightComponent.enabled = true;
        RenderSettings.ambientLight = originalAmbientLight;
        yield return new WaitForSeconds(1f);

        gameObject.SetActive(false);


    }

    bool IsObjectAbove(GameObject obj, Vector3 basePosition)
    {
        float proximityThreshold = 0.2f;
        bool isXClose = Mathf.Abs(obj.transform.position.x - basePosition.x) <= proximityThreshold;
        bool isZClose = Mathf.Abs(obj.transform.position.z - basePosition.z) <= proximityThreshold;
        return obj.transform.position.y > basePosition.y && isXClose && isZClose;
    }
}
