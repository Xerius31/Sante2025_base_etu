using hapticDriver;
using Unity.Mathematics;
using UnityEngine;
using UnityEditor;
using Timer = System.Threading.Timer;


public class raycasting : MonoBehaviour
{

    /* --- raycast --- */

    /*LayerMask layerMask;*/
    public float distance = 2f;
    public int numberOfRays = 90;
    public float ratioMin = 0.15f;


    /* --- vibration --- */

    public bool useMock = true;
    public VibrationManager vibManager;


    // the Start function is called when a script is enabled
    public void Start()
    {
        this.vibManager = new(useMock);
        this.vibManager.InitDriver();
        /*layerMask = LayerMask.GetMask("Wall", "Character");*/
    }

    void FixedUpdate()
    {

        // each parts : Forward, Back, Right, Left
        int[] nbOfRaysTrigger = { 0, 0, 0, 0 };
        float[] distMin = { Mathf.Infinity, Mathf.Infinity, Mathf.Infinity, Mathf.Infinity };

        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(1, 0, 1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(1, 0, -1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(-1, 0, 1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(-1, 0, -1) * distance * 1.1f), Color.red);

        float ratio = 360f / numberOfRays;
        for (int i = 0; i < numberOfRays; i++)
        {
            RaycastHit hit;
            Vector3 localDirection = transform.TransformDirection(
                Quaternion.Euler(0f, i * ratio, 0f) * Vector3.forward
            );
            Vector3 direction = transform.TransformDirection(localDirection);

            if (Physics.Raycast(transform.position, direction, out hit, distance))
            {
                int dir = AffectDirection(localDirection);

                nbOfRaysTrigger[dir]++;
                distMin[dir] = math.min(distMin[dir], hit.distance);

                Debug.DrawRay(transform.position, direction * hit.distance, Color.yellow);
            }
            else
            {
                Debug.DrawRay(transform.position, direction * distance, Color.white);
            }
        }
        int[] intensities = { 0, 0, 0, 0 };
        bool use = false;
        for (int i = 0; i < 4; i++)
        {
            if (nbOfRaysTrigger[i] >= (int)(ratioMin * numberOfRays / 4))
            {
                use = true;
                Debug.Log($"Trigger {(Directions)i} : {distMin[i]}");
                intensities[i] = (int)(120 - 120 * math.pow(distMin[i] / distance, 2));
            }
        }
        if (use)
        {
            this.vibManager.playOne(intensities);
        }
    }

    int AffectDirection(Vector3 localDirection)
    {
        if (localDirection.z > 0)
        {
            if (localDirection.z > math.abs(localDirection.x))
                return (int)Directions.FORWARD;
            if (localDirection.x > 0)
                return (int)Directions.RIGHT;
            return (int)Directions.LEFT;
        }
        else
        {
            if (math.abs(localDirection.z) > math.abs(localDirection.x))
                return (int)Directions.BACK;
            if (localDirection.x > 0)
                return (int)Directions.RIGHT;
            return (int)Directions.LEFT;
        }
    }

    enum Directions { FORWARD, BACK, RIGHT, LEFT };

}
