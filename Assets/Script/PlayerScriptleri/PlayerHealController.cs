using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealController : MonoBehaviour
{
    public int gecerliSaglýk, maxSaglýk;
    UIContoller UIContoller;
    public float yenilmezlikSuresi = 3;
    public float yenilmezlikSayaci;
    SpriteRenderer sr;

    PlayerKontroller playerKontroller;
    [SerializeField]
    GameObject yokolmaEfekti;
 
    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        UIContoller = Object.FindObjectOfType<UIContoller>();
        playerKontroller = Object.FindObjectOfType<PlayerKontroller>();
    }
    private void Start()
    {
        gecerliSaglýk = maxSaglýk;
    }
    private void Update()
    {
        yenilmezlikSayaci -= Time.deltaTime;
        if (yenilmezlikSayaci<=0)
        {
            sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, 1.5f);
        }
    }
    public void hasarAl()
    {
        if (yenilmezlikSayaci <= 0)
        {
            gecerliSaglýk--;
            yenilmezlikSayaci--;
            if (gecerliSaglýk <= 0)
            {
                gecerliSaglýk = 0;
                Instantiate(yokolmaEfekti, transform.position, transform.rotation);
                gameObject.SetActive(false);
                sesKontroller.instance.sesEfektiCikar(3);
            }
            else
            {
                yenilmezlikSayaci = yenilmezlikSuresi;
                sr.color = new Color(sr.color.r, sr.color.g,sr.color.b,0.5f);
                playerKontroller.geriTepmeFNC();
                sesKontroller.instance.sesEfektiCikar(4);
            }
            UIContoller.saglýkDurumunuGuncelle();

        }

    }

    public void canArtýrFNC()
    {
        gecerliSaglýk++; 
        if (gecerliSaglýk>=maxSaglýk)
        {
            gecerliSaglýk = maxSaglýk;
            
        }
        UIContoller.saglýkDurumunuGuncelle();
    }


}