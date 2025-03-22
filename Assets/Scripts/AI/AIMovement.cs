using UnityEngine;

public abstract class AIMovement : MonoBehaviour {
    public virtual SteeringOutput GetSteering(FishAgent agent) {
        return new SteeringOutput {angular = Quaternion.identity};
    }
}