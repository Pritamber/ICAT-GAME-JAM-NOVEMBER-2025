using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level2 : MonoBehaviour
{
    [SerializeField] private Image BlackScreen;

    private void Start()
    {
        BlackScreen.DOFade(0, 1f);
        StartCoroutine(Dialogues());
    }

    IEnumerator Dialogues()
    {
        DIalogueManager.Instance.UpdateSpeech("Mom once said.. White guys are bad...");
        yield return new WaitForSeconds(8.5f);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(nextlevel());
        }
    }

    IEnumerator nextlevel()
    {
        BlackScreen.DOFade(1, 0.5f);
        yield return new WaitForSeconds(0.6f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
