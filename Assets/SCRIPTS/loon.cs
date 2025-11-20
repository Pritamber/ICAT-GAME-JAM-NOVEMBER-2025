using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class loon : MonoBehaviour
{
    Rigidbody2D rb;

    [SerializeField] private Image BlackScreen;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        float value = Mathf.Sin(Time.time) * 0.5f;
        rb.linearVelocity = new Vector2(0,value);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(EndLevel());
        }
    }

    IEnumerator EndLevel()
    {
        DIalogueManager.Instance.UpdateSpeech("Woww... My dream is finally coming true....");
        yield return new WaitForSeconds(3f);
        BlackScreen.DOFade(1, 3f);
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
