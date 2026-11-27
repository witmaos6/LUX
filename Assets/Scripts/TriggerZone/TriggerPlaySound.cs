using UnityEngine;

public class TriggerPlaySound : TriggerCollision
{
    [SerializeField] AudioClip playSound;
    [SerializeField] Transform playTransform;
    public override void EnterTrigger(GameObject collisionObject)
    {
        if(playSound != null)
        {
            AudioSource.PlayClipAtPoint(playSound, playTransform.position);
        }
    }
}
