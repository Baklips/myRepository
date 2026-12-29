using UnityEngine;
using UnityEngine.InputSystem;


public class Player : MonoBehaviour
{
    [Header("Physics")]
    Rigidbody2D rb;
    public ForceMode2D forceMode2DX;
    public ForceMode2D forceMode2DY;
    
    [Space(20)]

    [Header("Variables")]
    public float moveDirection;
    public float mainForce = 0f;
    public float groundForce = 50f;
    public float airForce = 25f;
    public float JumpForce = 10f;
    public bool isGrounded;
    public bool hasJumped;

    public float airLinearDamping = .5f;
    public float groundLinearDamping = 5f;

    [Space(20)]

    [Header("Casting")]
    public float boxCastPosition;

    [Space(20)]

    [Header("Muisc")]
    public GameObject playerAudioObject;
    public AudioClip jump;
    public AudioClip fall;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        ReadInputs();
    }

    void FixedUpdate()
    {
        Move();
    }

    public bool hasAlreadyJumped;
    public bool isFallingDown;
    public Vector2 boxSize; 
    void ReadInputs()
    {
        moveDirection = Keyboard.current.aKey.isPressed ? -1 : Keyboard.current.dKey.isPressed ? 1 : 0;

        hasJumped = Input.GetButtonDown("Jump");
        isGrounded = Physics2D.BoxCast((Vector2)transform.position + Vector2.down * boxCastPosition, boxSize, 0, Vector2.down, 0, LayerMask.GetMask("WhatIsGround"));
        
        if(!isGrounded)
        {
            isFallingDown = true;
        }

        if(hasJumped & isGrounded)
        {
            hasAlreadyJumped = true;
        }

        if(isFallingDown && isGrounded)
        {
            Music(fall);
            isFallingDown = false;
        }
    
        mainForce = isGrounded ? groundForce : airForce;
        rb.linearDamping = isGrounded ? groundLinearDamping : airLinearDamping;                     
    }

    void Move()
    {
        // X movement
        rb.AddForce(Vector2.right * moveDirection * mainForce, forceMode2DX);

        // Y movement
        if(hasAlreadyJumped)
        {
            Music(jump);
            rb.AddForce(Vector2.up * JumpForce, forceMode2DY); 
            hasAlreadyJumped = false;
        }
    }

    void Music(AudioClip clip)
    {
        playerAudioObject.GetComponent<AudioSource>().clip = clip;
        playerAudioObject.GetComponent<AudioSource>().Play();
    }
} 