using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Character : MonoBehaviour
{
    private static readonly int IsFishing = Animator.StringToHash("isFishing");
    private static readonly int IsWalking = Animator.StringToHash("isWalking");
    private static readonly int Cast = Animator.StringToHash("Cast");
    private static readonly int Reel = Animator.StringToHash("Reel");

    [Header("Character Settings")]
    [SerializeField] private float movementSpeed;
    [SerializeField] private float rotationSpeed;
    
    [Header("Character Fields")]
    [SerializeField] private Transform cameraTransform;
    
    private CharacterController controller;
    private Animator animator;
    private Vector2 inputVector = Vector2.zero;
    private bool currentlyFishing = false;

    public bool IsAnimationComplete(string animationName)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(animationName);
    }
    public void SetFishingState(bool fishingState)
    {
        currentlyFishing = fishingState;
    }

    public void ReelIn()
    {
        animator.SetTrigger(Reel);
    }
    
    public void ThrowBait()
    {
        animator.SetTrigger(Cast);
    }

    public void ActivateFishing()
    {
        animator.SetBool(IsFishing, true);
    }

    public void DeactivateFishing()
    {
        animator.SetBool(IsFishing, false);
    }
    
    public void SetInputVector(Vector2 inputVector)
    {
        this.inputVector = inputVector;
        animator.SetBool(IsWalking, inputVector.sqrMagnitude > 0.1f);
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

        if (currentlyFishing)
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
