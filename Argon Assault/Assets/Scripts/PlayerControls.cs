using System;
using System.Collections;
using System.Collections.Generic;
using System.Dynamic;
using System.Security.Cryptography.X509Certificates;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControls : MonoBehaviour
{
    public GameManager GM;
    // float horThrow;
    // float verThrow;
    bool isPressed = true;
    [Header("General Control Settings")]
    [SerializeField] float speedControl;
    [SerializeField] float xRange = 5f;
    [SerializeField] float yMaxRange = 3.5f;
    [SerializeField] float pitchRotFactor= -4f;
    [SerializeField] float pitchControlFactor = -10f;
    [SerializeField] float yawRotFactor= 4f;
    [SerializeField] float rollRotFactor= -4f;
    [SerializeField] float rollControlFactor = -25f;
    [SerializeField] InputAction movement;
    [SerializeField] InputAction fire;


    void OnEnable()
    {
        movement.Enable();
        fire.Enable();
    }
    void OnDisable()
    {
        movement.Disable();
        fire.Disable();
        laserManipulation(false);
    }

    // Update is called once per frame
    void Update()
    {
        positionTranslation();
        rotationTranslation();
        firingInput();      
    }

    void firingInput()
    {
        if(fire.ReadValue<float>() > 0.5f && !isPressed)
        {
            laserManipulation(true);
             isPressed=true;
        }
        else if(fire.ReadValue<float>() <0.05f && isPressed)
        {
            laserManipulation(false);
             isPressed = false;
        }
    }


    void laserManipulation(bool given)
    {
        foreach(GameObject laser in GM.lasers)
        {
            var em = laser.GetComponent<ParticleSystem>().emission;
            em.enabled = given;
        }        
    }
    void rotationTranslation()
    {
        /*              
        pitch     positionOnScreen          throwControl
        yaw       positionOnScreen              -          
        roll            -                   throwControl
        */

        //here 1st is positionOnScreen factor, 2nd part throwcontrol
            float horThrow = movement.ReadValue<Vector2>().x;
            float verThrow = movement.ReadValue<Vector2>().y;            
            float pitch = transform.localPosition.y * pitchRotFactor + verThrow* pitchControlFactor;
            float yaw =transform.localPosition.x * yawRotFactor;
            float roll =horThrow*rollControlFactor;
            transform.localRotation = Quaternion.Euler(pitch, yaw, roll);
    }

    void positionTranslation()
    {
        if(movement.ReadValue<Vector2>().x >0.5f 
        || movement.ReadValue<Vector2>().x <-0.5f || movement.ReadValue<Vector2>().y>0.5f 
        || movement.ReadValue<Vector2>().y< -0.5f)
        {
            float horThrow = movement.ReadValue<Vector2>().x;
            float verThrow = movement.ReadValue<Vector2>().y;

            float xOffset = horThrow * Time.deltaTime * speedControl;
            float newPosX = transform.localPosition.x + xOffset;

            float yOffset = verThrow * Time.deltaTime * speedControl;
            float newPosY = transform.localPosition.y + yOffset;

            float clampedPosX = Mathf.Clamp(newPosX, -xRange, xRange);
            float clampedPosY = Mathf.Clamp(newPosY, -yMaxRange, yMaxRange);

            //its all simply adding some offset in the current value of the position of the rocket
            transform.localPosition = new Vector3(clampedPosX, clampedPosY, transform.localPosition.z);
        }        
    }
}
