using UnityEngine;

public class ExperimentController : MonoBehaviour
{
    public ParticleSystem volcanoParticles;
    public Animator pendulumAnimator;
    private bool isPlaying = false;

    public void TogglePlay()
    {
        isPlaying = !isPlaying;

        if (volcanoParticles != null)
        {
            if (isPlaying) volcanoParticles.Play();
            else volcanoParticles.Stop();
        }

        if (pendulumAnimator != null)
        {
            pendulumAnimator.SetBool("isPlaying", isPlaying);
        }
    }

    // Optional helper to stop all
    public void StopAll()
    {
        isPlaying = false;
        if (volcanoParticles != null) volcanoParticles.Stop();
        if (pendulumAnimator != null) pendulumAnimator.SetBool("isPlaying", false);
    }
}