using UnityEngine;

public class Avoid : AIMovement {
    public float avoidDistance = 10f;

    public override SteeringOutput GetSteering(FishAgent agent) {

        var output = base.GetSteering(agent);
        float avoidDistanceSquared = avoidDistance * avoidDistance;

        Vector3 avoidanceForce = Vector3.zero;
        foreach (var obstacle in agent.obstacles) {
            if (obstacle == agent.transform || obstacle == null) continue;
            
            Collider obstacleCollider = obstacle.GetComponent<Collider>();
            if (obstacleCollider == null) {
                Debug.LogWarning("No collider");
                continue; 
            }

            Vector3 closestPoint = obstacleCollider.ClosestPoint(agent.transform.position);
            Vector3 directionToObstacle = closestPoint - agent.transform.position;
            float distanceSquared = directionToObstacle.sqrMagnitude;

            // if (distanceSquared < avoidDistanceSquared && distanceSquared > 1.5f) {
                
            //     Vector3 perpendicularDirection = Vector3.Cross(directionToObstacle, Vector3.up).normalized;
            //     if (Vector3.Dot(perpendicularDirection, agent.transform.forward) < 0) {
            //         perpendicularDirection *= -1;
            //     }
            //     avoidanceForce += perpendicularDirection / (directionToObstacle.sqrMagnitude + 0.01f) * agent.maxSpeed;
            // }

            if (distanceSquared <= avoidDistanceSquared && distanceSquared > 0) {
                avoidanceForce += -directionToObstacle.normalized / distanceSquared;
            }
        }

        output.linear = avoidanceForce - agent.Velocity;

        return output;
    }
}