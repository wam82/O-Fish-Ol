using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    [SerializeField] private CameraController gameCamera;
    public PlayerInput input;
    public PlayerInput player;

    private UIDocument _document;
    private Button playButton;
    private Button exitButton;
    private int selectedIndex = -1;
    private Button[] buttons;

    private void Awake()
    {
        _document = GetComponent<UIDocument>();
        playButton = _document.rootVisualElement.Q<Button>("PlayButton");
        exitButton = _document.rootVisualElement.Q<Button>("ExitButton");
        
        buttons = new Button[] { playButton, exitButton };

        playButton.clicked += OnPlayButtonClicked;
        exitButton.clicked += OnExitButtonClicked;
        
        input.actions.FindActionMap("UI").Enable();
        player.enabled = false;
        input.actions["Navigate"].performed += OnNavigate;
        input.actions["Submit"].performed += OnSubmit;
    }

    private void OnNavigate(InputAction.CallbackContext context)
    {
        Vector2 nav = context.ReadValue<Vector2>();

        if (nav.y > 0)
        {
            selectedIndex = Mathf.Max(0, selectedIndex - 1);
        }

        if (nav.y < 0)
        {
            selectedIndex = Mathf.Min(buttons.Length - 1, selectedIndex + 1);
        }
        
        HighlightButton(selectedIndex);
    }

    private void HighlightButton(int index)
    {
        foreach (var btn in buttons)
        {
            btn.RemoveFromClassList("selected");
        }
        buttons[index].AddToClassList("selected");
    }

    private void OnSubmit(InputAction.CallbackContext context)
    {
        if (selectedIndex == 0)
        {
            OnPlayButtonClicked();
        }
        else if (selectedIndex == 1)
        {
            OnExitButtonClicked();
        }
    }

    private void OnPlayButtonClicked()
    {
        input.actions["Navigate"].performed -= OnNavigate;
        input.actions["Submit"].performed -= OnSubmit;
        input.actions.FindActionMap("UI").Disable();
        input.enabled = false;
        gameCamera.MoveCamera();
        _document.gameObject.SetActive(false);
        player.enabled = true;
    }
    
    private void OnExitButtonClicked()
    {
        Application.Quit();

#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}

