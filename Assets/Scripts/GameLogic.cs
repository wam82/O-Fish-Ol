using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class GameLogic : MonoBehaviour
{
    [SerializeField]
    GameObject m_bait;

    public void RegisterBait(GameObject bait) {
        m_bait = bait;
    }

    [SerializeField]
    private Transform[] m_spawners;

    [SerializeField]
    private GameObject[] m_orderedFishes;

    public Vector3 PickRandomSpawnPoint() {
        int randomIndex = UnityEngine.Random.Range(0, m_spawners.Length);
        return m_spawners[randomIndex].position;
    }

    private int m_rodLevel = 0;
    private int m_baitLevel = 0;
    private readonly int MAX_LEVEL = 3;

    public void BuyRodLevel(int level) {
        m_rodLevel = Math.Max(level, MAX_LEVEL);
    }
    public void BuyBaitLevel(int level) {
        m_baitLevel = Math.Max(level, MAX_LEVEL);
    }

    public int GenerateFishingSequence() {
        // bait
        // 0, 1, 2, 3
        if (m_rodLevel == 0) {
            return 1;
        }
        if (m_rodLevel == 1) {
            return 2;
        }
        if (m_rodLevel == 2) {
            return 3 + UnityEngine.Random.Range(0, 4) == 0 ? 1 : 0; // + 25%
        }
        if (m_rodLevel == 3) {
            return 3 + UnityEngine.Random.Range(0, 10) > 0 ? 1 : 0; // + 90%
        }
        return 4;
    }

    public int GenerateInitialWaitTime() {
        if (m_baitLevel == 0) {
            return UnityEngine.Random.Range(10, 16); // 15 +- 5
        }
        if (m_baitLevel == 1) {
            return UnityEngine.Random.Range(10, 15); // 12 +- 2
        }
        if (m_baitLevel == 2) {
            return UnityEngine.Random.Range(6, 11); // 8 +- 2
        }
        return 5;
    }

    public void InitiateFishingLoop() {
        StartCoroutine(QueueFishingSequence());
    }

    [SerializeField]
    private float FISH_SPEED = 4;

    private IEnumerator QueueFishingSequence() {

        int fishIndex = 0;
        int maxFishes = GenerateFishingSequence();

        GameObject previousFish = null;

        while (fishIndex < maxFishes) {
            int wait = GenerateInitialWaitTime();
            yield return new WaitForSeconds(wait);

            GameObject nextFish = m_orderedFishes[fishIndex];
            Vector3 position = PickRandomSpawnPoint();
            Vector3 ds = m_bait.transform.position - position;
            Vector3 direction = new Vector3(ds.x, 0, ds.z).normalized;
            float distance = direction.magnitude;
            Quaternion rotation = Quaternion.LookRotation(direction) * nextFish.transform.rotation;

            GameObject currentFish = Instantiate(nextFish, position, rotation);

            Vector3 initialPos = currentFish.transform.position;
            Vector3 endPos = m_bait.transform.position;

            float t = distance/FISH_SPEED;
            float timeSince = 0;

            while (timeSince < t) {
                timeSince += Time.deltaTime;
                currentFish.transform.position = Vector3.Lerp(initialPos, endPos, timeSince/t);
                yield return null;
            }
            if (previousFish != null) {
                Destroy(previousFish);
            }
            previousFish = currentFish;
            currentFish.transform.position = m_bait.transform.position;
            ++fishIndex;
        }


    
        // Make him fight


    }

    // 13 25 50 100 $ (fishes 1,2,3,4)
    public int MoneyGainedFromCatch(int fishes) {
        return 100 << (4 - fishes);
    }

    public static GameLogic Instance { get; private set; }

    void Awake()
    {
        if (Instance == null) {
            Instance = this;
        } else  {
            Destroy(gameObject);
        }
    }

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
        m_playButton = m_rootVisualelement.Q<Button>("PlayButton");
        m_playButton.clicked += () => {
            m_view.MoveCamera();
            m_gameOverlay.rootVisualElement.style.display = DisplayStyle.None;
        };
        m_playButton = m_rootVisualelement.Q<Button>("ExitButton");
        m_playButton.clicked += () => Application.Quit();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
