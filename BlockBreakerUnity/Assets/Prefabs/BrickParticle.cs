
using UnityEngine;

public class BrickParticle : MonoBehaviour
{
    [SerializeField] private ParticleSystem particle;

    public void PlayEffect(Color brickColor)
    {
        if (particle == null)
            particle = GetComponent<ParticleSystem>();

        var main = particle.main;
        main.startColor = brickColor;

        particle.Play();

        Destroy(gameObject, 1f);
    }
}
