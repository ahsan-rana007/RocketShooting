using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] InputAction movement;
    void OnEnable()
    {
        movement.Enable();
    }
    void OnDisable()
    {
        movement.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        float horThrow = movement.ReadValue<Vector2>().x;
        float verThrow = movement.ReadValue<Vector2>().y;


        // float horThrow = Input.GetAxis("Horizontal");
        Debug.Log(horThrow);

        // float verThrow = Input.GetAxis("Vertical");
        Debug.Log(verThrow);
    }
}
