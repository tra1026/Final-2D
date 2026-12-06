using UnityEngine;

// Write a timer that destroys the gameobject it's attached to when time is up.
// Use this to remove your explosion VFX when they're done playing.
public class TimedDestroy : MonoBehaviour
{
    private void Start()
    {
        AudioClip clip = GetComponent<AudioSource>()?.clip;
        float lifetime = clip != null ? clip.length : 1f;
        Destroy(gameObject, lifetime);
    }
}
