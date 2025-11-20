using UnityEngine;

public class waterfall : MonoBehaviour
{

    private ParticleSystem particles;
    private PlayerController player;
    private void Start()
    {
        particles = GetComponent<ParticleSystem>();
    }


    private void OnParticleCollision(GameObject other)
    {
        //Destroy
        if (other.CompareTag("Player"))
        {
            player = other.GetComponent<PlayerController>();

            if (player != null) 
            {
                player.ApplyDOT();
            }
        }
    }
}
