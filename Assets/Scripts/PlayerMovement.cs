using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float speed = 2f;
    private Vector2 deplacementValue = Vector2.zero;
    private Vector2 MovementInputValues;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        transform.Translate(deplacementValue * speed * Time.fixedDeltaTime, Space.World);
    }

    public void OnMove(InputValue value)
    {
        MovementInputValues = value.Get<Vector2>();
        deplacementValue.x = MovementInputValues.x;

        bool isMoving = deplacementValue.x != 0;
        animator.SetBool("isMoving", isMoving);
    }

    public void GoLeft()
    {
        deplacementValue.x = -1f;
    }

    public void GoRight()
    {
        deplacementValue.x = 1f;
    }
    public void GoUP()
    {
        deplacementValue.y = 1f;
    }
    public void GoDown()
    {
        deplacementValue.y = -1f;
    }
}
