using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Level3 : MonoBehaviour
{

    [SerializeField] private Image BlackScreen;

    private void Start()
    {
        BlackScreen.DOFade(0, 1f);
        StartCoroutine(Dialogues());
    }

    IEnumerator Dialogues()
    {
        DIalogueManager.Instance.UpdateSpeech("I always end up in a bad situation...");
        yield return new WaitForSeconds(8.5f);

    }

    
}
