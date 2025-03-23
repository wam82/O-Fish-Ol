using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterInput : MonoBehaviour
{
    [SerializeField] private Transform fishingArea;
    private PlayerInput input;
    private Character character;
    private FishingRod fishingRod;
    private bool currentlyFishing = false;
    private bool lineCasted = false;

    public void ConfirmFishing()
    {
        transform.rotation = Quaternion.LookRotation(Vector3.right);
    }
    
    public void OnMove(InputAction.CallbackContext context)
    {
        if (character != null)
        {
            character.SetInputVector(context.ReadValue<Vector2>());
        }
    }

    public void OnReel(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (character != null && currentlyFishing && lineCasted)
            {
                character.ReelIn();
                lineCasted = false;
                // fishingRod.SetFishingState(lineCasted);
            }
        }
    }

    public void OnFish(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (character != null && currentlyFishing && !lineCasted)
            {
                character.ThrowBait();
                lineCasted = true;
                // fishingRod.SetFishingState(lineCasted);
            }
            
            if (character != null && !currentlyFishing && GameLogic.Instance.PlayerCanFish())
            {
                ConfirmFishing();
                character.ActivateFishing();
                currentlyFishing = true;
                character.SetFishingState(currentlyFishing);
            }
        }
    }

    public void OnCancelFish(InputAction.CallbackContext context)
    {
        if (character != null)
        {
            character.DeactivateFishing();
            currentlyFishing = false;
            character.SetFishingState(currentlyFishing);
        }
    }

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        character = GetComponent<Character>();
        fishingRod = GetComponent<FishingRod>();
    }
}
