using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class mermiContoller : MonoBehaviour
{
    public float mermiHizi;
    PlayerHealController playerHealController;
    private void Awake()
    {
        playerHealController = Object.FindObjectOfType<PlayerHealController>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(-mermiHizi*transform.localScale.x*Time.deltaTime, 0f, 0f);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerHealController.hasarAl();
        }
        Destroy(gameObject);
    }
}
