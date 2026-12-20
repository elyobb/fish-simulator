using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    private bool isAlive = true;
    private bool upsideDown = false;

    bool waitActive = false; //so wait function wouldn't be called many times per frame
    public float speed = 10f;

    public Transform target;
    private float leftX;
    private float rightX;
    private float topY;
    private float bottomY;
    private float frontZ;
    private float backZ;
    private bool headingRight;
    private SpriteRenderer spriteRenderer;

    private Sprite spriteLeft;
    private Sprite spriteRight;

    public GameHandler gameHandler;
    public Food food;


    private Sprite newLeft, newRight, oldLeft, oldRight;

    private bool isAdolescent, isAdult;

    public bool isFreeToMove = true;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteLeft = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm1Left");
        spriteRight = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm1Right");

        leftX = GameObject.Find("Left").transform.position.x;
        rightX = GameObject.Find("Right").transform.position.x;
        topY = GameObject.Find("Top").transform.position.y;
        bottomY = GameObject.Find("Sand").transform.position.y;
        frontZ = GameObject.Find("Front").transform.position.z;
        backZ = GameObject.Find("Back").transform.position.z;
        PickDestination();
        oldLeft = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm1Left");
        oldRight = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm1Right");
    }

    private Vector3 destination;
    [SerializeField, Min(1f)] private float feedingSpeed = 250f;

    void Update()
    {
        if (!isAlive)
        {
            if (!upsideDown)
            {
                spriteRenderer.flipY = true;
                upsideDown = true;
                StartCoroutine(Wait(1f));
            }
            else if (!waitActive)
            {
                var surface = transform.position;
                surface.y = topY;
                transform.position = Vector3.MoveTowards(transform.position, surface, 10f * Time.deltaTime);
            }
            return;
        }

        if (!isFreeToMove || waitActive) return;
        bool feeding = food && food.IsServed && target == food.transform;
        if (feeding) destination = target.position;
        float rate = feeding ? feedingSpeed : speed;
        transform.position = Vector3.MoveTowards(transform.position, destination, rate * Time.deltaTime);
        if (transform.position != destination) return;

        if (feeding)
        {
            food.ClearServing();
            gameHandler.AddFood();
        }
        PickDestination();
        StartCoroutine(Wait(Random.Range(0f, 4f)));
    }

    void PickDestination()
    {
        target = null;
        destination = new Vector3(Random.Range(GetLimit(leftX), GetLimit(rightX)),
            Random.Range(GetLimit(bottomY), GetLimit(topY)), Random.Range(GetLimit(frontZ), GetLimit(backZ)));
        CalcDirection(destination);
    }

    void CalcDirection(Vector3 point)
    {

        headingRight = (point.x > transform.position.x);

        if(headingRight)
        {
            spriteRenderer.sprite = spriteRight;
        }
        else
        {
            spriteRenderer.sprite = spriteLeft;
        }
        speed = GetNewSpeed();


    }

    public void SetIsAlive(bool isAlive)
    {
        if (this.isAlive && !isAlive)
        {
            StopAllCoroutines();
            waitActive = false;
            if (food && food.IsServed) food.ClearServing();
            target = null;
        }
        this.isAlive = isAlive;
    }

    public bool IsAlive()
    {
        return isAlive;
    }

    float GetNewSpeed()
    {
        return Random.Range(10, 20);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    public float GetSpeed()
    {
        return speed;
    }

    public void IsFreeToMove(bool isFreeToMove)
    {
        this.isFreeToMove = isFreeToMove;
    }

    public void SetFishFoodTarget(Transform serving)
    {
        StopAllCoroutines(); // Cancel any idle pause.
        waitActive = false;
        target = serving;
        food = serving.GetComponent<Food>();
        CalcDirection(serving.position);
    }

    float GetLimit(float boundary)
    {
        return (float)(boundary * 0.9);
    }

    public IEnumerator Wait(float durationSec){
        waitActive = true;
        yield return new WaitForSeconds (durationSec);
        waitActive = false;
    }

    public void CycleSprites()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if(spriteRenderer.sprite == oldLeft || spriteRenderer.sprite == oldRight)
        {
            if(headingRight)
            {
                spriteRenderer.sprite = newRight;
            }
            else
            {
                spriteRenderer.sprite = newLeft;
            }
        }
        else
        {
            if(headingRight)
            {
                spriteRenderer.sprite = oldRight;
            }
            else
            {
                spriteRenderer.sprite = oldLeft;
            }
        }

    }
    public void BeAdolescent()
    {
        this.newLeft = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm2Left");
        this.newRight = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm2Right");
        spriteRight = newRight;
        spriteLeft = newLeft;
        isAdolescent = true;
    }
    public void BeAdult()
    {

        this.newLeft = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm3Left");
        this.newRight = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm3Right");
        this.oldLeft = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm2Left");
        this.oldRight = Resources.Load<Sprite>("Sprites/Fish/StarterFish/fishForm2Right");
        spriteRight = newRight;
        spriteLeft = newLeft;
        isAdult = true;
    }
}
