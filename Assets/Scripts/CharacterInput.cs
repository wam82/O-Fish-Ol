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

    private void Awake()
    {
        input = GetComponent<PlayerInput>();
        character = GetComponent<Character>();
    }
}
