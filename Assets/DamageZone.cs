using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageZone : MonoBehaviour
{
    private Laser laser;
    private Player player;
    public float minDmg, maxDmg;
    public bool canDmg = true;
    public bool playerTouching = false;

    void Start()
    {
        laser = GetComponentInParent<Laser>();
        player = FindFirstObjectByType<Player>();
    }

    void Update()
    {
        if (playerTouching && laser.GetLaserState() == Laser.LaserState.On && canDmg)
        {
            canDmg = false;
            player.health -= Random.Range(minDmg, maxDmg);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "PlayerHitbox")
        {
            playerTouching = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "PlayerHitbox")
        {
            playerTouching = false;
        }
    }
}
