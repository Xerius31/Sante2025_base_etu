using System.Collections;
using System.Collections.Generic;
using Unity.Burst.CompilerServices;
using UnityEngine;

public class raycasting : MonoBehaviour
{

    LayerMask layerMask;
    public float distance = 2;
    public int numberOfRays = 90;

    void Awake()
    {
        layerMask = LayerMask.GetMask("Wall", "Character");
    }

    void FixedUpdate()
    {

        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(1, 0, 1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(1, 0, -1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(-1, 0, 1) * distance * 1.1f), Color.red);
        Debug.DrawRay(transform.position, transform.TransformDirection(new Vector3(-1, 0, -1) * distance * 1.1f), Color.red);

        float ratio = 360f / numberOfRays;

        for (int i = 0; i < numberOfRays; i++)
        {
            RaycastHit hit;
            Vector3 direction = transform.TransformDirection(
                Quaternion.Euler(0f, i * ratio, 0f) * Vector3.forward
            );

            if (Physics.Raycast(transform.position, direction, out hit, distance))
            {
                Debug.DrawRay(transform.position, direction * hit.distance, Color.yellow);
            }
            else
            {
                Debug.DrawRay(transform.position, direction * distance, Color.white);
            }
        }
    }
}
