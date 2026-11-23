using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserControl : MonoBehaviour
{

    public float linearSpeed = 1;
    public float angularSpeed = 90;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.transform.Rotate(Vector3.up, Input.GetAxis("Horizontal") * angularSpeed * Time.deltaTime, Space.Self);
        Vector3 moveDirection = Vector3.forward * Input.GetAxis("Vertical");
        this.transform.Translate(linearSpeed * Time.deltaTime * moveDirection);
    }
}
