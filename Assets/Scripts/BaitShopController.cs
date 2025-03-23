using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class BaitShopController : MonoBehaviour
{
    public PlayerInput input;

    private UIDocument _document;
    private Button buyFirst;
    private Button buySecond;
    private Button buyThird;
    private Button exit;
    private int selectedIndex = -1;
    private Button[] buyButtons;

    private void OnEnable()
    {
        _document = GetComponent<UIDocument>();
        buyFirst = _document.rootVisualElement.Q<Button>("BuyObject1");
        buySecond = _document.rootVisualElement.Q<Button>("BuyObject2");
        buyThird = _document.rootVisualElement.Q<Button>("BuyObject3");
        
        exit = _document.rootVisualElement.Q<Button>("Exit");
        
        buyButtons = new Button[] { buyFirst, buySecond, buyThird, exit };

        buyFirst.clicked += OnBuyFirst;
        buySecond.clicked += OnBuySecond;
        buyThird.clicked += OnBuyThird;
        exit.clicked += OnExit;
        
        input.actions.FindActionMap("UI").Enable();
        input.actions["Navigate"].performed += OnNavigate;
        input.actions["Submit"].performed += OnSubmit;
    }
    
    private void Start()
    {
        _document = GetComponent<UIDocument>();
        buyFirst = _document.rootVisualElement.Q<Button>("BuyObject1");
        buySecond = _document.rootVisualElement.Q<Button>("BuyObject2");
        buyThird = _document.rootVisualElement.Q<Button>("BuyObject3");
        
        exit = _document.rootVisualElement.Q<Button>("Exit");
        
        buyButtons = new Button[] { buyFirst, buySecond, buyThird, exit };

        buyFirst.clicked += OnBuyFirst;
        buySecond.clicked += OnBuySecond;
        buyThird.clicked += OnBuyThird;
        exit.clicked += OnExit;
        
        input.actions.FindActionMap("UI").Enable();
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
            selectedIndex = Mathf.Min(buyButtons.Length - 1, selectedIndex + 1);
        }
        
        HighlightButton(selectedIndex);
    }
    
    private void HighlightButton(int index)
    {
        foreach (var btn in buyButtons)
        {
            btn.RemoveFromClassList("selected");
        }
        buyButtons[index].AddToClassList("selected");
    }

    private void OnSubmit(InputAction.CallbackContext context)
    {
        if (selectedIndex == 0)
        {
            GameLogic.Instance.BuyBaitLevel(1);
        }
        else if (selectedIndex == 1)
        {
            GameLogic.Instance.BuyBaitLevel(2);
        }
        else if (selectedIndex == 2)
        {
            GameLogic.Instance.BuyBaitLevel(3);
        }
        else if (selectedIndex == 3)
        {
            OnExit();
        }
    }
    private void OnBuyFirst()
    {
        Debug.Log("BuyFirst");
    }
    
    private void OnBuySecond()
    {
        Debug.Log("BuySecond");
    }
    
    private void OnBuyThird()
    {
        Debug.Log("BuyThird");
    }

    private void OnExit()
    {
        buyFirst.clicked -= OnBuyFirst;
        buySecond.clicked -= OnBuySecond;
        buyThird.clicked -= OnBuyThird;
        exit.clicked -= OnExit;
        input.actions["Navigate"].performed -= OnNavigate;
        input.actions["Submit"].performed -= OnSubmit;
        selectedIndex = -1;
        _document.gameObject.SetActive(false);
        input.actions.FindActionMap("Boat").Enable();
    }
}
