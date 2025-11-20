using System.Collections;
using UnityEngine;

public class Level2Enemy : MonoBehaviour
{
    public Transform[] jumpPoints; // platform points
    public float jumpForce = 10f;
    public float horizontalForce = 5f;
    private float totalTime;

    private Rigidbody2D rb;

    public LayerMask groundLayer;
    int currentwaypoint = 0;

    [Header("SHOOTING")]
    [SerializeField] private GameObject BulletPrefab;
    [SerializeField] private Transform BulletShootPoint;
    public bool playerfound;
    //private float timer = 0;
    public float ShootingCooldown = 3f;
    public Vector2 dir;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        StartCoroutine(MoveEnemy());
    }

    //private void Update()
    //{
    //    if (playerfound)
    //    {
    //        timer += Time.deltaTime;

    //        if (timer > ShootingCooldown) 
    //        {
    //            ShootPlayer();
    //        }
    //    }
    //}
    IEnumerator MoveEnemy()
    {
        JumpToTarget();
        yield return new WaitForSeconds(totalTime+1.5f);
        StartCoroutine(MoveEnemy());
    }
 
    public void JumpToTarget()
    {
        
        int randomwaypoint = 0;
        while(currentwaypoint == randomwaypoint)
        {
            randomwaypoint = Random.Range(0, jumpPoints.Length);
        }
        currentwaypoint = randomwaypoint;
        Vector2 velocity = CalculateJumpVelocity(transform.position, jumpPoints[randomwaypoint].position);

        if(transform.position.x > jumpPoints[randomwaypoint].position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = Vector3.one;
        }
        rb.linearVelocity = velocity;
    }

    Vector2 CalculateJumpVelocity(Vector2 start, Vector2 end)
    {
        float gravity = Mathf.Abs(Physics2D.gravity.y);

        float heightjumped = jumpForce;

        // If the end is above the jump peak, increase height automatically
        if (end.y > start.y + heightjumped)
        {
            heightjumped = end.y - start.y + 0.5f; // always 1 unit above target
        }

        // Time to go up
        float timeUp = Mathf.Sqrt(2f * heightjumped / gravity);

        // Time to fall down
        float deltaY = (start.y + heightjumped) - end.y;
        float timeDown = Mathf.Sqrt(2f * deltaY / gravity);

         totalTime = timeUp + timeDown;

        // Horizontal velocity
        float vx = (end.x - start.x) / totalTime;

        // Vertical velocity
        float vy = Mathf.Sqrt(2f * gravity * heightjumped);

        return new Vector2(vx, vy);
    }

    //public void ShootPlayer()
    //{
    //    GameObject bullet = Instantiate(BulletPrefab, BulletShootPoint.position, transform.rotation);
    //    bullet.GetComponent<BulletController>().bulletforward = dir ;
    //}
}
