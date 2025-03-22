using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnRod : MonoBehaviour
{
    [SerializeField]
    private GameObject groot;
    [SerializeField]
    private Transform pos;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {
            Instantiate(groot, pos);
        }
        
    }
}
