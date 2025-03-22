using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishAgent : MonoBehaviour
{
    public float maxSpeed;
    public bool targetFish = false;

    [HideInInspector] public Vector3 Velocity { get; set; }
    [HideInInspector] public List<Transform> obstacles = new List<Transform>();

    void Start() {
        PopulateObstacles();
    }

    void Update() {
        PopulateObstacles();
        Move();
    }

    private void Move() {
        Vector3 steeringForceSum;
        Quaternion rotation;
        GetsteeringSum(out steeringForceSum, out rotation);
        steeringForceSum.y = 0;
        //rotation = new Quaternion(0, rotation.y, 0, rotation.w);
        Velocity += steeringForceSum * Time.deltaTime;
        Velocity = Vector3.ClampMagnitude(Velocity, maxSpeed);
        transform.position += Velocity * Time.deltaTime;
        transform.rotation *= rotation;
    }

    private void GetsteeringSum(out Vector3 steeringForceSum, out Quaternion rotation) {
        steeringForceSum = Vector3.zero;
        rotation = Quaternion.identity;
        AIMovement[] movements = GetComponents<AIMovement>();

        switch (targetFish) {
            case true :
                movements = movements.Where(m => m is FollowPath || m is LookWhereYouAreGoing || m is Avoid).ToArray(); 
                break; 
            case false :
                movements = movements.Where(m => m is Wander || m is LookWhereYouAreGoing || m is Avoid).ToArray(); 
                break;
        }

        foreach (AIMovement movement in movements) {
            SteeringOutput steering = movement.GetSteering(this);
            steeringForceSum += steering.linear;
            rotation *= steering.angular;
        }
    }

    private void PopulateObstacles() {
        obstacles.Clear();
        List<GameObject> obstacleObjects = new List<GameObject>();
        obstacleObjects.AddRange(GameObject.FindGameObjectsWithTag("Fish"));
        obstacleObjects.AddRange(GameObject.FindGameObjectsWithTag("Boat"));

        foreach (GameObject obj in obstacleObjects) {
            obstacles.Add(obj.transform);
        }

    }
}
