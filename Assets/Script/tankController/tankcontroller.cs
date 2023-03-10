using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tankcontroller : MonoBehaviour
{
    public enum tankDurumlari{atesEtme,darbeAlma,hareketEtme,tankSonaErdi};
    public tankDurumlari gecerliDurum;

    [SerializeField]
    Transform tankObje;
    public Animator anim;

    [Header("Hareket")]
    public float hareketHizi;
    public Transform solHedef, sagHedef;
    bool yonsagMi;
    public GameObject mayinObje;
    public Transform mayinMerkezNoktasi;
    public float mayinBirakmaSuresi;
    float mayinBirakmaSayaci;

    [Header("AteþEtme")]
    public GameObject mermi;
    public Transform mermiMerkezi;
    public float mermiAtmaSuresi;
    float mermiAtmaSayaci;

    [Header("Darbe")]
    public float darbeSuresi;
    float darbeSayaci;

    [Header("Can Durumu")]
    public int canDurumu = 5;
    public GameObject tankPatlamaEfekti;
    bool yenildiMi;
    public float mermiSuresiArtir, mayinBirakmaSuresiArtir;

    public GameObject tankEziciKutu;
 
    private void Start()
    {
        gecerliDurum = tankDurumlari.atesEtme;
    }

    private void Update()
    {
        switch (gecerliDurum)
        {
            case tankDurumlari.atesEtme:
                //ateþ edildiðinde olacak durumlar
                mermiAtmaSayaci -= Time.deltaTime;
                if (mermiAtmaSayaci<=0)
                {
                    mermiAtmaSayaci = mermiAtmaSuresi;
                    var yeniMermi=Instantiate(mermi, mermiMerkezi.position, mermiMerkezi.rotation);
                    yeniMermi.transform.localScale = tankObje.localScale;
                }
                break;
            case tankDurumlari.darbeAlma:
                //tank darbe aldýðýnda olacak durumlar.
                if (darbeSayaci>0)
                {
                    darbeSayaci -= Time.deltaTime;
                    if (darbeSayaci<=0)
                    {
                        gecerliDurum = tankDurumlari.hareketEtme;
                        mayinBirakmaSayaci = 0;
                        if (yenildiMi)
                        {
                            tankObje.gameObject.SetActive(false);
                            Instantiate(tankPatlamaEfekti, transform.position, transform.rotation);
                            gecerliDurum = tankDurumlari.tankSonaErdi;
                        }
                    }
                }
                break;
            case tankDurumlari.hareketEtme:
                //tank herket ettiðinde oluþacak durumlar.
                if (yonsagMi)
                {
                    tankObje.position += new Vector3(hareketHizi * Time.deltaTime,0f,0f);
                    if (tankObje.position.x>sagHedef.position.x)
                    {
                        tankObje.localScale = new Vector3(1, 1, 1);
                        yonsagMi = false;
                        gecerliDurum = tankDurumlari.atesEtme;
                        mermiAtmaSayaci = mermiAtmaSuresi;
                        anim.SetTrigger("hareketiDurdur");
                        HareketiDurdurFNC();
                    }
                }
                else
                {
                    tankObje.position -= new Vector3(hareketHizi * Time.deltaTime, 0f, 0f);
                    if (tankObje.position.x < solHedef.position.x)
                    {
                        tankObje.localScale = new Vector3(-1, 1, 1);
                        yonsagMi = true;
                        HareketiDurdurFNC();
                    }
                }
                mayinBirakmaSayaci -= Time.deltaTime;
                if (mayinBirakmaSayaci<=0)
                {
                    mayinBirakmaSayaci = mayinBirakmaSuresi;
                    Instantiate(mayinObje,mayinMerkezNoktasi.position,mayinMerkezNoktasi.rotation);
                }
                break;
            default:
                break;
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            DarbeALFNC();
        }
    }
    public void DarbeALFNC()
    {
        
        gecerliDurum = tankDurumlari.darbeAlma;
        darbeSayaci = darbeSuresi;
        anim.SetTrigger("vur");

        mayinController[] mayinlar = FindObjectsOfType<mayinController>();
        if (mayinlar.Length>0)
        {
            foreach (mayinController bulunanMayin in mayinlar)
            {
                bulunanMayin.patlamaFnc();
            }
        }
        canDurumu--;
        if (canDurumu<=0)
        {
            yenildiMi = true;
        }
        else
        {
            mermiAtmaSuresi /= mermiSuresiArtir;
            mayinBirakmaSuresi /= mayinBirakmaSuresiArtir;

        }
    }
   void HareketiDurdurFNC()
    {
        tankEziciKutu.SetActive(true);
        gecerliDurum = tankDurumlari.atesEtme;
        mermiAtmaSayaci = mermiAtmaSuresi;
        anim.SetTrigger("hareketiDurdur");
    }
}
