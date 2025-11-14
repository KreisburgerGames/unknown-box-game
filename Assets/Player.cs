using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public Image healthBar;
    public float health;
    public float maxHealth;
    public float healthBarSnappiness;
    private bool isInBox = true;
    public float minOutsideDmg, maxOutsideDmg;
    public float minInsideHeal, maxInsideHeal;
    public float tickDmgLength, tickHealLength;
    private float tickDmgTimer, tickHealTimer;

    void Start()
    {

    }

    void Update()
    {
        if (!isInBox)
        {
            tickDmgTimer += Time.deltaTime;
            tickHealTimer = 0f;

            if (tickDmgTimer >= tickDmgLength)
            {
                tickDmgTimer = 0f;
                health -= Random.Range(minOutsideDmg, maxOutsideDmg);
            }
        }
        else
        {
            tickHealTimer += Time.deltaTime;
            tickDmgTimer = 0f;

            if (tickHealTimer >= tickHealLength)
            {
                tickHealTimer = 0f;
                health += Random.Range(minInsideHeal, maxInsideHeal);
            }
        }

        health = Mathf.Clamp(health, 0f, maxHealth);
        healthBar.fillAmount = Mathf.Lerp(healthBar.fillAmount, health / maxHealth, healthBarSnappiness * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Zone")
        {
            isInBox = true;
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Zone")
        {
            isInBox = false;
        }
    }
}
