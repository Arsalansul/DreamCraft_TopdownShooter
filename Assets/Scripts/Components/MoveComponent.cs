using UnityEngine;

public class MoveComponent : MonoBehaviour
{
    [SerializeField] private float speed;

    public bool CanMove => canMove;
    private bool canMove;

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
    
    public void Move(Vector3 moveDirection)
    {
        moveDirection.y = 0;
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
    }
    
    public void Rotate(Vector3 direction)
    {
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }
}