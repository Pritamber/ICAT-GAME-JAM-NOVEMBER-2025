using DG.Tweening;
using System.Collections;
using TMPro;
using UnityEngine;

public class DIalogueManager : MonoBehaviour
{
    [SerializeField] private Transform SpeechBox;
    [SerializeField] private TextMeshProUGUI speechText;
    [SerializeField] private float SpeechSpeed;
    [SerializeField] private PlayerController player;
    [SerializeField] private float NextSpeechTime = 10f;
    public static DIalogueManager Instance;

    public bool talking;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(Instance);
        }
    }

    

    IEnumerator ShowTextBox()
    {
        yield return new WaitForSeconds(1f);
        if (player != null)
        {
            player.canmove = true;
        }
        SpeechBox.DOScale(1.2f, 1).
        SetEase(Ease.OutBack);

        yield return new WaitForSeconds(1f);

       
        speechText.DOFade(1f, SpeechSpeed);

        yield return new WaitForSeconds(SpeechSpeed + 1f);
        SpeechBox.DOScale(0, 1f).SetEase(Ease.InBack);
        yield return new WaitForSeconds(NextSpeechTime);
        talking = false;
    }

    public void UpdateSpeech(string speech)
    {
        if (talking) return;

        talking = true;

        speechText.text = speech;
        speechText.alpha = 0;

        StartCoroutine(ShowTextBox());
    }
}
