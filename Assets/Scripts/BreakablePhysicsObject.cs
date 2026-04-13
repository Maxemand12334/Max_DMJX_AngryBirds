using System;
using UnityEngine;

public class BreakablePhysicsObject : MonoBehaviour
{
    public float health = 15f;
    private float maxHealth;

    public GameObject explosionPrefab;

    public SpriteRenderer spriteRenderer;

    private Sprite activeSprite;
    public Sprite spriteFull;
    public Sprite spriteHalf;
    public Sprite spriteLow;
    
    public event Action Dead;

    private bool hasChanged = false;

    void Start(){
        activeSprite = spriteFull;
        maxHealth = health;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        float impactStrength = other.relativeVelocity.magnitude;
        RemoveHealth(impactStrength);

        if(health > maxHealth*0.50)
            activeSprite = spriteFull;
        else if (health > maxHealth*0.25){
            hasChanged = true;
            activeSprite = spriteHalf;
        }
        else if (health > maxHealth/0.20){
            hasChanged = true;
            activeSprite = spriteLow;
        }
        
        if(hasChanged){
            spriteRenderer.sprite = activeSprite;
            hasChanged = false;
        }

    }

    private void RemoveHealth(float impactStrength)
    {
        health -= impactStrength;
        if(health <= 0)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Dead?.Invoke();
            Destroy(gameObject);
        }
    }
}
