using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Character Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField] private float rotationSpeed;
    
    [Header("Character Fields")]
    [SerializeField] private Transform cameraTransform;
    
    private CharacterController controller;
    private Animator animator;
    private Vector2 inputVector = Vector2.zero;

    public void SetInputVector(Vector2 inputVector)
    {
        this.inputVector = inputVector;
        animator.SetBool("isWalking", inputVector.sqrMagnitude > 0.1f);
    }

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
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
        Vector3 desiredDirection = camForward * inputVector.y + camRight * inputVector.x;;
            
        // 3. Rotate character to face movement direction
        if (desiredDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(desiredDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }
    
    private void OnAnimatorMove()
    {
        Vector3 movement = animator.deltaPosition * movementSpeed;
        controller.Move(movement);
    }

}
