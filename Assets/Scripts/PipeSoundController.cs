using UnityEngine;

public class PipeSoundController : MonoBehaviour
{

    public AudioSource audioSource;

    public AudioClip sonidoPipe;

    public void playPipe()
    {
        audioSource.PlayOneShot(sonidoPipe);
    }

}