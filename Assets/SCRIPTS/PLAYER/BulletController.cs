using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BulletController : MonoBehaviour
{
    [SerializeField] private float BulletMoveSpeed = 9f;

    private Rigidbody2D rb;

    public Vector2 bulletforward;
    [SerializeField] private Light2D bulletLight;
    private void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 10f);
    }
    private void Update()
    {
        rb.linearVelocity = bulletforward * BulletMoveSpeed;
        bulletLight.intensity = (Mathf.Sin(Time.time) + 1 ) *2;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Destroy(gameObject);
    }
}
