using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorMove : MonoBehaviour
{
    [SerializeField] private Texture2D mousecursor;
    [SerializeField] private Transform light2d;
    private void OnEnable()
    {
       //mousecursor = GetComponent<Texture2D>();
        transform.DOLocalMoveY(1, 1).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        transform.DOLocalMoveX(-11,5).SetEase(Ease.InOutSine).SetLoops(-1,LoopType.Yoyo);
        transform.DORotate(new Vector3(0, 0, 360), 3f).SetLoops(-1, LoopType.Yoyo);
    }

    private void OnMouseDown()
    {
        Cursor.SetCursor(mousecursor, Vector2.zero, CursorMode.Auto);
        GameOpen.CaughtCursor.Invoke();
        Destroy(gameObject);
    }
}
