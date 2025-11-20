using UnityEngine;

public class objectgobacktostart : MonoBehaviour
{
    private Vector2 startingpos;
    private Quaternion startingrot;
    [SerializeField] private Rigidbody2D body;
    private void OnEnable()
    {
        startingpos = transform.position;
        startingrot = transform.rotation;
        PlayerController.PlayerDied += ResetObject;
    }
    void ResetObject()
    {
        if (body != null)
            body.bodyType = RigidbodyType2D.Static;
        transform.SetPositionAndRotation(startingpos, startingrot);
    }
    private void OnDisable()
    {
        PlayerController.PlayerDied -= ResetObject;
    }
}
