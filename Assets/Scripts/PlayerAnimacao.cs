
using UnityEngine;

public class PlayerAnimacao : MonoBehaviour
{
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        animator.SetFloat(
            "Velocidade",
            Mathf.Abs(rb.linearVelocity.x)
        );
    }
}
