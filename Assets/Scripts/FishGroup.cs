using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishGroup : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject fishObject;

    public int maxCount;
    public float spawnDelay = 0.5f;
    private Quaternion rotation = Quaternion.Euler(90, 0, 0);

    void Start() {
        StartCoroutine(SpawnFishCoroutine());
    }

    private IEnumerator SpawnFishCoroutine() {
        for (int i = 0; i < maxCount; i++) {
            SpawnFish();
            
            yield return new WaitForSeconds(spawnDelay);
        }

    }

    private void SpawnFish() {
        Object.Instantiate(fishObject, spawnPoints[Random.Range(0, spawnPoints.Length)].position, rotation, transform);
    }
}
