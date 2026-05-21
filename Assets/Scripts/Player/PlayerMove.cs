using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove : MonoBehaviour
{
    [Header("References")]
    private PlayerState _playerState;
    private Rigidbody2D _rb;
    
    [Header("Flags")]
    public bool usingNewInputSystem = true;
    public bool hasAcceleration = false;

    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    private float _xAxis;
    
    [Header("Movement")] 
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float acceleration = 60f; // How quick player reaches it's max speed
    [SerializeField] private float deceleration = 60f; // How quick player stops moving

    private void Awake()
    {
        _playerState = GetComponent<PlayerState>();
        
        _rb = GetComponent<Rigidbody2D>();
        _rb.freezeRotation = true;
        _rb.gravityScale = 5f;
    }

    private void Update()
    {
        GetInputs();
        Flip();
    }

    private void FixedUpdate()
    {
        Move();
    }

    private void GetInputs()
    {
        if (!usingNewInputSystem)
            _xAxis = Input.GetAxisRaw("Horizontal");
        else
        {
            Vector2 horizontalInput = moveAction.action.ReadValue<Vector2>();
            _xAxis = horizontalInput.normalized.x;
        }
    }

    private void Move()
    {
        if (!hasAcceleration)
            _rb.linearVelocity = new Vector2(_xAxis * maxSpeed, _rb.linearVelocity.y);
        else
        {
            float targetSpeed = _xAxis * maxSpeed;
            
            // Is there any movement?
            float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
            float movement = Mathf.MoveTowards(_rb.linearVelocity.x, targetSpeed, accelRate * Time.fixedDeltaTime);
            
            _rb.linearVelocity = new Vector2(movement, _rb.linearVelocity.y);
        }
    }

    private void Flip()
    {
        if (_xAxis < 0f)
        {
            transform.localScale = new Vector2(-1, transform.localScale.y);
            _playerState.facingRight = false;
        }
        else if (_xAxis > 0f)
        {
            transform.localScale = new Vector2(1, transform.localScale.y);
            _playerState.facingRight = true;
        }
    }
}
