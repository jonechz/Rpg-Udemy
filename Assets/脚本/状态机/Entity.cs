using System;
using System.Collections;
using UnityEngine;

public class Entity : MonoBehaviour
{
    public event Action OnFliopped;

    public Animator anima { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public Entity_SFX sfx {  get; private set; }

    protected StateMachine stateMachine;
    public int facingDir { get; private set; } = 1;
    [Header("Collision detection")]
    public LayerMask whatIsGround;
    [SerializeField] private float groundCheckDistance;
    [SerializeField] private float wallCheckDistance;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform primaryWallCheck;
    [SerializeField] private Transform seconderyWallCheck;
    public bool groudDetected { get; private set; }
    private bool facingRight = true;
    public bool wallDetected { get; private set; }

    private bool isKnocked;
    private Coroutine knockbackCo;
    private Coroutine slowDownCo;

    protected virtual void Awake()
    {
        anima = GetComponentInChildren<Animator>();
        rb = GetComponentInChildren<Rigidbody2D>();
        sfx = GetComponent<Entity_SFX>();
        stateMachine = new StateMachine();
    }


    protected virtual void Start()
    {
    }
    protected virtual void Update()
    {
        HandleCollisionDetection();
        stateMachine.UpdateActiveState();
    }
    public virtual void StopSlowDown()
    {
        slowDownCo = null;
    }
    public void ReciveKnockback(Vector2 knockback, float duration)
    {
        if (knockbackCo != null)
            StopCoroutine(knockbackCo);

        knockbackCo = StartCoroutine(KnockbackCo(knockback, duration));
    }

    private IEnumerator KnockbackCo(Vector2 knockback, float duration)
    {
        isKnocked = true;
        rb.velocity = knockback;

        yield return new WaitForSeconds(duration);

        rb.velocity = Vector2.zero;
        isKnocked = false;
    }

    public virtual void EntityDeath()
    {

    }
    public virtual void SlowDownEntityBy(float duration, float slowMultiplier,bool canOverrideSlowEffect = false)
    {
        if (slowDownCo != null)
        {
            if (canOverrideSlowEffect)
                StopCoroutine(slowDownCo);
            else
                return;

        }

        slowDownCo = StartCoroutine(SlowDownEntityCo(duration, slowMultiplier));

    }
    protected virtual IEnumerator SlowDownEntityCo(float duration, float slowMultiplier)
    {
        yield return null;
    }
    public void SetVelocity(float xVelocty, float yVelocty)
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector2(xVelocty, yVelocty);
        HandleFlip(xVelocty);
    }
    public void CurrentStateAnimationTrigger()
    {
        stateMachine.currenstate.AnimationTrigger();
    }
    public void HandleFlip(float xVelcoity)
    {
        if (xVelcoity > 0 && facingRight == false)
            Flip();
        if (xVelcoity < 0 && facingRight == true)
            Flip();
    }
    public void Flip()
    {
        transform.Rotate(0, 180, 0);
        facingRight = !facingRight;
        facingDir = facingDir * -1;
        OnFliopped?.Invoke();
    }
    private void HandleCollisionDetection()
    {
        groudDetected = Physics2D.Raycast(groundCheck.position, Vector2.down, groundCheckDistance, whatIsGround);

        if (seconderyWallCheck != null)
        {
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround)
                && Physics2D.Raycast(seconderyWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);

        }
        else
            wallDetected = Physics2D.Raycast(primaryWallCheck.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundCheck.position, groundCheck.position + new Vector3(0, -groundCheckDistance, 0));
        Gizmos.DrawLine(primaryWallCheck.position, primaryWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));
        if (seconderyWallCheck != null)
            Gizmos.DrawLine(seconderyWallCheck.position, seconderyWallCheck.position + new Vector3(wallCheckDistance * facingDir, 0));
    }
}
