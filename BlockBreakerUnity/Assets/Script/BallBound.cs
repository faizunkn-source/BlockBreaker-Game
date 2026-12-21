
using UnityEngine;

public class BallBounceSound : MonoBehaviour
{
    [SerializeField] private AudioClip bounceSound;
    [SerializeField] private float volume = 0.5f;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        audioSource.PlayOneShot(bounceSound, volume);
    }
}
