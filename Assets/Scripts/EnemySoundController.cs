using UnityEngine;

public class EnemySoundController : MonoBehaviour
{

    public AudioSource audioSource;

    public AudioClip sonidoEnemy;

    public void playEnemy()
    {
        AudioSource.PlayClipAtPoint(sonidoEnemy, transform.position);
    }

}