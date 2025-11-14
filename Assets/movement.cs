using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class movement : MonoBehaviour
{
    public float speed;
    public float mouseControlsBoost;
    private bool mouseStun = false;
    private float mouseStunLength;
    private float mouseStunTimer;
    public float friction;
    private Rigidbody2D rb;
    private Vector2 input;
    public bool mouseControls;
    private bool overlap = false;
    private Vector2 xBounds, yBounds;
    public float boxAssistStrength;
    private Vector2 boxDir;
    public GameObject box;

    private void FindBounds()
    {
        xBounds.x = Camera.main.ScreenToWorldPoint(new Vector2(0, Camera.main.pixelHeight / 2)).x + (transform.lossyScale.x / 2);
        xBounds.y = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth, Camera.main.pixelHeight / 2)).x - (transform.lossyScale.x / 2);
        yBounds.x = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth / 2, 0)).y + (transform.lossyScale.y / 2);
        yBounds.y = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth / 2, Camera.main.pixelHeight)).y - (transform.lossyScale.y / 2);
    }

    private void EnforceBounds()
    {
        transform.position = new Vector2(Mathf.Clamp(transform.position.x, xBounds.x, xBounds.y), Mathf.Clamp(transform.position.y, yBounds.x, yBounds.y));
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        FindBounds();
    }

    public void Stun(float length)
    {
        mouseStun = true;
        mouseStunLength = length;
        mouseStunTimer = 0f;
    }

    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        boxDir = box.transform.position - transform.position;
        boxDir.Normalize();

        if (mouseStun)
        {
            mouseStunTimer += Time.deltaTime;
            if (mouseStunTimer >= mouseStunLength) mouseStun = false;
        }

        EnforceBounds();
    }

    void FixedUpdate()
    {
        if (!mouseControls)
        {
            rb.velocity += speed * input;
            rb.velocity += boxDir * boxAssistStrength;
        }

        else if (!mouseStun)
        {
            transform.position = Vector2.MoveTowards(transform.position, Camera.main.ScreenToWorldPoint(Input.mousePosition), speed * mouseControlsBoost * Time.deltaTime);
        }

        rb.velocity *= 1 - friction;
    }
}
