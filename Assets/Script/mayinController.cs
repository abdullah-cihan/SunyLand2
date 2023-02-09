using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mayinController : MonoBehaviour
{
    public GameObject mayinEfekt;
    PlayerHealController playerHealController;

    private void Awake()
    {
        playerHealController = Object.FindObjectOfType<PlayerHealController>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Destroy(this.gameObject);
            
            Instantiate (mayinEfekt, transform.position, transform.rotation);
            playerHealController.hasarAl();
        }
    }
}
