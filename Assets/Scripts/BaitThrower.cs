using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

public class BaitThrower : MonoBehaviour
{
    public GameObject baitPrefab;
    public GameObject ropePrefab; 
    public Transform rodTop;
    // public FishingString fishingString;
    public float initialForce;
    public float reelDuration = 4.3f;
    public bool isRopeBroken;
    private GameObject baitObject;
    private GameObject ropeObject;
    private bool ready;
    public void Throw()
    {
        // Debug.Log(initialForce);
        if (baitPrefab == null || rodTop == null)
        {
            Debug.LogWarning("Bait or spawn point is null");
            return;
        }
        
        Vector3 baitPosition = rodTop.position;
        Quaternion baitRotation = transform.rotation;
        
        baitObject= Instantiate(baitPrefab, baitPosition, baitRotation);
        
        ropeObject= Instantiate(ropePrefab, Vector3.zero, Quaternion.identity);
        ropeObject.gameObject.GetComponent<FishingString>().m_bait = baitObject.transform;
        ropeObject.gameObject.GetComponent<FishingString>().m_rod = rodTop;
        
        Rigidbody baitRigidBody = baitObject.GetComponent<Rigidbody>();
        if (baitRigidBody != null)
        {
            baitRigidBody.AddForce(transform.forward * initialForce, ForceMode.Impulse);
            // GameLogic.Instance.RegisterBait(baitObject);
            // GameLogic.Instance.InitiateFishingLoop();
        }
    }

    public void Reel()
    {
        if (isRopeBroken)
        {
            baitObject.GetComponent<MeshRenderer>().enabled = false;
            StartCoroutine(ReelBrokenBait());
        }
        else
        {
            Vector3 baitPosition = baitObject.transform.position;
            Quaternion baitRotation = baitObject.transform.rotation;
            
            Destroy(baitObject);
            
            baitObject = Instantiate(baitPrefab, baitPosition, baitRotation);
            ropeObject.gameObject.GetComponent<FishingString>().m_bait = baitObject.transform;

            StartCoroutine(ReelBait());
        }
    }

    private IEnumerator ReelBrokenBait()
    {
        GameLogic.Instance.EscapeLoop();
        Vector3 startPosition = baitObject.transform.position;
        Vector3 endPosition = rodTop.position;
        float elapsedTime = 0f;

        while (elapsedTime < reelDuration)
        {
            float t = elapsedTime / reelDuration;
            
            baitObject.transform.position = Vector3.Slerp(startPosition, endPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        
        baitObject.transform.position = endPosition;
        yield return new WaitForSeconds(0.5f);
        Destroy(ropeObject);
        Destroy(baitObject);
    }

    private IEnumerator ReelBait()
    {
        GameLogic.Instance.EscapeLoop();
        Vector3 startPosition = rodTop.position;
        Vector3 endPosition = baitObject.transform.position;
        float elapsedTime = 0f;

        while (elapsedTime < reelDuration)
        {
            float t = (reelDuration - elapsedTime) / reelDuration;

            Vector3 diff = endPosition - startPosition;
            float h = Mathf.Log10(-diff.y);
            Debug.Log(h);

            float x = Mathf.Lerp(startPosition.x, endPosition.x, t);
            float z = Mathf.Lerp(startPosition.z, endPosition.z, t);
            float y = endPosition.y + Mathf.Pow(10, -(2 * t - h));

            Vector3 curvedPosition = new Vector3(x, y, z);

            if (GameLogic.Instance.fishCaught)
                GameLogic.Instance.fishCaught.transform.parent = baitObject.transform;

            baitObject.transform.position = curvedPosition;

            elapsedTime += Time.deltaTime;
            yield return null;

            // float t = elapsedTime / reelDuration;
            // if (GameLogic.Instance.fishCaught)
            //     GameLogic.Instance.fishCaught.transform.parent = baitObject.transform;
            
            // baitObject.transform.position = Vector3.Slerp(startPosition, endPosition, t);
            // elapsedTime += Time.deltaTime;
            // yield return null;
        }
        
        baitObject.transform.position = endPosition;
        //yield return new WaitForSeconds(0.1f);
        Destroy(ropeObject);
        Destroy(baitObject);
    }
    
    private void Awake()
    {
        ReelBehaviour.ActionB += Reel;
    }
}
