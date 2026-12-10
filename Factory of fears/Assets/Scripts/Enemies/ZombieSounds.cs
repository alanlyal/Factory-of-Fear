using UnityEngine;

// random groans + hurt/death/attack sounds for zombies
public class ZombieSounds : MonoBehaviour
{
    [SerializeField] private AudioClip[] groans;
    [SerializeField] private AudioClip[] hurtSounds;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip attackSound;

    [SerializeField] private float minGroanDelay = 4f;
    [SerializeField] private float maxGroanDelay = 9f;
    [SerializeField] private float volume = 0.8f;
    [SerializeField] private float hearingDistance = 20f;

    private AudioSource source;
    private float nextGroan;
    private bool dead;

    private void Awake()
    {
        source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 1f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.maxDistance = hearingDistance;
        source.volume = volume;

        nextGroan = Time.time + Random.Range(0f, maxGroanDelay);
    }

    private void Update()
    {
        if (dead || groans.Length == 0 || Time.time < nextGroan) return;

        source.pitch = Random.Range(0.85f, 1.15f); // bit of pitch change so they dont all sound the same
        source.PlayOneShot(groans[Random.Range(0, groans.Length)]);
        nextGroan = Time.time + Random.Range(minGroanDelay, maxGroanDelay);
    }

    public void PlayHurt()
    {
        if (!dead && hurtSounds.Length > 0)
            source.PlayOneShot(hurtSounds[Random.Range(0, hurtSounds.Length)]);
    }

    public void PlayAttack()
    {
        if (!dead && attackSound != null) source.PlayOneShot(attackSound);
    }

    public void PlayDeath()
    {
        if (dead) return;
        dead = true;
        source.Stop(); // cut off any groan mid way
        if (deathSound != null) source.PlayOneShot(deathSound);
    }
}