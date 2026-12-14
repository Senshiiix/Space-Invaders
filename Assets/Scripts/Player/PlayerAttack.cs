using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttack : MonoBehaviour
{
    [SerializeField] private GameObject Projectile;
    [SerializeField] private Transform FirePoint;
    private Animator animator;


    private void Start()
    {
        animator = GetComponent<Animator>();
    }
    public void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            Instantiate(Projectile, FirePoint.position, FirePoint.rotation);
            animator.SetTrigger("attack");
        }
    }


}
