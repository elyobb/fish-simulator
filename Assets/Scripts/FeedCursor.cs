using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FeedCursor : MonoBehaviour
{
    private static float SPRITE_Y = 40;
    private static float SPTITE_Z = 0;
    private float waterTopY;
    private Vector3 mousePosition;
    private SpriteRenderer spriteRenderer;
    public Sprite feedSprite;

    private Camera cam;

    Ray ray;

    void Start()
    {
        waterTopY = GameObject.Find("Water Top").transform.position.y; 
        Debug.Log("water top" + waterTopY);
        spriteRenderer = GetComponent<SpriteRenderer>();
        feedSprite = Resources.Load<Sprite>("Sprites/forkAndKnife");
        spriteRenderer.sprite = feedSprite;
        spriteRenderer.enabled = false;
        //transform.position = new Vector3(Input.mousePosition.x, SPRITE_Y, SPTITE_Z);
        cam = Camera.main;

    }

    // Update is called once per frame
    void Update()
    {
    }

    public void ShowCursor(float xVal)
    {
        spriteRenderer.enabled = true;
        transform.position = new Vector3(0, SPRITE_Y, SPTITE_Z);
    }

    public void HideCursor()
    {
         spriteRenderer.enabled = false;       
    }


}

