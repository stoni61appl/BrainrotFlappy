using UnityEngine;

public class CoinSoundController : MonoBehaviour
{

    public AudioSource audioSource;
    
    public AudioClip sonidoCoin;

    public void playCoin()
    {
        AudioSource.PlayClipAtPoint(sonidoCoin, transform.position);
    }

}