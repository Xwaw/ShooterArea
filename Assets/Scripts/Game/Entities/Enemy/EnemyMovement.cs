using Game.Entities.Player.Movement;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private MovementLogic _movementLogic;
    
    public void MoveTowardsTarget(Transform target, float stoppingDistance = 1, float followDistance = 20f)
    {
        if(target == null) return;
            
        float distance = target.position.x - transform.position.x;
            
        float direction = Mathf.Sign(distance);
            
        if(Mathf.Abs(distance) > stoppingDistance && Mathf.Abs(distance) < followDistance)
            _movementLogic.Move(direction);
        else
        {
            _movementLogic.Move(0);
        }
    }
}
