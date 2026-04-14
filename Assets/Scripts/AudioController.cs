using UnityEngine;
using UnityEngine.Audio;

public class AudioController : MonoBehaviour
{

    [SerializeField]
    AudioMixerSnapshot exploring;
    [SerializeField]
    AudioMixerSnapshot battling;

    [SerializeField]
    AudioSource stingSound;


    private float transitionTime = 1f;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "BattleZone")
        {
            battling.TransitionTo(transitionTime);
            stingSound.Play();
        }

        else if (other.tag == "GraveYard")
        {
            stingSound.Play();

        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "BattleZone")
        {
            exploring.TransitionTo(transitionTime);
        }
    }

}
