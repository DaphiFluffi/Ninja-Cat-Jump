using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThirdPersonCam : MonoBehaviour
{
    [Header("References")]
    public Transform orientation;
    public Transform player;
    public Transform playerObject;
    public Rigidbody rb;

    public float rotationSpeed;
    private void Update()
    {
        // rotate orientation to player's forward
        Vector3 viewDir = (player.position - new Vector3(transform.position.x, player.position.y, transform.position.z)).normalized;
        orientation.forward = viewDir.normalized;  

        // rotate player to orientation's forward
        float horizontalInput = Input.GetAxis("Horizontal");    
        float verticalInput = Input.GetAxis("Vertical");
        Vector3 moveDir = orientation.forward * verticalInput + orientation.right * horizontalInput;

        if(moveDir != Vector3.zero)
        {
            playerObject.forward = Vector3.Slerp(playerObject.forward, moveDir.normalized, Time.deltaTime * rotationSpeed); 
        }

    }
}
