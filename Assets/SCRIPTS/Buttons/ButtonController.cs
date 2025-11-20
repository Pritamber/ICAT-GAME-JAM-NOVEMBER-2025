using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    //<<<<<--------------------PRIVATE VARIABLES------------------------>>>>>
    private Button button;
    private bool HoldingDownMouse;
    private bool ClickedButton;
    private Camera cam;
    private Image ButtonImage;
    private OnScreenButton onscreenbutton;
    private Vector2 tempmousePos;
    //<<<<<--------------------PUBLIC VARIABLES----------------------->>>>>
    public GameObject ButtonGameobjectinWorld;
    public TextMeshProUGUI ButtonText;
    public float DragDistance = 25;
    private void Awake()
    {
        button = GetComponent<Button>();
        cam = Camera.main;
        ButtonImage =GetComponent<Image>();
        onscreenbutton = GetComponent<OnScreenButton>();
    }

    public void DragObject()
    {
        ClickedButton = true;
        tempmousePos = Mouse.current.position.ReadValue();
    }

    public void EnableGameobject()
    {
        ButtonGameobjectinWorld.SetActive(true);
        HoldingDownMouse = true;
        ButtonImage.enabled = false;
        ButtonText.enabled = false;
        onscreenbutton.enabled = false;
    }

    private void Update()
    {
        if (HoldingDownMouse)
        {
            Vector3 mousepos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousepos.z = 0;
            ButtonGameobjectinWorld.transform.position = mousepos;
        }

        if (ClickedButton)
        {
            if(Vector2.Distance(tempmousePos, Mouse.current.position.ReadValue()) > DragDistance)
            {
                EnableGameobject();
            }
        }
    }

    public void ReleaseGameobject()
    {
        ClickedButton = false;
        HoldingDownMouse = false;
    }

    public void ReplayLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);   
    }
}
