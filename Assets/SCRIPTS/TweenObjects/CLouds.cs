using DG.Tweening;
using UnityEngine;

public class CLouds : MonoBehaviour
{
    public float moveDistance = 20f;
    public float speed = 10f;

    void Start()
    {
        MoveCloud();
    }

    void MoveCloud()
    {
        transform.DOMoveX(transform.position.x - moveDistance, speed)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                // Reset to original position for infinite loop
                transform.position += new Vector3(moveDistance, 0, 0);
                MoveCloud();
            });
    }
}
