using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class FishSpawner : MonoBehaviour
{
   
    // Configurable parameters
    public int maxFish = 4;
    public float fightDuration = 10f;   // Duration of each fight phase
    public float minSpawnTime = 5f;     // Minimum spawn timer value
    public float maxSpawnTime = 15f;    // Maximum spawn timer value
    public float fishSpeed = 2f;        // Speed at which a fish moves (units per second)

    // Define a spawn area for the second fish
    public Vector2 spawnAreaMin = new Vector2(-10f, -10f);
    public Vector2 spawnAreaMax = new Vector2(10f, 10f);

    // Fish prefab
    public GameObject fishPrefab;

    // Reference to the fish currently in the fight phase
    private Transform currentFishTransform;

    void Start()
    {
        StartCoroutine(FishingSequence());
    }

    IEnumerator FishingSequence()
    {
        int fishCount = 0;

        // --- Initial Waiting Phase for the First Fish ---
        float firstFishTimer = Random.Range(minSpawnTime, maxSpawnTime);
        Debug.Log("Waiting for first fish: " + firstFishTimer + " seconds");
        yield return new WaitForSeconds(firstFishTimer);
        // Spawn the first fish at a fixed location (using this object's position)
        currentFishTransform = SpawnFish(++fishCount, transform.position);

        // --- Fight Phase (potential challenges up to maxFish) ---
        while (fishCount < maxFish)
        {
            Debug.Log("Fight phase started for Fish " + fishCount);

            // Calculate when the next fish might spawn during the fight phase
            float nextFishTimer = Random.Range(minSpawnTime, maxSpawnTime);
            Debug.Log("Next fish spawn timer: " + nextFishTimer + " seconds");

            // If the spawn timer is less than the fight duration,
            // then a second fish attempts to challenge the current fish.
            if (nextFishTimer < fightDuration)
            {
                // Wait until the spawn timer elapses
                yield return new WaitForSeconds(nextFishTimer);
                // Calculate the remaining fight time after the second fish spawns
                float remainingFightTime = fightDuration - nextFishTimer;

                // Spawn the second fish at a random position within the defined area
                Vector3 secondFishSpawnPos = new Vector3(
                    Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                    Random.Range(spawnAreaMin.y, spawnAreaMax.y),
                    0);
                Transform secondFishTransform = SpawnFish(fishCount + 1, secondFishSpawnPos);

                // Calculate the travel time based on the distance to the current fish and the fish speed
                float distance = Vector3.Distance(secondFishTransform.position, currentFishTransform.position);
                float travelTime = distance / fishSpeed;
                Debug.Log("Distance to current fish: " + distance +
                          ", Travel time: " + travelTime +
                          ", Remaining fight time: " + remainingFightTime);

                // Check if the second fish can reach the current fish before the fight time expires
                if (travelTime <= remainingFightTime)
                {
                    // Animate the second fish moving toward the current fish
                    yield return StartCoroutine(MoveFishTowards(secondFishTransform, currentFishTransform.position, travelTime));
                    // When reached, the second fish "eats" (replaces) the current fish
                    Destroy(currentFishTransform.gameObject);
                    currentFishTransform = secondFishTransform;
                    fishCount++;
                    // Continue the loop to see if another fish challenges the new current fish
                    continue;
                }
                else
                {
                    // The second fish cannot reach in time.
                    // Wait out the remaining fight time, then remove the second fish.
                    yield return new WaitForSeconds(remainingFightTime);
                    Destroy(secondFishTransform.gameObject);
                    Debug.Log("Second fish did not reach in time. Fight over; player can catch the current fish.");
                    break;
                }
            }
            else
            {
                // If the spawn timer is greater than the fight duration, no challenger fish appears.
                yield return new WaitForSeconds(fightDuration);
                Debug.Log("No second fish spawned during the fight. Fight over; player can catch the current fish.");
                break;
            }
        }

        Debug.Log("Fishing sequence concluded with fish count: " + fishCount);
    }

    // Helper method to spawn a fish at a given position and return its Transform
    Transform SpawnFish(int count, Vector3 position)
    {
        Debug.Log("Spawning fish " + count + " at position " + position);
        GameObject fish = Instantiate(fishPrefab, position, Quaternion.identity);
        return fish.transform;
    }

    // Coroutine to move a fish towards a target position using Lerp based on a duration
    IEnumerator MoveFishTowards(Transform fish, Vector3 targetPos, float duration)
    {
        float elapsed = 0f;
        Vector3 startPos = fish.position;
        while (elapsed < duration)
        {
            fish.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        fish.position = targetPos;
    }
}
