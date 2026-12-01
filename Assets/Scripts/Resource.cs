using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Microsoft.Unity.VisualStudio.Editor;
using Unity.VisualScripting;
using UnityEngine;

public class Resource : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;
    public GameObject resource;
    public GameObject player;
    private PlayerStats playerStats;
    public Inventory resourceScript;
    public int maxCollect;
    public int resourceNumber;
    public Sprite fullResource;
    public Sprite emptyResource;
    private int health;
    private float regrowthRate = 45f;
    private int strength;

    // Start is called before the first frame update
    void Start()
    {
        playerStats = player.GetComponent<PlayerStats>();
        InvokeRepeating("ResourceHealth",0,regrowthRate);//every x seconds the resource grows back 1
        health = maxCollect;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnMouseDown() {//when clicked --> cancel on mouseUp
        
        //distance = Vector3.Distance(playerPosition.position,transform.position);
        if (!playerStats.cooldown) {
            if (playerStats.CheckReach(resource.GetComponent<Collider2D>())) {//check if player is in reach
            var (collected,amount) = resourceScript.CheckCollected(resourceNumber);
                if (collected) {//if collected or can be collected
                    playerStats.StartCoroutine(playerStats.Cooldown());
                    if (health <= playerStats.getStrength()) {//if not enough resource
                        resourceScript.UpdateResource(resourceNumber,health);
                        health = 0;
                    } else {//otherwise more resource than strength
                        resourceScript.UpdateResource(resourceNumber,playerStats.getStrength());
                        health -= playerStats.getStrength();
                    }
                    if (health < (maxCollect/2)) {
                        //ChangeSprite(emptyTree);
                    }
                }
            }
        }
    }

    void ResourceHealth() {
        if (health < maxCollect) {
            health += 1;//increase resource health
            if (health > maxCollect/2) {//change sprite to empty resource
                //ChangeSprite(fullResource);
            }
        }
    }

    void ChangeSprite(Sprite sprite) {
        spriteRenderer.sprite = sprite;
    }

}