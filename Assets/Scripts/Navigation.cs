using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Navigation : MonoBehaviour
{
    public List<GameObject> waypoints;
    public int actualPoint = 0;
    public Material passedTexture;

    public GameObject textbox;

    // Start is called before the first frame update
    void Start()
    {
        textbox.gameObject.SetActive(false);
    }

    void OnDrawGizmos()
    {
        if (actualPoint <= waypoints.Count)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(waypoints[actualPoint].transform.position, transform.position);
            Gizmos.color = Color.yellow;
            for (int i = 0; i < waypoints.Count - 1; i++)
            {
                Gizmos.DrawLine(waypoints[i].transform.position, waypoints[i + 1].transform.position);
            }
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
            textbox.SetActive(true);
            Invoke("HideText", 4);

            actualPoint++;
        }
    }

    void HideText()
    {
        textbox.SetActive(false);
    }
}
