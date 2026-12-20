using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FishGrowth : MonoBehaviour
{
    
    private IEnumerator coroutine;

    public Fish fish;

    public static float ADOLESCENT_TIME = 40f;
    public static float ADULT_TIME = 70f;

    private bool waitActive = false;
    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();

        IEnumerator coroutine = WaitAdolescent();
        StartCoroutine(coroutine);

        IEnumerator coroutine2 = WaitAdult();
        StartCoroutine(coroutine2);
    }
    void Update()
    {
        if(audioSource.isPlaying)
        {
            fish.IsFreeToMove(false);
            if(!waitActive)
            {
                IEnumerator coroutine = Wait(1f);
                StartCoroutine(coroutine);
                fish.CycleSprites();
            }

        }
        else
        {
            fish.IsFreeToMove(true);
        }
    }

    IEnumerator WaitAdolescent(){
        waitActive = true;
        yield return new WaitForSeconds (FishGrowth.ADOLESCENT_TIME);
        waitActive = false;
        fish.BeAdolescent();
        PlayEvolve();
    }

        IEnumerator WaitAdult(){
        waitActive = true;
        yield return new WaitForSeconds (FishGrowth.ADULT_TIME);
        waitActive = false;
        fish.BeAdult();
        audioSource.Play();
        PlayEvolve();
    }

    void PlayEvolve()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.Play();
    }

    public IEnumerator Wait(float durationSec){
        waitActive = true;
        yield return new WaitForSeconds (durationSec);
        waitActive = false;
    }
}
