using UnityEngine;

public class PlayerSoundController : MonoBehaviour
{

    public AudioSource audioSource;
    public AudioClip sonidoSaltar;

    public AudioClip sonidoPeso;


    public AudioClip sonidoMuerte;

    public AudioClip sonidoDamage;


    public void playSaltar()
    {
        audioSource.PlayOneShot(sonidoSaltar);
    }

    public void playMuerte()
    {
        audioSource.PlayOneShot(sonidoMuerte);
    }

    public void playPeso()
    {
        audioSource.PlayOneShot(sonidoPeso);
    }
    public void playDamage()
    {
        audioSource.PlayOneShot(sonidoDamage);
    }

}
