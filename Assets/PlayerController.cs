using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private Vector2 moveInput;
    public float moveSpeed = 1f;

    public void OnMove(InputValue value) 
    {
        moveInput = value.Get<Vector2>();
    }

    void FixedUpdate()
    {
        transform.Translate(new Vector3(moveInput.x, 0, moveInput.y) * moveSpeed);
    }
}
