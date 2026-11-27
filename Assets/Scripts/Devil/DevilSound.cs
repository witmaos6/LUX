using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class DevilSound : MonoBehaviour
{
    [Header("Sound")]
    public AudioClip basicSound;
    public AudioClip detectSound;
    public AudioClip investigateSound;

    private AudioSource audioSource;
    private bool playingEffectSound = false;

    Coroutine detectSoundCoroutine;
    Coroutine investigateSoundCoroutine;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1;
    }

    private void Start()
    {
        audioSource.clip = basicSound;
        audioSource.Play();
    }

    public void PlayDetectSound()
    {
        if(playingEffectSound == false && detectSoundCoroutine == null)
        {
            detectSoundCoroutine = StartCoroutine(SetPlayEffectSound(detectSound.length));
        }
    }

    IEnumerator SetPlayEffectSound(float soundLength)
    {
        audioSource.Stop();
        playingEffectSound = true;

        float prevDistance = audioSource.maxDistance;
        audioSource.maxDistance = prevDistance * 2;
        audioSource.PlayOneShot(detectSound);

        yield return new WaitForSeconds(soundLength);

        playingEffectSound = false;
        audioSource.maxDistance = prevDistance;
        detectSoundCoroutine = null;
        audioSource.Play();
    }

    public void PlayInvestigateSound()
    {
        if (playingEffectSound == false && investigateSoundCoroutine == null)
        {
            investigateSoundCoroutine = StartCoroutine(DelayInvestigateSound());
        }
    }

    IEnumerator DelayInvestigateSound()
    {
        yield return new WaitForSeconds(1f);

        audioSource.Stop();
        audioSource.PlayOneShot(investigateSound);

        StartCoroutine(SetPlayEffectSound(investigateSound.length));

        investigateSoundCoroutine = null;
    }

    public void AudioStop()
    {
        if(detectSoundCoroutine != null)
        {
            StopCoroutine(detectSoundCoroutine);
            detectSoundCoroutine = null;
        }
        if(investigateSoundCoroutine != null)
        {
            StopCoroutine(investigateSoundCoroutine);
            investigateSoundCoroutine = null;
        }
        audioSource.Stop();
    }
}
