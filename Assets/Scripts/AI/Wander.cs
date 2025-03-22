using UnityEngine;

public class Wander : AIMovement
{
    public float wanderAngle;
    [Min(0)] public float wanderInterval;
    public float roamRadius;
    public Vector3 roamCentre;
    protected float wanderTimer;

    private Vector3 lastDirection;
    private Vector3 lastMovement;
    private Vector3 desiredVelocity;

    public override SteeringOutput GetSteering(FishAgent agent) {
        var output = base.GetSteering(agent);
        wanderTimer += Time.deltaTime;

        if (lastDirection == Vector3.zero) {
            lastDirection = agent.transform.forward.normalized * agent.maxSpeed;
            lastDirection.y = 0;
        }

        if (lastMovement == Vector3.zero) {
            lastMovement = agent.transform.forward;
        }

        if(desiredVelocity == Vector3.zero) {
            desiredVelocity = agent.transform.forward;
        }

        float wanderIntervalRandomness = Random.value - 0.5f;
        if (wanderTimer > wanderInterval + wanderIntervalRandomness) {
            float angle = (Random.value - 0.5f) * 2 * wanderAngle;
            Vector3 direction = Quaternion.AngleAxis(angle, Vector3.up) * lastDirection.normalized;

            Vector3 front = agent.transform.position + lastMovement;
            Vector3 destination = front + direction.normalized;

            // if (Vector3.Distance(destination, roamCentre) > roamRadius) {
            //     direction = (roamCentre - agent.transform.position).normalized;
            //     destination = agent.transform.position + direction * agent.maxSpeed;
            // }

            desiredVelocity = destination - agent.transform.position;
            desiredVelocity = desiredVelocity.normalized * agent.maxSpeed;

            lastDirection = direction;
            lastMovement = desiredVelocity;
            wanderTimer = 0;
        }
        
        output.linear = desiredVelocity - agent.Velocity;
        return output;
    }
}