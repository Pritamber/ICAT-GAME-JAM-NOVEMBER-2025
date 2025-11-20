using UnityEngine;

public class BreakObstacle : MonoBehaviour
{
    private int attacked;
    [SerializeField] private ParticleSystem breakingeffect;
    private void OnMouseDown()
    {
        breakingeffect.transform.position = transform.position;
        attacked++;
        breakingeffect.Play();
        if(attacked == 25)
        {
            DIalogueManager.Instance.UpdateSpeech("Keep going...Attack...");
        }

        if(attacked >= 50)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            DIalogueManager.Instance.UpdateSpeech("Maybe we can break this..");
        }
    }
}
