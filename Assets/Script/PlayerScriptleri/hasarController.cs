using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class hasarController : MonoBehaviour
{
    PlayerHealController PlayerHealController;
  
    private void Awake()
    {
        PlayerHealController = Object.FindObjectOfType<PlayerHealController>();
        
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag=="Player")
        {
            PlayerHealController.hasarAl();
            
            
        }
    }
}
