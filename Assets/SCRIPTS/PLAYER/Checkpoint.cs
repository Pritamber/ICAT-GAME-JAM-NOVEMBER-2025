using DG.Tweening;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [SerializeField] private Transform Camera;

    public bool sublevel;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            sublevel = !sublevel;
            if (sublevel)
            {
                Camera.DOMoveX(26.6f, 2f).
                  SetEase(Ease.InOutSine);
            }
            else
            {
                Camera.DOMoveX(0, 2f).
                  SetEase(Ease.InOutSine);
            }
            
        }
    }
}
