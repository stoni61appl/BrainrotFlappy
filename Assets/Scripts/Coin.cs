using UnityEngine;

public class Coin : MonoBehaviour
{

    public CoinSoundController coinSoundController;

    [SerializeField] private int points = 30;

    [SerializeField] private float lifeTime = 10f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        Fly jugador = other.GetComponentInParent<Fly>();

        if (jugador != null)
        {
            
            Score.instance.AddPoints(points);

            Destroy(gameObject);

            coinSoundController.playCoin();
        }
    }
}
