using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class FishingRod : MonoBehaviour
{
    public float maxTiltAngle;
    public float maxUpAngle;
    public PlayerInput input;
    public Transform fishingRod;
    public Transform pivotPoint;
    private bool currentlyFishing;
    private float currentTiltAngle;
    private float currentUpAngle;
    
    private Vector2 stickInput;
    private Quaternion baseRotation;

    public void SetFishingState(bool fishingState)
    {
        currentlyFishing = fishingState;
        if (currentlyFishing)
        {
            baseRotation = pivotPoint.rotation;
        }
    }
    
    public void OnTilt(InputAction.CallbackContext context)
    {
        stickInput = context.ReadValue<Vector2>();
    }

    private void Awake()
    {
        CastBehaviour.ActionA += () => currentlyFishing = true;
        ReelBehaviour.ActionB += () => currentlyFishing = false;
    }

    private void Update()
    {
        if (!currentlyFishing)
        {
            return;
        }
        
        float targetAngle = stickInput.x * maxTiltAngle;
        float targetUpAngle = -stickInput.y * maxUpAngle;
        
        currentTiltAngle = Mathf.Lerp(currentTiltAngle, targetAngle, Time.deltaTime * 10f);
        currentUpAngle = Mathf.Lerp(currentUpAngle, targetUpAngle, Time.deltaTime * 10f);
        
        pivotPoint.localRotation = Quaternion.Euler(currentUpAngle, 0, currentTiltAngle);
    }
}
