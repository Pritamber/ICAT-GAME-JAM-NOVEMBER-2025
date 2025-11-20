using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    //<<<<<<<<-------------------------REFERENCED SCRIPTS------------------------------------>>>>>>>>>
    private PlayerInputActions inputs;



    //<<<<<<---------------------------PUBLIC VARIABLES------------------------------->>>>>
    [Header("MOVEMENT PROPERTIES")]
    public bool canmove;
    public float MoveSpeed = 3f;
    public float JumpSpeed = 5f;
    public LayerMask GroundLayer;
    public LayerMask SlopeLayer;
    public Transform GroundDetectionPoint;
    [SerializeField] private Transform StartingPoint;
    [SerializeField] private Checkpoint checkpoint;
    [SerializeField] private AudioSource DeadSound;
    private int died;
    [Header("SHOOTING PROPERTIES")]
    public GameObject BulletPrefab;
    public Transform BulletShootPoint;
    public float SlopeSlidingSpeed = 55f;

    public static System.Action PlayerDied;
    //<<<<<----------------------------PRIVATE VARIABLES------------------------------>>>>>
    private Vector2 moveInput;
    private Rigidbody2D rb;
    private float flippedTimer = 0;
    private Camera maincam;
    private float maxHealth = 100;
    public float currentHealth;

    private float damagePerSecond = 10f;

    private float damageTimer = 0;
    private float flippedCounter;
    private SpriteRenderer sr;
    private void Awake()
    {
        inputs = new PlayerInputActions();
    }

    private void OnEnable()
    {
        maincam = Camera.main;
        InputSystem.DisableDevice(Keyboard.current);
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        inputs.Enable();
        inputs.Player.Move.performed += OnMove;
        inputs.Player.Move.canceled += ctx => moveInput = ctx.ReadValue<Vector2>();
        inputs.Player.Jump.started += OnJump;

        inputs.Player.Attack.started += OnShoot;
        currentHealth = maxHealth;
       
    }

    public void ApplyDOT()
    {
        damageTimer = 0.2f;
    }
    private void OnShoot(InputAction.CallbackContext context)
    {
        GameObject bullet = Instantiate(BulletPrefab, BulletShootPoint.position, transform.rotation);
        bullet.GetComponent<BulletController>().bulletforward = transform.right * transform.localScale.x;
    }

    private void OnMove(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();

        transform.localScale = new Vector3(moveInput.x, 1, 1);
    }

    private void OnJump(InputAction.CallbackContext ctx)
    {
        if (IsGrounded())
        {
            rb.AddForce(Vector2.up * JumpSpeed, ForceMode2D.Impulse);
        }
    }
    private void Update()
    {
        damageTimer = Mathf.Clamp(damageTimer, 0, Mathf.Infinity);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        if (damageTimer > 0)
        {
            damageTimer -= Time.deltaTime;
            currentHealth -= damagePerSecond * Time.deltaTime;

            if (currentHealth <= 0)
            {
                if (SceneManager.GetActiveScene().buildIndex == 2)
                {
                    if(died ==1)
                        DIalogueManager.Instance.UpdateSpeech("I don't like too much water...");
                    else if(died == 3)
                        DIalogueManager.Instance.UpdateSpeech("Water burns out my fuel...");
                }
                Die();
            }
        }else if(damageTimer <= 0)
        {
            currentHealth += damagePerSecond * Time.deltaTime;
        }
        float t = 1f - (currentHealth / maxHealth);
        sr.color = Color.Lerp(Color.white, Color.black, t);



        float z = transform.localEulerAngles.z;
        if (z > 180f) z -= 360;
        if (System.MathF.Abs(z) > 84f && Mathf.Abs(z) < 95f)
        {
            flippedTimer += Time.fixedDeltaTime;

            if (flippedTimer > 3f)
            {
                flippedTimer = 0;
                flippedCounter++;
                if(flippedCounter > 4 && flippedCounter < 6)
                {
                    DIalogueManager.Instance.UpdateSpeech("Umm... I think I am flipped");
                }
                else if (flippedCounter >= 9)
                {
                    flippedCounter = 0;
                    Die();
                    DIalogueManager.Instance.UpdateSpeech("I cannot handle the world upside down");
                }
            }
        }
        else
        {
            flippedTimer = 0;
        }
    }

    void Die()
    {
        DeadSound.Play();
        damageTimer = 0;
        currentHealth = maxHealth;
        PlayerDied?.Invoke();
        transform.position = StartingPoint.position;
        transform.rotation = StartingPoint.rotation;
        maincam.transform.DOMoveX(0, 0.25f);
        checkpoint.sublevel = false;
        died++;
    }
    private void FixedUpdate()
    {
        if (!canmove) return;
        rb.linearVelocity = new Vector2(moveInput.x * MoveSpeed, rb.linearVelocityY);

        if (!IsGrounded())
        {
            rb.gravityScale += 0.05f;
        }
        else
        {
            rb.gravityScale = 1f;
        }

        RaycastHit2D slopehit = Physics2D.Raycast(transform.position, Vector2.down, 1f, SlopeLayer);

        if(slopehit.collider != null)
        {
            float slopeAngle = Vector2.Angle(slopehit.normal, Vector2.up);

            if(slopeAngle > 5f)
            {
                Vector2 slidedir = new Vector2(slopehit.normal.x, -slopehit.normal.y);

                rb.AddForce(slidedir * SlopeSlidingSpeed);
            }
        }
    }


    bool IsGrounded()
    {
        return Physics2D.BoxCast(transform.position-new Vector3(0,0.5f), new Vector2(1, 0.3f), 0, Vector2.down,0,GroundLayer);
    }



    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("DEATH AREA"))
        {
            Die();
            if(died == 3)
            {
                if (SceneManager.GetActiveScene().buildIndex == 1)
                {
                    DIalogueManager.Instance.UpdateSpeech("Maybe we can use the buttons ?..");
                }
            }
            else if(died > 3)
            {
                if (SceneManager.GetActiveScene().buildIndex == 1)
                {
                    DIalogueManager.Instance.UpdateSpeech("My friend can drag the buttons for you, you know...");
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(transform.position - new Vector3(0, 0.5f), new Vector2(1, 0.3f));
    }



    private void OnDisable()
    {
        inputs.Disable();
    }
}
