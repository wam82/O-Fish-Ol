using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraController : MonoBehaviour
{
    [SerializeField] private MeshRenderer fishingTextRenderer;
    public Character character;
    public float moveTime = 1.5f;
    public float angle = 50f;
    public float yAngle = 5f;
    public Vector3 fishingPosition = new Vector3(12, 15, -6);
    public Vector3 boatPosition = new Vector3(-6.5f, 15, -6);
    private bool fishingView;
    private bool isMoving;
    private float timer;
    
    void Start() {
        fishingView = true;
        isMoving = false;
        transform.position = fishingPosition;
        transform.rotation = Quaternion.Euler(angle, yAngle, 0);
    }

    void Update() {

        if(isMoving) {
            timer += Time.deltaTime;

            float t = Mathf.Sin(timer / moveTime * Mathf.PI * 0.5f);
            if(fishingView) {
                transform.position = Vector3.Lerp(fishingPosition, boatPosition, t);
                transform.rotation = Quaternion.Euler(50f, Mathf.Lerp(yAngle, 0f, t), 0f);
                fishingTextRenderer.enabled = true;
            }
            else {
                transform.position = Vector3.Lerp(boatPosition, fishingPosition, t);
                transform.rotation = Quaternion.Euler(50f, Mathf.Lerp(0f, yAngle, t), 0f);
                fishingTextRenderer.enabled = false;
            }

            if(timer >= moveTime) {
                transform.position = fishingView ? boatPosition : fishingPosition;
                fishingView = !fishingView;
                isMoving = false;
                character.locked = false;
            }
        }
    }

    public void MoveCamera() {
        if(!isMoving) {
            isMoving = true;
            timer = 0;
        }
    }
}
