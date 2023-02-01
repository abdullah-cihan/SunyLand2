using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tankcontroller : MonoBehaviour
{
    public enum tankDurumlari{atesEtme,darbeAlma,hareketEtme};
    public tankDurumlari gecerliDurum;

    [SerializeField]
    Transform tankObje;
    public Animator anim;

    [Header("Hareket")]
    public float hareketHizi;
    public Transform solHedef, sagHedef;
    bool sagMi;

    [Header("AteþEtme")]
    public GameObject mermi;
    public Transform mermiMerkezi;
    public float mermiAtmaSuresi;
    float mermiAtmaSayaci;

    [Header("Darbe")]
    public float darbeSuresi;
    float darbeSayaci;

    private void Start()
    {
        gecerliDurum = tankDurumlari.atesEtme;
    }

    private void Update()
    {
        switch (gecerliDurum)
        {
            case tankDurumlari.atesEtme:

                break;
            case tankDurumlari.darbeAlma:
                break;
            case tankDurumlari.hareketEtme:
                break;
            default:
                break;
        }
    }
}
