using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class toplamaManager : MonoBehaviour
{
    levelManager levelManager;
    PlayerHealController playerHealController;
    UIContoller UIContoller;
    [SerializeField]
    bool mucevherMi,kirazMi;
    bool toplandýMi;
    [SerializeField]
    GameObject toplamaEfekti;
    
    private void Awake()
    {
        levelManager = Object.FindObjectOfType<levelManager>();
        UIContoller = Object.FindObjectOfType<UIContoller>();
        playerHealController = Object.FindObjectOfType<PlayerHealController>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !toplandýMi)
        {
            if (mucevherMi)
            {
            levelManager.toplananMucevherSayisi++;
            toplandýMi = true;
            Destroy(this.gameObject);
            UIContoller.MucevherGuncelleFNC();
            Instantiate(toplamaEfekti, transform.position, transform.rotation);
                sesKontroller.instance.sesEfektiCikar(2);
            }
            if (kirazMi)
            {
                if (playerHealController.gecerliSaglýk!=playerHealController.maxSaglýk)
                    {
                     toplandýMi = true;
                     Destroy(this.gameObject);
                     playerHealController.canArtýrFNC();
                    Instantiate(toplamaEfekti, transform.position, transform.rotation);
                    sesKontroller.instance.sesEfektiCikar(1);
                }
            }
        }
    }
}
