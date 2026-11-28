using UnityEngine;

public class PipeScore : MonoBehaviour
{
    public PipeSoundController pipeSoundController;
    [SerializeField] private int points = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Score.instance.AddPoints(points);
            pipeSoundController.playPipe();
        }
    }
}
