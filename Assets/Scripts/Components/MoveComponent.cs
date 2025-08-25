using UnityEngine;

public class MoveComponent : MonoBehaviour
{
    [SerializeField] private float speed;

    private bool canMove;
    
    void Update()
    {
        if (!canMove) return;
        CheckInput();
    }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
    
    private void Move(Vector3 moveDirection)
    {
        moveDirection.y = 0;
        transform.position += moveDirection.normalized * speed * Time.deltaTime;
    }
    
    private void Rotate(Vector3 direction)
    {
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction.normalized);
    }
    
    private void CheckInput()
    {
        var horizontalInput = Input.GetAxis("Horizontal");
        var verticalInput = Input.GetAxis("Vertical");

        if (horizontalInput != 0 || verticalInput != 0)
        {
            Move(Vector3.right * horizontalInput + Vector3.forward * verticalInput);
        }
        
        var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out var hit))
        {
            Rotate(hit.point - transform.position);
        }
    }
}