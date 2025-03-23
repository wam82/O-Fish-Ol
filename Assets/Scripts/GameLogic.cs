using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class GameLogic : MonoBehaviour
{
    private bool m_inFishingArea = false;
    public bool PlayerCanFish() => m_inFishingArea;
    public bool DisallowFishing() => m_inFishingArea = false;
    public bool AllowFishing() => m_inFishingArea = true;

    private bool m_shouldEscapeLoop = false;

    [SerializeField]
    GameObject m_bait;

    public GameObject fishCaught = null;

    public void RegisterBait(GameObject bait) {
        m_bait = bait;
    }

    public void BaitReeled() {
        m_bait = null;
        m_shouldEscapeLoop = true;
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
        if (m_rodLevel >= level) {
            return;
        }
        if (level == 1 && m_playerMoney >= 100) {
            m_playerMoney -= 100;
        }
        else if (level == 1 && m_playerMoney >= 250) {
            m_playerMoney -= 250;
        }
        else if (level == 1 && m_playerMoney >= 500) {
            m_playerMoney -= 500;
        } else return;
        m_rodLevel = Math.Max(level, MAX_LEVEL);
        Debug.Log(m_playerMoney);
    }
    public void BuyBaitLevel(int level) {
        if (m_baitLevel >= level) {
            return;
        }
        if (level == 1 && m_playerMoney >= 50) {
            m_playerMoney -= 50;
        }
        else if (level == 1 && m_playerMoney >= 90) {
            m_playerMoney -= 90;
        }
        else if (level == 1 && m_playerMoney >= 270) {
            m_playerMoney -= 270;
        } else return;
        m_baitLevel = Math.Max(level, MAX_LEVEL);
        Debug.Log(m_playerMoney);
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
            return UnityEngine.Random.Range(10, 21); // 15 +- 5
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
        BuyRodLevel(99);
        BuyBaitLevel(99);
        StartCoroutine(QueueFishingSequence());
    }

    [SerializeField]
    private float FISH_SPEED = 4;

    public void EscapeLoop () {
        m_shouldEscapeLoop = true;
    }

    private int m_lastFishSequence;
    private int m_playerMoney = 0;
    public int GetPlayerMoney() => m_playerMoney;

    private IEnumerator QueueFishingSequence() {
        m_lastFishSequence = 0;
        m_shouldEscapeLoop = false;
        int fishIndex = 0;
        int maxFishes = GenerateFishingSequence();

        GameObject previousFish = null;

        while (fishIndex < maxFishes) {
            int wait = GenerateInitialWaitTime();

            if (m_shouldEscapeLoop) {
                if (previousFish != null) {
                    Destroy(previousFish);
                }
                yield break;
            }
            
            yield return new WaitForSeconds(wait);

            if (m_shouldEscapeLoop) {
                if (previousFish != null) {
                    Destroy(previousFish);
                }
                yield break;
            }

            GameObject nextFish = m_orderedFishes[fishIndex];
            Vector3 position = PickRandomSpawnPoint();
            if (m_shouldEscapeLoop || m_bait == null) {
                if (previousFish != null) {
                    Destroy(previousFish);
                }
                yield break;
            }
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
                if (m_shouldEscapeLoop) {
                    Destroy(currentFish);
                    yield break;
                }
                timeSince += Time.deltaTime;
                currentFish.transform.position = Vector3.Lerp(initialPos, endPos, timeSince/t);
                yield return null;
            }
            if (previousFish != null) {
                Destroy(previousFish);
            }

            if (m_shouldEscapeLoop || m_bait == null) {
                Destroy(currentFish);
                yield break;
            }
            previousFish = currentFish;
            fishCaught = currentFish;
            currentFish.transform.position = m_bait.transform.position;
            ++fishIndex;
            ++m_lastFishSequence;
        }

        m_bait = null;
    }

    // 13 25 50 100 $ (fishes 1,2,3,4)
    public void SellAllFishesForMoney() {
        m_playerMoney += 100 << (4 - m_lastFishSequence);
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

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
