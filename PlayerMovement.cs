using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/*
 * Author: James Zheng
 * Date: 9/22/2025
 * Description: Player and Camera Movement in 3D Environment.
 */
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public Camera playerCamera;
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float gravity = 10f;

    public float motionSpeed = 2f;
    public float visionXLimit = 60f;

    Vector3 move = Vector3.zero;
    float rotationX = 0;

    public bool canMove = true;

    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movement
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        Vector3 right = transform.TransformDirection(Vector3.right);

        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        float curSpeedX = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Vertical") : 0;
        float curSpeedY = canMove ? (isRunning ? runSpeed : walkSpeed) * Input.GetAxis("Horizontal") : 0;

        // Preserve gravity
        float movementDirectionY = move.y;
        move = (forward * curSpeedX) + (right * curSpeedY);

        if (controller.isGrounded)
        {
            move.y = -0.5f; // keeps controller grounded
        }
        else
        {
            move.y = movementDirectionY - gravity * Time.deltaTime;
        }

        controller.Move(move * Time.deltaTime);

        // Camera rotation
        if (canMove && playerCamera != null)
        {
            rotationX += -Input.GetAxis("Mouse Y") * motionSpeed;
            rotationX = Mathf.Clamp(rotationX, -visionXLimit, visionXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);

            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * motionSpeed, 0);
        }
    }
}
