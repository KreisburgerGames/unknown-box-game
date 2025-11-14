using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bound : MonoBehaviour
{
    public Sides side;
    private float difference;
    public static Bound Singleton;
    public float xBound, yBound;
    public enum Sides
    {
        Top,
        Bottom,
        Left,
        Right
    }

    void Start()
    {
        if (Singleton == null) Singleton = this;
        switch (side)
        {
            case Sides.Top:
                transform.position = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth / 2, Camera.main.pixelHeight));
                Singleton.yBound = transform.position.y;
                difference = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth, 0)).x - Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
                transform.localScale = new Vector2(difference, 0.01f);
                break;

            case Sides.Bottom:
                transform.position = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth / 2, 0));
                difference = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth, 0)).x - Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).x;
                transform.localScale = new Vector2(difference, 0.01f);
                break;

            case Sides.Left:
                transform.position = Camera.main.ScreenToWorldPoint(new Vector2(0, Camera.main.pixelHeight / 2));
                difference = Camera.main.ScreenToWorldPoint(new Vector2(0, Camera.main.pixelHeight)).y - Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;
                transform.localScale = new Vector2(0.01f, difference);
                break;

            case Sides.Right:
                transform.position = Camera.main.ScreenToWorldPoint(new Vector2(Camera.main.pixelWidth, Camera.main.pixelHeight / 2));
                Singleton.xBound = transform.position.x;
                difference = Camera.main.ScreenToWorldPoint(new Vector2(0, Camera.main.pixelHeight)).y - Camera.main.ScreenToWorldPoint(new Vector2(0, 0)).y;
                transform.localScale = new Vector2(0.01f, difference);
                break;
        }
    }
}
