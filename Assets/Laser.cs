using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Laser : MonoBehaviour
{
    private LaserState laserState = LaserState.Off;
    private DamageZone damageZone;
    private LineRenderer line;
    public float offscreenExtent;
    public BoxCollider childBox;
    public Transform rot;
    private PolygonCollider2D poly;
    public float offTimeMin, offTimeMax; private float offTime, offTimer;
    public float chargeTimeMin, chargeTimeMax; private float chargeTime, chargeTimer;
    public float onTimeMin, onTimeMax; private float onTime, onTimer;
    public float chargeAlphaStart, chargeAlphaEnd;
    public Material laserChargeMat, laserActiveMat;
    public float offSpeed, offCut;
    public float colliderWidthAdjustment = -0.05f;
    public GameObject laserActivateParticle;
    public float particleBoundsWidthAdjustment;

    public enum LaserState
    {
        Off,
        Charging,
        On,
        TurningOff
    }

    public LaserState GetLaserState()
    {
        return laserState;
    }

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.enabled = false;
        poly = GetComponent<PolygonCollider2D>();
        line.useWorldSpace = false;
        offTime = Random.Range(offTimeMin, offTimeMax);
        damageZone = GetComponentInChildren<DamageZone>();
    }

    private int NewSide(int oldSide)
    {
        int newSide = Random.Range(1, 5);
        if (newSide != oldSide) return newSide; else return NewSide(oldSide);
    }

    private void GenerateLaser()
    {
        Vector2 minBounds = new Vector2(-Bound.Singleton.xBound, -Bound.Singleton.yBound);
        Vector2 maxBounds = new Vector2(Bound.Singleton.xBound, Bound.Singleton.yBound);

        Vector3 start, end = new Vector3(0, 0, 0);
        int first = Random.Range(1, 5);
        switch (first)
        {
            case 1:
                // Left
                start.x = minBounds.x - offscreenExtent;
                start.y = Random.Range(minBounds.y, maxBounds.y);
                break;

            case 2:
                // Right
                start.x = maxBounds.x + offscreenExtent;
                start.y = Random.Range(minBounds.y, maxBounds.y);
                break;

            case 3:
                //Bottom
                start.x = Random.Range(minBounds.x, maxBounds.x);
                start.y = minBounds.y - offscreenExtent;
                break;

            case 4:
                //Top
                start.x = Random.Range(minBounds.x, maxBounds.x);
                start.y = maxBounds.y + offscreenExtent;
                break;
            default:
                start.x = 0;
                start.y = 0;
                break;
        }
        start.z = 0f;

        switch (NewSide(first))
        {
            case 1:
                // Left
                end.x = minBounds.x - offscreenExtent;
                end.y = Random.Range(minBounds.y, maxBounds.y);
                break;

            case 2:
                // Right
                end.x = maxBounds.x + offscreenExtent;
                end.y = Random.Range(minBounds.y, maxBounds.y);
                break;

            case 3:
                //Bottom
                end.x = Random.Range(minBounds.x, maxBounds.x);
                end.y = minBounds.y - offscreenExtent;
                break;

            case 4:
                //Top
                end.x = Random.Range(minBounds.x, maxBounds.x);
                end.y = maxBounds.y + offscreenExtent;
                break;
            default:
                end.x = 0;
                end.y = 0;
                break;
        }
        end.z = 0f;

        rot.position = Vector2.Lerp(start, end, 0.5f);
        Vector2 dir = end - rot.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        rot.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        Vector2[] points = {
            start - (rot.transform.up * ((line.startWidth/2) + colliderWidthAdjustment)),
            start + (rot.transform.up * ((line.startWidth/2) + colliderWidthAdjustment)),
            end + (rot.transform.up * ((line.startWidth/2) + colliderWidthAdjustment)),
            end - (rot.transform.up * ((line.startWidth/2) + colliderWidthAdjustment))
        };

        poly.pathCount = 1;
        poly.SetPath(0, points);

        childBox.size = new Vector3(Vector2.Distance(start, end), line.startWidth, 1f);

        line.SetPositions(new Vector3[] { start, end });
    }

    void Update()
    {
        switch (laserState)
        {
            case LaserState.Off:
                offTimer += Time.deltaTime;
                if (offTimer >= offTime)
                {
                    laserState = LaserState.Charging;
                    GenerateLaser();
                    line.enabled = true;
                    line.material = laserChargeMat;
                    chargeTimer = 0f;
                    chargeTime = Random.Range(chargeTimeMin, chargeTimeMax);
                    Color color = laserChargeMat.color;
                    color.a = chargeAlphaStart;
                    laserChargeMat.color = color;
                }
                break;

            case LaserState.Charging:
                chargeTimer += Time.deltaTime;
                chargeTimer = Mathf.Clamp(chargeTimer, 0f, chargeTime);
                Color newColor = laserChargeMat.color;
                newColor.a = Mathf.Lerp(chargeAlphaStart, chargeAlphaEnd, chargeTimer / chargeTime);
                laserChargeMat.color = newColor;

                if (chargeTimer == chargeTime)
                {
                    damageZone.canDmg = true;
                    laserState = LaserState.On;
                    line.material = laserActiveMat;
                    onTimer = 0f;
                    onTime = Random.Range(onTimeMin, onTimeMax);

                    ParticleSystem sys = Instantiate(laserActivateParticle, childBox.gameObject.transform, false).GetComponent<ParticleSystem>();

                    ParticleSystem.ShapeModule box = sys.shape;

                    box.scale = new Vector3(childBox.size.x, childBox.size.y + particleBoundsWidthAdjustment, childBox.size.z);
                }
                break;


            case LaserState.On:
                onTimer += Time.deltaTime;

                if (onTimer >= onTime)
                {
                    laserState = LaserState.TurningOff;
                    offTimer = 0f;
                    offTime = Random.Range(offTimeMin, offTimeMax);
                    
                }
                break;
                
            case LaserState.TurningOff:
                Color off = line.material.color;
                off.a = Mathf.Lerp(off.a, 0f, offSpeed * Time.deltaTime);
                line.material.color = off;
                if (off.a < offCut)
                {
                    laserState = LaserState.Off;
                    line.enabled = false;
                    Color full = line.material.color;
                    full.a = 1f;
                    line.material.color = full;
                }

                break;
        }
    }
}
