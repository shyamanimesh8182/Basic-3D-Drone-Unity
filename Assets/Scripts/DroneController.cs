using System;
using UnityEngine;
public class DroneController : MonoBehaviour
{
    private Rigidbody _rb;
    public float liftForce = 20f;
    public float moveForce = 10f;
    public float torqueForce = 5f;
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            _rb.AddForce(transform.forward * liftForce, ForceMode.Force);
        }
        if (Input.GetKey(KeyCode.A)) 
        { 
                _rb.AddForce(-transform.right * liftForce, ForceMode.Force); 
        }

        if (Input.GetKey(KeyCode.S))
        {
            _rb.AddForce(-transform.forward * moveForce, ForceMode.Force);
        }
        if (Input.GetKey(KeyCode.D))
        {
            _rb.AddForce(transform.right * moveForce, ForceMode.Force);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            _rb.AddForce(transform.up * moveForce, ForceMode.Force);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            _rb.AddForce(-transform.up * moveForce, ForceMode.Force);
        }

        Debug.Log("Drone is moving");
    }
}