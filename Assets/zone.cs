using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class zone : MonoBehaviour
{
    public float speed;
    public float boost;
    private float speedMultiplier;
    public Vector2 direction;
    public float maxDir = 2.00f;
    private Rigidbody2D rb;
    public float minTurnTime;
    public float maxTurnTime;
    public float turnSharpness;
    private float turnTimer;
    private float turnTime;
    private bool turningX, turningY;
    private Vector2 set;
    private float xGoal, yGoal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = new Vector2(UnityEngine.Random.Range(-maxDir, maxDir), UnityEngine.Random.Range(-maxDir, maxDir));
        rb.velocity = direction * speed;
        turnTime = UnityEngine.Random.Range(minTurnTime, maxTurnTime);
    }
    void Update()
    {
        turnTimer += Time.deltaTime;
        if (turnTimer >= turnTime)
        {
            turningX = false;
            turningY = false;
            turnTime = UnityEngine.Random.Range(minTurnTime, maxTurnTime);
            turnTimer = 0f;
            int choice = UnityEngine.Random.Range(1, 4);
            switch (choice)
            {
                case 1:
                    xGoal = UnityEngine.Random.Range(-maxDir, maxDir);
                    if (Mathf.Abs(xGoal) < maxDir * 0.2f) xGoal *= 3;
                    turningX = true;
                    break;
                case 2:
                    yGoal = UnityEngine.Random.Range(-maxDir, maxDir);
                    if (Mathf.Abs(yGoal) < maxDir * 0.2f) yGoal *= 3;
                    turningY = true;
                    break;
                case 3:
                    xGoal = UnityEngine.Random.Range(-maxDir, maxDir);
                    yGoal = UnityEngine.Random.Range(-maxDir, maxDir);
                    if (Mathf.Abs(xGoal) < maxDir * 0.2f) xGoal *= 3;
                    if (Mathf.Abs(yGoal) < maxDir * 0.2f) yGoal *= 3;
                    set = new Vector2(xGoal, yGoal);
                    turningX = true;
                    turningY = true;
                    break;
            }
        }
        if (turningX && turningY)
            {
                direction = Vector2.Lerp(direction, set, turnSharpness * maxDir * Time.deltaTime);
                bool xReady = MathF.Round(direction.x, 2) == set.x;
                bool yReady = MathF.Round(direction.y, 2) == set.y;
                if (xReady && yReady)
                {
                    direction.x = set.x; direction.y = set.y;
                    turningX = false; turningY = false;
                }
            }
            else if (turningX)
            {
                direction.x = Mathf.Lerp(direction.x, xGoal, turnSharpness * maxDir * Time.deltaTime);
                bool ready = MathF.Round(direction.y, 2) == xGoal;
                if (ready)
                {
                    direction.x = xGoal;
                    turningX = false;
                }
            }
            else if (turningY)
            {
                direction.y = Mathf.Lerp(direction.y, yGoal, turnSharpness * maxDir * Time.deltaTime);
                bool ready = MathF.Round(direction.y, 2) == yGoal;
                if (ready)
                {
                    direction.y = yGoal;
                    turningY = false;
                }
            }
    }

    void FixedUpdate()
    {
        float currentSpeed = Mathf.Abs(direction.x) + Mathf.Abs(direction.y);
        float missingSpeed = (maxDir * 2) - currentSpeed;

        speedMultiplier = (1 + (missingSpeed / (maxDir * 2))) * (boost/maxDir);
        rb.velocity = direction * speed * speedMultiplier;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "X Bound")
        {
            direction.x *= -1;
            turningX = false;
        }
        else if (collision.gameObject.tag == "Y Bound")
        {
            direction.y *= -1;
            turningY = false;
        }
    }
}
