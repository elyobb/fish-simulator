using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CodeMonkey.Utils;

public class GameHandler : MonoBehaviour
{
    private float healthLevel;
    private float socialLevel;
    public HealthBar healthBar; 
    public SocialBar socialBar;
    [SerializeField] private Fish fish;

private bool isAdolescent = false;
private bool isAdult = false;
    public Food food;

    private static float HEALTH_INCREMENT = .25f;
    private static float HEALTH_DECREMENT = .01f;
    private static float HEALTH_DECREMENT_RATE = 1f;
    private static float SOCIAL_INCREMENT = .25f;
    private static float SOCIAL_DECREMENT = .01f;
    private static float SOCIAL_DECREMENT_RATE =.8f;

    void Start()
    {
        healthLevel = socialLevel = 1;
        FunctionPeriodic.Create(() => {
            if(healthLevel > 0)
            {
                healthLevel -= HEALTH_DECREMENT;
                healthBar.SetSize(healthLevel);
            }

        }, HEALTH_DECREMENT_RATE);
        FunctionPeriodic.Create(() => {
            if(socialLevel > 0)
            {
                socialLevel -= SOCIAL_DECREMENT;
                socialBar.SetSize(socialLevel);
            }

        }, SOCIAL_DECREMENT_RATE);
    }

    void Update()
    {
        if (healthLevel <= 0 || socialLevel <= 0)
        {
            fish.SetIsAlive(false);
            KillBars();
        }   
    }

    public void AddSocial()
    {
        if(fish.IsAlive())
        {
            socialLevel = (socialLevel + SOCIAL_INCREMENT > 1f) ? 1f : socialLevel + SOCIAL_INCREMENT; 
            socialBar.SetSize(socialLevel);
        }
    }

    public void AddFood()
    {
        if(fish.IsAlive())
        {
            healthLevel = (healthLevel + HEALTH_INCREMENT > 1f) ? 1f : healthLevel + HEALTH_INCREMENT; 
            healthBar.SetSize(healthLevel);            
        }
    }

    private void KillBars()
    {
        healthBar.SetSize(0f);
        socialBar.SetSize(0f);
    }

    public void PlaceFood()
    {
        food.SpawnFood();
    }
}
