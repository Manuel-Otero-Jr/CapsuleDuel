
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BattleAudio : MonoBehaviour
{
    private AudioSource source;

    private AudioClip attackSound;
    private AudioClip hitSound;
    private AudioClip supportSound;
    private AudioClip ultimateSound;
    private AudioClip victorySound;

    private void Awake()
    {
        source = GetComponent<AudioSource>();

        source.playOnAwake = false;
        source.spatialBlend = 0f;

        AudioListener.volume =
            PlayerPrefs.GetFloat("MasterVolume", 1f);

        attackSound = GenerateTone(600f, 200f, 0.15f);
        hitSound = GenerateTone(180f, 60f, 0.2f);
        supportSound = GenerateTone(400f, 800f, 0.3f);
        ultimateSound = GenerateTone(100f, 1000f, 0.6f);
        victorySound = GenerateTone(400f, 1200f, 0.8f);
    }

    private AudioClip GenerateTone(
        float startFrequency,
        float endFrequency,
        float duration)
    {
        int sampleRate = 44100;

        int sampleCount =
            Mathf.CeilToInt(sampleRate * duration);

        float[] samples = new float[sampleCount];

        float phase = 0f;

        for (int i = 0; i < sampleCount; i++)
        {
            float progress = (float)i / sampleCount;

            float frequency = Mathf.Lerp(
                startFrequency,
                endFrequency,
                progress);

            phase += 2f * Mathf.PI
                * frequency / sampleRate;

            float envelope = Mathf.Min(
                progress * 20f,
                (1f - progress) * 5f);

            envelope = Mathf.Clamp01(envelope);

            samples[i] =
                Mathf.Sin(phase) * envelope * 0.3f;
        }

        AudioClip clip = AudioClip.Create(
            "GeneratedSound",
            sampleCount,
            1,
            sampleRate,
            false);

        clip.SetData(samples, 0);

        return clip;
    }

    public void PlayAttack()
    {
        source.PlayOneShot(attackSound);
    }

    public void PlayHit()
    {
        source.PlayOneShot(hitSound);
    }

    public void PlaySupport()
    {
        source.PlayOneShot(supportSound);
    }

    public void PlayUltimate()
    {
        source.PlayOneShot(ultimateSound);
    }

    public void PlayVictory()
    {
        source.PlayOneShot(victorySound);
    }
}