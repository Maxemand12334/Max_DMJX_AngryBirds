using System.Data.Common;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class UndergroundTrigger : MonoBehaviour
{
    bool cinemaActive = false;
    public GameObject cinema;
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<Bird>() && !cinemaActive)
        {
            Debug.Log("triggered cinema");
            gameObject.SetActive(false);

            Instantiate(cinema, new Vector2(0.0604F, 0.7423F), Quaternion.identity);
            cinemaActive = true;
        }
    }
}
