using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audio : MonoBehaviour
{
    public AudioSource audioSource;

    public Fish fish;

    // Start is called before the first frame update
    void Start()
    {
        // play baby music
        //Invoke("PlaySound", FishGrowth.ADOLESCENT_TIME);
            // playy adolescent music 
        //audioSource.PlayDelayed(FishGrowth.ADULT_TIME);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PlaySound()
    {
        audioSource.Play();
    }
}
