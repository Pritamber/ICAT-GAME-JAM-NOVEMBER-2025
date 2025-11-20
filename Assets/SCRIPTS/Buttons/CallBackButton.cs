using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

public class CallBackButton : MonoBehaviour
{
    private Camera cam;
    private bool holdingbutton;
    private Vector3 mousepos;
    //<<<<<------------------------SERIALIZED VARIABLES------------------------>>>
    [SerializeField]
    private Image ButtonImage;
    [SerializeField]
    private TextMeshProUGUI ButtonText;
    [SerializeField]
    private OnScreenButton onscreenbutton;
    private void Awake()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        mousepos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mousepos.z = 0;
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Ray mouseray = cam.ScreenPointToRay(mousepos);
            RaycastHit2D buttonhit = Physics2D.Raycast(mousepos, Vector2.zero);
            if (buttonhit.collider == null) return;
            if (buttonhit.collider.gameObject == this.gameObject) 
            {
                ButtonImage.enabled = true;
                ButtonText.enabled = true;
                onscreenbutton.enabled = true;
                gameObject.SetActive(false);
            }
        }
        else if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray mouseray = cam.ScreenPointToRay(mousepos);
            RaycastHit2D buttonhit = Physics2D.Raycast(mousepos, Vector2.zero);
            if (buttonhit.collider == null) return;
            if (buttonhit.collider.gameObject == this.gameObject)
            {
                holdingbutton = true;
            }
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            holdingbutton = false;
        }

        if (holdingbutton)
        {
            transform.position = mousepos;  
        }

        
    }

   
}
