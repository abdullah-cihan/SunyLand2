using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIContoller : MonoBehaviour
{
    levelManager levelManager;
    [SerializeField]
    Image kalp1_Img, kalp2_Img, kalp3_Img;

    [SerializeField]
    Sprite doluKalp, BosKalp,yarimKalp;
    [SerializeField]
    TMP_Text mucevherTxt;

    PlayerHealController PlayerHealController;
    private void Awake()
    {
        PlayerHealController = Object.FindObjectOfType<PlayerHealController>();
        levelManager = Object.FindObjectOfType<levelManager>();
    }
   
    public void saglýkDurumunuGuncelle()
    {
        switch(PlayerHealController.gecerliSaglýk)
        {
            case 6:
                    kalp1_Img.sprite = doluKalp;
                    kalp2_Img.sprite = doluKalp;
                    kalp3_Img.sprite = doluKalp;
                break;
            case 5:
                kalp1_Img.sprite = doluKalp;
                kalp2_Img.sprite = doluKalp;
                kalp3_Img.sprite = yarimKalp;
                break;
            case 4:
                kalp1_Img.sprite = doluKalp;
                kalp2_Img.sprite = doluKalp;
                kalp3_Img.sprite = BosKalp;
                break;
            case 3:
                    kalp1_Img.sprite = doluKalp;
                    kalp2_Img.sprite = yarimKalp;
                    kalp3_Img.sprite = BosKalp;
                break;
            case 2:
                kalp1_Img.sprite = doluKalp;
                kalp2_Img.sprite = BosKalp;
                kalp3_Img.sprite = BosKalp;
                break;
            case 1:
                kalp1_Img.sprite = yarimKalp;
                kalp2_Img.sprite = BosKalp;
                kalp3_Img.sprite = BosKalp;
                break;
            case 0:
                kalp1_Img.sprite = BosKalp;
                kalp2_Img.sprite = BosKalp;
                kalp3_Img.sprite = BosKalp;
                break;

        }
    }
    public void MucevherGuncelleFNC()
    {
        mucevherTxt.text = levelManager.toplananMucevherSayisi.ToString();
    }
    

}
