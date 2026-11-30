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
        float move = Input.GetAxisRaw("Horizontal");
        bool grounded = body.linearVelocity.y <= 0.05f && OnGround();
        float vertical = body.linearVelocity.y;
        if (grounded && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow)))
        {
            vertical = _jump;
            grounded = false;
        }
        body.linearVelocity = new Vector2(move * _speed, vertical);
        if (move != 0) sprite.flipX = move < 0;
        animator.SetBool("Walking", move != 0);
        animator.SetBool("Airborne", !grounded);
        if (Time.time < nextKick || !Input.GetKeyDown(KeyCode.Space)) return;
        animator.SetTrigger("Kick");
        nextKick = Time.time + 0.75f;
        float direction = sprite.flipX ? -1 : 1;
        Vector2 center = feet.bounds.center;
        foreach (var hit in Physics2D.OverlapBoxAll(center + Vector2.right * direction * 0.8f, new Vector2(1.6f, feet.bounds.size.y), 0))
            if (hit.TryGetComponent(out Kickable item)) item.Kick(new Vector2(direction * 4, 3));
    }
    void OnDisable()
    {
        if (body != null) body.linearVelocityX = 0;
    }
}
