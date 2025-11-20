using UnityEngine;
using UnityEngine.InputSystem;

public class DontDieonlevel : MonoBehaviour
{
    public static DontDieonlevel Instance;
    public Transform LightPos;
    Camera maincam;
    bool caughtcursor;
    private void Awake()
    {
        if (Instance == null)
        {
            DontDestroyOnLoad(gameObject);
            Instance = this;
        }

        maincam = Camera.main;
        GameOpen.CaughtCursor += () =>
        {
            caughtcursor = true;
        };
    }

    private void Update()
    {
        if (caughtcursor)
        {


            Vector2 mousepos = maincam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            LightPos.position = mousepos;
        }
    }
}
