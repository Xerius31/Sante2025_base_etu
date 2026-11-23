using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Navigation : MonoBehaviour
{
    public List<GameObject> waypoints;
    public int actualPoint = 0;
    public Material passedTexture;

    // Start is called before the first frame update
    void Start()
    {

    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(waypoints[actualPoint].transform.position, transform.position);
        Gizmos.color = Color.yellow;
        for (int i = 0; i < waypoints.Count - 1; i++)
        {
            Gizmos.DrawLine(waypoints[i].transform.position, waypoints[i + 1].transform.position);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (actualPoint == waypoints.Count)
        {
            return;
        }
        if (Vector3.Distance(transform.position, waypoints[actualPoint].transform.position) <= 1f)
        {
            waypoints[actualPoint].GetComponent<MeshRenderer>().material = passedTexture;
            Debug.Log("Checkpoint Passed");
            actualPoint++;
        }
    }
}
