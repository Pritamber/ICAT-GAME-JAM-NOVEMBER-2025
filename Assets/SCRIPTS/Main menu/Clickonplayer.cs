using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Clickonplayer : MonoBehaviour
{
    bool foundcharacter;
    [SerializeField] private Light2D globallight;
    [SerializeField] private float Intensityincreaserate = 0.5f;
    float intensity = 0f;
    private void OnMouseDown()
    {
        foundcharacter = true;
        GameOpen.FoundPlayer.Invoke();
    }

    private void Update()
    {
        if (foundcharacter)
        {
            intensity += Time.deltaTime * Intensityincreaserate;
            intensity = Mathf.Clamp01(intensity);

            globallight.intensity = intensity;
        }
    }
}
