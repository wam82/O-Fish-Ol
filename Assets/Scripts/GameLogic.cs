using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class GameLogic : MonoBehaviour
{
    [SerializeField]
    private CameraController m_view;

    [SerializeField]
    private UIDocument m_gameOverlay;

    private VisualElement m_rootVisualelement;

    private Button m_playButton;

    void Start()
    {
        m_rootVisualelement = m_gameOverlay.rootVisualElement;

        // Main menu
        m_playButton = m_rootVisualelement.Q<Button>("play");
        m_playButton.clicked += () => {
            m_view.MoveCamera();
            m_gameOverlay.rootVisualElement.style.display = DisplayStyle.None;
        };
        m_playButton = m_rootVisualelement.Q<Button>("exit");
        m_playButton.clicked += () => Application.Quit();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
