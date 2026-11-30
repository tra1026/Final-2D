using UnityEngine;

public class Kickable : MonoBehaviour
{
    [SerializeField] Rigidbody2D _rigidbody;
    bool counted;
    public void Kick(Vector3 force)
    {
        _rigidbody.AddForce(force, ForceMode2D.Impulse);
        if (counted) return;
        counted = true;
        FindFirstObjectByType<GameController>().Kicked(gameObject);
    }
}
