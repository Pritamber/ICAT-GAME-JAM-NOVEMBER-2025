using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Outro : MonoBehaviour
{
    [SerializeField] private Image BlackScreen;
    [SerializeField] private Transform SpeechBox;
    [SerializeField] private TextMeshProUGUI speechtext;

    [SerializeField] private Transform Credits;
    [SerializeField] private float moveDistance;
    private void Start()
    {
        BlackScreen.DOFade(0, 1f);
        StartCoroutine(Dialogues());
    }

    IEnumerator Dialogues()
    {
        SpeechBox.DOScale(1.2f, 1.5f).SetEase(Ease.OutBack);
        yield return new WaitForSeconds(2f);
        UpdateUiText("Hey Stranger...Thanks for sticking out with me...");
        yield return new WaitForSeconds(3f);
        speechtext.DOFade(0, 1.5f);
        yield return new WaitForSeconds(1.6f);
        UpdateUiText("I always wished to go as high as i can in the sky...");
        yield return new WaitForSeconds(3f);
        speechtext.DOFade(0, 1.5f);
        yield return new WaitForSeconds(1.6f);
        UpdateUiText("This is just the beginning..I still have the whole sky above me...");
        yield return new WaitForSeconds(3f);
        speechtext.DOFade(0, 1.5f);
        yield return new WaitForSeconds(1.6f);
        UpdateUiText("Thank you very much for your time to play this game.");
        yield return new WaitForSeconds(3f);
        speechtext.DOFade(0, 1.5f);
        SpeechBox.DOScale(0, 1.5f);
        yield return new WaitForSeconds(2f);
        MoveCredits();
    }

    void UpdateUiText(string text)
    {
        speechtext.text = text;
        speechtext.DOFade(1, 1.5f);
    }

    void MoveCredits()
    {
        Credits.transform.DOMoveY(transform.position.y - moveDistance, 10)
           .SetEase(Ease.Linear)
           .OnComplete(() =>
           {
               // Reset to original position for infinite loop
               transform.position += new Vector3(moveDistance, 0, 0);
               MoveCredits();
           });
    }
}
