using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Character Settings")]
    [SerializeField] private float movementSpeed;
    
    [Header("Character Fields")]
    [SerializeField] private Transform cameraTransform;
    
    private CharacterController controller;
    private Vector3 moveDirection = Vector3.zero;
    private Vector2 inputVector = Vector2.zero;

    public void SetInputVector(Vector2 inputVector)
    {
        this.inputVector = inputVector;
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (cameraTransform == null)
        {
            return;
        } 

        // 1. Get camera's forward and right, ignoring vertical component
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // 2. Compute movement direction from input
        moveDirection = camForward * inputVector.y + camRight * inputVector.x;
        moveDirection *= movementSpeed;
            
        // 3. Rotate character to face movement direction
        if (moveDirection.sqrMagnitude > 0.01f) // Prevent unwanted rotation when idle
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f); // Smooth rotation
        }

        // 4. Move the character
        controller.Move(moveDirection * Time.deltaTime);
    }
}
