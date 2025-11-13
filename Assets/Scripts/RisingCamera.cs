using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Script written by ChatGPT when prompted:
//  "Create a script to have the main camera constantly rise slowly, while speeding up as player jumps up
//  similar to Crossy Road functionality"
public class RisingCamera : MonoBehaviour
{
    public Transform player;
    public float followSpeed = 5f;       // how quickly camera follows player upward
    public float autoRiseSpeed = 1f;     // constant upward movement when player is idle
    public float cameraOffsetY = 2f;     // how far above player the camera centers

    private float highestY;

    void Start()
    {
        highestY = transform.position.y;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // Follow the player only if they move upward
        if (player.position.y > highestY)
        {
            highestY = player.position.y;
        }
        else
        {
            // slowly rise if player isn't going up
            highestY += autoRiseSpeed * Time.deltaTime;
        }

        // Smoothly move camera up
        Vector3 targetPosition = new Vector3(
            transform.position.x,
            highestY + cameraOffsetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
    }
}

