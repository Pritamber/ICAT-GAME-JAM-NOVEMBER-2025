using DG.Tweening;
using UnityEngine;

public class DropObstacle : MonoBehaviour
{
    [SerializeField] private Rigidbody2D Box;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Box.bodyType = RigidbodyType2D.Dynamic;
            Box.AddForce((collision.transform.position - Box.transform.position).normalized * 3f, ForceMode2D.Impulse);
            Box.DORotate(180f, 1f);
        }
    }
}
