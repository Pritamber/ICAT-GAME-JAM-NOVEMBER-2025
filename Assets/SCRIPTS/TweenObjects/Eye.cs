using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class Eye : MonoBehaviour
{
    [SerializeField] float WaitTime = 0.2f;
    [SerializeField] float duration = 0.5f;
    private void OnEnable()
    {
        Vector3 originalscale = transform.localScale;

        Sequence seq = DOTween.Sequence();

        seq.Append(transform.DOScaleY(0, duration))     // scale up
         .AppendInterval(WaitTime)                         // wait
         .Append(transform.DOScaleY(originalscale.y, duration)) // scale back
         .AppendInterval(WaitTime)                         // wait again
         .SetLoops(-1, LoopType.Restart);
    }
}
