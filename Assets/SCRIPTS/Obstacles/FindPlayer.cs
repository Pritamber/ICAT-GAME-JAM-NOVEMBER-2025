using UnityEngine;

public class FindPlayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Level2Enemy enemy = transform.parent.GetComponent<Level2Enemy>();
            enemy.playerfound = true;
            enemy.dir = (collision.transform.position - transform.parent.position).normalized;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            transform.parent.GetComponent<Level2Enemy>().playerfound = false;
        }
    }
}
