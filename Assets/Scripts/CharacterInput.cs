using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CharacterInput : MonoBehaviour
{
    private PlayerInput input;
    private Character character;

    public void OnMove(InputAction.CallbackContext context)
    {
        if (character != null)
        {
            character.SetInputVector(context.ReadValue<Vector2>());
        }
    }

    public void OnFish(InputAction.CallbackContext context)
    {
        if (character != null)
        {
            character.ActivateFishing();
        }
    }

    public void OnCancelFish(InputAction.CallbackContext context)
    {
        if (character != null)
        {
            character.DeactivateFishing();
        }
    }

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        character = GetComponent<Character>();
    }
}
