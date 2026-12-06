using System.Collections.Generic;
using UnityEngine;

public class Kickable : MonoBehaviour
{
    [SerializeField] Rigidbody2D _rigidbody;
    [SerializeField] private ItemRarity _rarity = ItemRarity.Common;
    bool counted;
    [SerializeField] private GameObject _floor;
    [SerializeField] private GameObject _explosionPrefab;
    private bool _hasExploded;
    private const float LaunchGrace = 0.15f;
    private float _canExplodeAt;

    private const float BumpSpeed = 8f;
    private readonly RaycastHit2D[] _groundHits = new RaycastHit2D[16];
    private readonly RaycastHit2D[] _pushHits = new RaycastHit2D[16];
    private readonly List<Kickable> _pushChain = new List<Kickable>();
    private ContactFilter2D _groundFilter;
    private ContactFilter2D _foodFilter;
    private float _lastPushStep = -1f;
    private float _bumpDirection;
    private Collider2D _itemCollider;

    private void Awake()
    {
        _itemCollider = GetComponent<Collider2D>();
        _groundFilter.useTriggers = false;
        _foodFilter.useTriggers = false;
        _foodFilter.SetLayerMask(LayerMask.GetMask("KickableItem"));
        _rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    private void FixedUpdate()
    {
        float direction = _bumpDirection;
        _bumpDirection = 0f;
        if (counted || direction == 0f)
            return;

        Vector2 offset = Vector2.right * (direction * BumpSpeed * Time.fixedDeltaTime);
        _pushChain.Clear();
        if (!CollectPushChain(offset, _pushChain))
            return;

        foreach (Kickable item in _pushChain)
        {
            item._lastPushStep = Time.fixedTime;
            item._rigidbody.MovePosition(item._rigidbody.position + offset);
        }
    }

    private bool CollectPushChain(Vector2 offset, List<Kickable> chain)
    {
        if (chain.Contains(this))
            return true;

        if (counted || _lastPushStep == Time.fixedTime || !HasSupport(offset))
            return false;

        chain.Add(this);
        float direction = Mathf.Sign(offset.x);
        int hits = _itemCollider.Cast(Vector2.right * direction, _foodFilter, _pushHits, Mathf.Abs(offset.x));
        for (int i = 0; i < hits; i++)
        {
            Collider2D other = _pushHits[i].collider;
            if ((other.bounds.center.x - _itemCollider.bounds.center.x) * direction <= 0f)
                continue;

            if (!other.TryGetComponent<Kickable>(out var next) || !next.CollectPushChain(offset, chain))
                return false;
        }

        return true;
    }

    private bool HasSupport(Vector2 offset)
    {
        Bounds bounds = _itemCollider.bounds;
        Vector2 probe = new Vector2(bounds.center.x, bounds.min.y + 0.02f) + offset;
        int hits = Physics2D.Raycast(probe, Vector2.down, _groundFilter, _groundHits, 0.12f);
        for (int i = 0; i < hits; i++)
        {
            if (_groundHits[i].collider.CompareTag("Ground"))
                return true;
        }

        return false;
    }

    public void Kick(Vector2 launchVelocity)
    {
        if (counted) return;

        counted = true;
        _canExplodeAt = Time.time + LaunchGrace;
        _rigidbody.bodyType = RigidbodyType2D.Dynamic;
        _rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        _rigidbody.linearVelocity = launchVelocity;
        FindAnyObjectByType<GameController>().Kicked(gameObject, _rarity);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (counted)
            TryExplodeOnImpact(collision);
        else
            UpdatePushDirection(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (counted)
            TryExplodeOnImpact(collision);
        else
            UpdatePushDirection(collision);
    }

    private void UpdatePushDirection(Collision2D collision)
    {
        if (_itemCollider == null || _rigidbody.bodyType != RigidbodyType2D.Kinematic ||
            collision.rigidbody == null ||
            !collision.rigidbody.TryGetComponent<Player>(out var player) ||
            !player.isActiveAndEnabled)
            return;

        float move = Input.GetAxisRaw("Horizontal");
        for (int i = 0; i < collision.contactCount; i++)
        {
            float normalX = collision.GetContact(i).normal.x;
            if (Mathf.Abs(normalX) > 0.65f && move * normalX > 0f)
            {
                _bumpDirection = Mathf.Sign(normalX);
                return;
            }
        }
    }

    private void TryExplodeOnImpact(Collision2D collision)
    {
        if (!counted || _hasExploded || Time.time < _canExplodeAt ||
            collision.contactCount == 0 || collision.gameObject.GetComponentInParent<Player>() != null)
            return;
        if (_explosionPrefab == null)
            return;
        _hasExploded = true;
        Instantiate(_explosionPrefab, collision.GetContact(0).point, Quaternion.identity);
        Destroy(gameObject);
    }
}
