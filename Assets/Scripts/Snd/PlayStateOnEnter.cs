using UnityEngine;


public class PlaySoundOnStateEnter : StateMachineBehaviour
{
    [SerializeField] private AudioClip _clip;
    [SerializeField, Range(0f, 1f)] private float _volume = 1f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_clip == null)
            return;

        
        AudioSource source = animator.GetComponent<AudioSource>();

        if (source != null)
            source.PlayOneShot(_clip, _volume);
        else
            AudioSource.PlayClipAtPoint(_clip, animator.transform.position, _volume);
    }
}
