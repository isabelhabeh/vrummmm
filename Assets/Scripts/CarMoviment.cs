using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public Rigidbody2D carRig;
    public Rigidbody2D backWeelRig;
    public Rigidbody2D frontWeelRig;

    public float speed;
    public float torque;

    private float movement;

    void Update()
    {
       movement = Input.GetAxis("Horizontal");
    }

    private void FixedUpdate()
    {
        backWeelRig.AddTorque(-movement * speed * Time.fixedDeltaTime);
        frontWeelRig.AddTorque(-movement * speed * Time.fixedDeltaTime);
        carRig.AddTorque(-movement * torque * Time.fixedDeltaTime);
    }
}
