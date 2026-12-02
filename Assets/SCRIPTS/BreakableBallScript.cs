using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class BreakableBallScript : MonoBehaviour
{
    private int framesBeforeDestruction = 40;
    
    [Header("Refs")]
    public SpriteRenderer sprRenderer;
    public ParticleSystem particles;

    [Header("Ball Durability")]
    [Tooltip("Times hit")]
    [SerializeField] int timesHitCounter = 0;
    [SerializeField] int currentHitState = -1;
    private GameObject ball;
    private Vector3 lastFrameBallPosition;
    private int stuckBallFrames = 0;
    
    // [Tooltip("Last HitState is always dead hit state, and doesnt need a Sprite.")]
    public List<HitState> hitStates = new();

    void Awake()
    {
        // callback for destroy on the final hitstate's onEnterHitState
        if (hitStates.Count <= 0) return;
        hitStates[^1].onEnterHitState ??= () => StartCoroutine(destroyPeg()); //Destroy(gameObject);
    }

    void Start()
    {
        // set hitstate to -1 to indicate we have not reached a valid hitstate yet
        currentHitState = -1;
    }

    void FixedUpdate()
    {
        // above all, ONLY IF THERE IS A BALL ATTACHED...
        if(ball != null)
        {
            // 1. is ball in the same position as last frame? if yes, increment, if no reset
            if (ball.transform.position == lastFrameBallPosition)
            {
                stuckBallFrames++;
            }
            else
            {
                stuckBallFrames = 0;
            }

            // 2. is the increment over threshold? destroy this peg if so
            if (stuckBallFrames >= framesBeforeDestruction)
            {
                Destroy(gameObject);
            }

            // 3. Record position of the ball this frame
            lastFrameBallPosition = ball.transform.position;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!other.gameObject.CompareTag("Ball") || other.gameObject == ball) return; //if the other game object is hit with an object with the ball tag
        
        ball = other.gameObject;
        timesHitCounter++; //add one to the times hit counter

        TryHitTransition(timesHitCounter);
    }

    public void TryHitTransition(int hitCount)
    {
        int nextHitState = currentHitState + 1;
        
        if (nextHitState >= hitStates.Count) return; // bounds check
        if (hitCount < hitStates[nextHitState].hitGreaterThan) return; // not reached hit state yet
        
        // play VFX 
        Instantiate(particles, transform.position, Quaternion.identity);
        // Debug.Log("hello i am trying to play");
        
        sprRenderer.sprite = hitStates[nextHitState].sprite;
        currentHitState = nextHitState; // increment state
        hitStates[currentHitState].onEnterHitState?.Invoke(); // callback
    }

    IEnumerator destroyPeg()
    {
        // Waits until ball is destroyed to destroy the peg
        yield return new WaitUntil(() => ball == null);
        Destroy(gameObject);
    }



    [Serializable]
    public class HitState
    {
        public int hitGreaterThan;
        public Sprite sprite;
        public Action onEnterHitState;
    }
    
    // onvalidate is called everytime anything in the editor is changed
    // this is here to ensure hit states are ascending in order from 0 -> end bound
    void OnValidate()
    {
        if (hitStates.Count == 0) return;
        int currentHitGreaterThan = hitStates[0].hitGreaterThan;
        for (int i = 1; i < hitStates.Count; i++)
        {
            if (hitStates[i].hitGreaterThan <= currentHitGreaterThan)
            {
                Debug.LogError("HitStates must be in ascending order!");
                return;
            }
            currentHitGreaterThan = hitStates[i].hitGreaterThan;
        }
    }
}
