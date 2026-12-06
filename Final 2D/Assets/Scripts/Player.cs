using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] float _speed = 8, _jump = 8;
    Rigidbody2D body;
    Collider2D feet;
    SpriteRenderer sprite;
    Animator animator;
    readonly ContactPoint2D[] contacts = new ContactPoint2D[16];
    float nextKick;
    float _moveInput;
    bool _jumpRequested;
    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        feet = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }
    bool OnGround()
    {
        int count = feet.GetContacts(contacts);
        for (int i = 0; i < count; i++)
            if (contacts[i].normal.y > 0.65f && (contacts[i].collider.CompareTag("Ground") || contacts[i].otherCollider.CompareTag("Ground")))
                return true;
        return false;
    }
    void Update()
    {
        _moveInput = Input.GetAxisRaw("Horizontal");
        _jumpRequested |= Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow);

        if (_moveInput != 0f)
            sprite.flipX = _moveInput < 0f;

        if (Time.time < nextKick || !Input.GetKeyDown(KeyCode.Space)) return;
        animator.SetTrigger("Kick");
        nextKick = Time.time + 0.75f;
        float direction = sprite.flipX ? -1 : 1;
        Vector2 center = (Vector2)feet.bounds.center + Vector2.right * direction * 0.55f;
        Vector2 size = new Vector2(2.1f, feet.bounds.size.y);

        foreach (var hit in Physics2D.OverlapBoxAll(center, size, 0f))
        {
            if (hit.TryGetComponent(out Kickable item))
                item.Kick(new Vector2(direction * 5f, 5.5f));
        }
    }
    void FixedUpdate()
    {
        bool grounded = body.linearVelocity.y <= 0.05f && OnGround();
        float vertical = body.linearVelocity.y;

        if (_jumpRequested && grounded)
        {
            vertical = _jump;
            grounded = false;
        }

        _jumpRequested = false;
        body.linearVelocity = new Vector2(_moveInput * _speed, vertical);
        animator.SetBool("Walking", _moveInput != 0f);
        animator.SetBool("Airborne", !grounded);
    }

    void OnDisable()
    {
        _moveInput = 0f;
        _jumpRequested = false;
        if (body != null) body.linearVelocityX = 0;
    }
}
