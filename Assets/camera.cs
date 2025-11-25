using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class camera : MonoBehaviour
{
    private float turnSpeed = 2.0f;
    private Transform posHero;
    private Vector3 offset;

    void Start()
    {
        posHero = GameObject.Find("hero").transform;
        offset = new Vector3(2f, 2f, 0f);
    }

    void Update()
    {
        
        offset = Quaternion.AngleAxis(Input.GetAxis("Mouse X") * turnSpeed, Vector3.up) * offset;
        
        Debug.Log("Updated Offset After Rotation: " + offset);

        transform.position = posHero.position + offset;
        transform.LookAt(posHero.Find("objsorot").transform.position);
    }
}
