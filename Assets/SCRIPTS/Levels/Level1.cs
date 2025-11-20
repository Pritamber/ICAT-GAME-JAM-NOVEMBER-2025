using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Level1 : MonoBehaviour
{
    [SerializeField] private Image BlackScreen;
    Camera maincam;
    private void Start()
    {
        BlackScreen.DOFade(0, 1.5f);
        StartCoroutine(Dialogues());

        maincam = Camera.main;
    }

    IEnumerator Dialogues()
    {
        DIalogueManager.Instance.UpdateSpeech("Thanks for helping me over there....");
        yield return new WaitForSeconds(8.5f);

        DIalogueManager.Instance.UpdateSpeech("My friend can help you utilize the buttons...");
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

    private void Update()
    {
        Vector2 mousepos = maincam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        DontDieonlevel.Instance.LightPos.position = mousepos;
    }
}
