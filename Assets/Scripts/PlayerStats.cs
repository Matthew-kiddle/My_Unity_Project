using UnityEngine;
using System.Collections;

public class PlayerStats : MonoBehaviour
{

    public float playerReach = 1.0f;
    private float hittingSpeed = 0.1f;//reset to 1.0
    
    private int strength = 1;
    public bool cooldown = false;
    public GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool CheckReach(Collider2D objectCollider)
    {
        ColliderDistance2D edgeDistance = player.GetComponent<Collider2D>().Distance(objectCollider);
        if (edgeDistance.distance < playerReach)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public int getStrength()
    {
        return strength;
    }

public IEnumerator Cooldown()
{
    cooldown = true;
    yield return new WaitForSeconds(hittingSpeed);  // pause here
    cooldown = false;
}

}
