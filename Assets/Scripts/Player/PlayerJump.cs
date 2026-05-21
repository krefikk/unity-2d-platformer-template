using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerJump : MonoBehaviour
{
    [Header("References")] 
    private PlayerState _playerState;
    private Rigidbody2D _rb;

    [Header("Feature Flags")] 
    [SerializeField] private bool variableJumpHeight = true;
    [SerializeField] private bool useCoyoteTime = true;
    [SerializeField] private bool useJumpInputBuffer = true;
    
    [Header("Input")]
    [SerializeField] private InputActionReference jumpAction;
    private bool _jumpRequest;
    private bool _jumpReleasedRequest;
    
    [Header("Jump Stats")]
    [SerializeField] private float jumpForce = 20f;
    [SerializeField] private float jumpForcePreserve = 0.12f;
    
    [Header("Fall Settings")]
    [SerializeField] private float fallMultiplier = 1.5f;
    private float _originalGravityScale;
    
    [Header("Coyote Time")]
    [SerializeField] private float coyoteTimeDuration = 0.15f;
    private float _coyoteTimeCounter;

    [Header("Jump Buffer")]
    [SerializeField] private float jumpBufferDuration = 0.15f;
    private float _jumpBufferCounter;

    private void Awake()
    {
        _playerState = GetComponent<PlayerState>();
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        _originalGravityScale = _rb.gravityScale;
    }

    private void Update()
    {
        GetInputs();
        HandleTimers();
    }
    
    private void FixedUpdate()
    {
        Jump();
        Fall();
    }

    private void GetInputs()
    {
        if (jumpAction.action.WasPressedThisFrame())
        {
            _jumpRequest = true;
            _jumpBufferCounter = jumpBufferDuration;
        }

        if (variableJumpHeight && jumpAction.action.WasReleasedThisFrame())
        {
            _jumpReleasedRequest = true;
        }
    }
    
    private void HandleTimers()
    {
        if (_playerState.OnGround)
            _coyoteTimeCounter = coyoteTimeDuration;
        else
            _coyoteTimeCounter -= Time.deltaTime;
        
        _jumpBufferCounter -= Time.deltaTime;
    }

    private void Fall()
    {
        if (_rb.linearVelocity.y < -0.01f)
        {
            _playerState.falling = true;
            _rb.gravityScale = _originalGravityScale * fallMultiplier;
        }
        else
        {
            _playerState.falling = false;
            _rb.gravityScale = _originalGravityScale;
        }
    }

    private void Jump()
    {
        bool hasJumpInput = useJumpInputBuffer ? (_jumpBufferCounter > 0f) : _jumpRequest;
        bool canJumpLocation = useCoyoteTime ? (_coyoteTimeCounter > 0f) : _playerState.OnGround;
        
        if (hasJumpInput && canJumpLocation)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce);
            
            _jumpBufferCounter = 0f;
            _coyoteTimeCounter = 0f;
            _jumpRequest = false;
        }
        
        if (_jumpReleasedRequest)
        {
            _jumpReleasedRequest = false;
            if (_rb.linearVelocity.y > 0)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _rb.linearVelocity.y * jumpForcePreserve);
        }
    }
}