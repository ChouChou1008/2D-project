using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Action")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference jumpAction;
    
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private LayerMask _wallLayer;
    
    [SerializeField, Range(0f, 1f)] private float _jumpCut = 0.5f; 
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _jumpHigh;
    [SerializeField] private float _jumpLow;
    
    [SerializeField] private float _wallJumpX = 8f;   // 벽에서 밀려나는 힘
    [SerializeField] private float _wallJumpY = 12f;  // 위로 뜨는 힘
    
    
    private Vector2 _move;
    private Rigidbody2D _rigidbody;
    private Animator _animator;
    
    private bool _isGrounded;
    private bool _jumpCutRequest;
    private bool _isJumping;
    private bool _rightJumpRequest;
    private bool _leftJumpRequest;
    
    //땅을 떨어진 뒤에도 유예 시간
    // 점프를 누른 뒤 남은 유효 시간    
        private float _jumpTimer = 0.3f;
    private float _jumpBuffer = 0.1f;
    
    private float _jumpTimerCounter,_bufferCounter;
    
    
    private bool _canJump;
    
    private HashSet<string> jumpCheck = new HashSet<string>();
    
    private void Awake()
    {
        CacheComponents();
    }
    

    private void FixedUpdate()
    {
        _isGrounded = CheckGround();
        _rightJumpRequest = RightWallJump();
        _leftJumpRequest = LeftWallJump();
        
        Move();
        
        _jumpTimerCounter = _isGrounded ? _jumpTimer : _jumpTimerCounter - Time.fixedDeltaTime;  
        _bufferCounter -= Time.fixedDeltaTime;
        
        if (_bufferCounter > 0f)
        {
            if (_jumpTimerCounter > 0f)                       // 땅(코요테 타임 포함) → 일반 점프
                Jump();
            
            else if (_leftJumpRequest || _rightJumpRequest)
            {
                WallJump();
            }
        }

        if (_jumpCutRequest)
        {
            _jumpCutRequest = false;
            if (_rigidbody.linearVelocity.y > 0f)
                _rigidbody.linearVelocity = new Vector2(
                    _rigidbody.linearVelocity.x, _rigidbody.linearVelocity.y * _jumpCut);
        }

        
        
        Animation();
    }
    
    
    private void OnEnable()
    {
        moveAction.action.Enable();
        jumpAction.action.Enable();
        BindEvents();
    }
    private void OnDisable()
    {
        moveAction.action.Disable();
        jumpAction.action.Disable();
        UnBindEvents();
    }
    private void BindEvents()
    {
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += MoveZero;
        jumpAction.action.performed += OnJump;
        jumpAction.action.canceled += Fall;
    }
    private void UnBindEvents()
    {
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= MoveZero;
        jumpAction.action.performed -= OnJump;
        jumpAction.action.canceled -= Fall;
    }
    
    private void OnMove(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>();
        _animator.SetBool("IsRun",true);
    }

    private void MoveZero(InputAction.CallbackContext context)
    {
        _move = Vector2.zero;
        _animator.SetBool("IsRun",false);
        _animator.SetBool("IsFall",false);
    }

    private void Move()
    {
        if (_move.x > 0f)
        {
            spriteRenderer.flipX = false;
        }
        else if (_move.x < 0f)
        {
            spriteRenderer.flipX = true;
        }
        _rigidbody.linearVelocity = new Vector2(
            _move.x * _moveSpeed,_rigidbody.linearVelocity.y);  

    }

    private void OnJump(InputAction.CallbackContext context)
    {
        _bufferCounter = _jumpBuffer;
        _isJumping = false;
    }

    private void Fall(InputAction.CallbackContext context)
    {
        _jumpCutRequest = true; // 뗀 순간 상승 속도 감소
        _rightJumpRequest = false;
        _leftJumpRequest = false;
        jumpCheck.Clear();
    }

    private void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpHigh);
        _bufferCounter = 0f;
        _jumpTimerCounter = 0f;
        _canJump = false;
        if (!jumpAction.action.IsPressed())
        {
            _jumpCutRequest = true;
        }
        _isJumping =  true;
    }

    private void WallJump()
    {
        float dir = _rightJumpRequest ? -1f : 1f;
        
        _rigidbody.linearVelocity = new Vector2(dir * _wallJumpX, _wallJumpY);
        _bufferCounter = 0f;   // 입력 소비 (안 하면 다음 프레임에 또 발동)
        
    }

    private bool RightWallJump()
    {
        if (_isGrounded) return false;
 
        RaycastHit2D hit = Physics2D.CapsuleCast(
            transform.position,
            new Vector2(0.8f, 1.5f), //크기 설정
            CapsuleDirection2D.Vertical,  //방향
            0f,   //회전 각도
             transform.right, //검사 방향
            0.5f,  //검사 거리
            _wallLayer
        );
        
        if (hit.collider != null)
        {
            jumpCheck.Add("rightJump");
            Debug.Log("CanRightJump");
            return true;
        }

        return false;
    }
    private bool LeftWallJump()
    {
        if (_isGrounded) return false;
 
        RaycastHit2D hit = Physics2D.CapsuleCast(
            transform.position,
            new Vector2(0.8f, 1.5f), //크기 설정
            CapsuleDirection2D.Vertical,  //방향
            0f,   //회전 각도
            - transform.right, //검사 방향
            0.5f,  //검사 거리
            _wallLayer
            
        );
        if (hit.collider != null)
        {
            jumpCheck.Add("leftJump");
            Debug.Log("CanLeftJump");
            return true;
        }
        
        return false;
    }

    private bool CheckGround()
    {
        if(_rigidbody.linearVelocity.y > 0.01f) return false;
        RaycastHit2D hit =  Physics2D.Raycast(transform.position,Vector2.down,_jumpLow, _groundLayer);

        return hit.collider != null;
    }

    private void Animation()
    {
        float vy = _rigidbody.linearVelocity.y;
        _animator.SetBool("IsRun",  _isGrounded && Mathf.Abs(_move.x) > 0.01f);
        _animator.SetBool("IsJump", !_isGrounded && vy > 0.01f);
        _animator.SetBool("IsFall", !_isGrounded && vy < -0.01f);
        //_animator.SetBool("IsWallJump", !_isGrounded && vy < 0.1f);
    }
    
    private void CacheComponents()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator =  GetComponent<Animator>();
    }
}
