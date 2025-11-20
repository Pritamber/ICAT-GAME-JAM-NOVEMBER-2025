using DG.Tweening;
using UnityEngine;

public class OnePointToanother : MonoBehaviour
{
    private void OnEnable()
    {
        transform.DOMoveY(-2,1f)
            .SetEase(Ease.InOutSine);
    }

    private void OnDisable()
    {
        transform.localPosition = Vector3.zero;
    }

}
