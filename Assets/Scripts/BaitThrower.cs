using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BaitThrower : MonoBehaviour
{
    public GameObject bait;
    public Transform rodTop;
    // public FishingString fishingString;
    public float initialForce;
    public void Throw()
    {
        // Debug.Log(initialForce);
        if (bait == null || rodTop == null)
        {
            Debug.LogWarning("Bait or spawn point is null");
            return;
        }
        
        bait.transform.position = rodTop.position;
        bait.transform.rotation = Quaternion.identity;
        // bait.transform.localScale = new Vector3(.5f,.5f,.5f);
        
        bait.SetActive(true);
        
        
        Rigidbody baitRigidBody = bait.GetComponent<Rigidbody>();
        if (baitRigidBody != null)
        {
            baitRigidBody.velocity = Vector3.zero;
            baitRigidBody.angularVelocity = Vector3.zero;
            baitRigidBody.AddForce(transform.forward * initialForce, ForceMode.Impulse);
        }
    }
    
}
