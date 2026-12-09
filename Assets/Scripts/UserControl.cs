using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.Progress;

public class UserControl : MonoBehaviour
{

    public float linearSpeed = 1;
    public float angularSpeed = 90;

    /* --- log hits ---*/
    private CsvWriter writer = new CsvWriter();

    // Start is called before the first frame update
    void Start()
    {
        writer.filename = System.DateTime.Now.ToString("MM-dd-HH-mm-ss") + "-hit-log";
        writer.addColnames(new List<string>() { "time", "pos_x", "pos_y", "pos_z", "element" });
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(Vector3.up, Input.GetAxis("Horizontal") * angularSpeed * Time.deltaTime, Space.Self);
        Vector3 moveDirection = Vector3.forward * Input.GetAxis("Vertical");
        this.transform.Translate(linearSpeed * Time.deltaTime * moveDirection);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("HITTTTT !!!!!!!");


        var collision_point = collision.contacts[0].point;

        writer.record(new List<string>()
            {

            Time.time.ToString(),
                collision_point.x.ToString(),
                collision_point.y.ToString(),
                collision_point.z.ToString(),
                collision.gameObject.name
            });
    }
}
