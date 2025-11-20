using DG.Tweening;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOpen : MonoBehaviour
{
    [SerializeField] private Transform LightPos;

    [SerializeField] private Transform SpeechBox;
    [SerializeField] private TextMeshProUGUI speechText;
    private Camera maincam;
    [SerializeField] private GameObject CursorObject;
    [SerializeField] private float SppechSpeed;
    [SerializeField] private GameObject Player;
    [SerializeField] private Image lightglobal;
    public static Action CaughtCursor;
    public static Action FoundPlayer;

    [SerializeField] private GameObject Options1;
    [SerializeField] private Image SplashImage;
    private void Start()
    {
        maincam = Camera.main;
        Cursor.lockState = CursorLockMode.Confined;
        StartCoroutine(textmanager());
        CaughtCursor += ()=> StartCoroutine(afterCatching());
        FoundPlayer += () => StartCoroutine(foundplayer());
    }
    private void Update()
    {
       
        
    }
    public void Yes()
    {
        StartCoroutine(PlayersaidYes());

        Options1.transform.DOScale(0, 1.5f);
    }

    public void No()
    {
        Application.Quit();
    }

    IEnumerator PlayersaidYes()
    {
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("I feel happy after a long period of time...");
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("Well...Now..I just need to .... uhh");
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("get...up...up..uhh....");
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("Help me please :( ");

        lightglobal.DOFade(1, 2.5f);

        yield return new WaitForSeconds(2.6f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
    IEnumerator foundplayer()
    {
        speechText.color = Color.black;
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(1f);
        UpdateText("Glad you found me.. ");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(1f);
        UpdateText("I was a bit scared in the dark as well...hehe");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(1f);
        UpdateText("Since you are here..");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(1f);
        UpdateText("Will you help me acheive my goal ??");

        Options1.SetActive(true);
        Options1.transform.DOScale(1, 1.5f);
    }
    IEnumerator afterCatching()
    {
        //caughtcursor = true;

        speechText.DOFade(0, 1f);
        UpdateText("Umm uh, good job ...");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("Now try to find me...\nhehe...");
        Player.SetActive(true);
    }

    IEnumerator textmanager()
    {

        SplashImage.DOFade(1, 3f);
        yield return new WaitForSeconds(3f);
        SplashImage.DOFade(0, 3f);
        yield return new WaitForSeconds(3f);

        SpeechBox.DOScale(1.2f, 1).
        SetEase(Ease.OutBack);
        yield return new WaitForSeconds(1f);

        UpdateText("Hi stranger....I hope you are doing well...");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("Me ?? You can call me box or cube or maybe square...");
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("Ohh you mean you can't see me ? Well... umm");

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);
        UpdateText("My friend can help maybe...umm he might be around");
        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);

        yield return new WaitForSeconds(SppechSpeed);

        UpdateText("There he is...");
        CursorObject.SetActive(true);

        yield return new WaitForSeconds(SppechSpeed);
        speechText.DOFade(0, 1f);
        UpdateText("Uhh ... You might need to get a hold of him....");



    }

    void UpdateText(string message)
    {
        speechText.text = message;
        speechText.DOFade(1f, 3f);
    }
}
