using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class UnlockedDestroy : MonoBehaviour
{
    public GameEvent unlockEvent;

    public Vector3 soundPosition = Vector3.zero; // 현재 사용 안함
    public float soundStrength = 1f;
    public float soundRange = 5f;

    public AudioClip sound;

    AudioSource audioSource;

    private void OnEnable() => GameEventManager.Subscribe(unlockEvent, Unlocked);
    private void OnDisable() => GameEventManager.Unsubscribe(unlockEvent, Unlocked);

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 1f;
        audioSource.clip = sound;
        audioSource.loop = false;
        audioSource.playOnAwake = false;
    }

    void Unlocked()
    {
        if (sound != null)
        {
            audioSource.Play();
        }

        DevilDispatcher.Instance.NotifySuspicionSource(transform.position, soundRange, soundStrength);

        Destroy(gameObject, sound.length);
    }
}
