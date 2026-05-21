using NaughtyAttributes;
using UnityEngine;

public class PlayerState : MonoBehaviour
{
    [Header("States")] 
    internal bool OnGround => Grounded();
    [ShowNonSerializedField] internal bool dead = false;
    [ShowNonSerializedField] internal bool facingRight = true;
    [ShowNonSerializedField] internal bool falling = false;
    
    [Header("Ground Check")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private Transform groundCheckPoint;

    public bool Grounded()
    {
        if (Physics2D.OverlapCircleAll(groundCheckPoint.position, groundCheckRadius, groundLayer).Length <= 0)
            return false;

        return true;
    }
}
