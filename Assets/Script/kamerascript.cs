using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kamerascript : MonoBehaviour
{
    [SerializeField]
    Transform hedefTransform;
    [SerializeField]
    float minY, MaxY;

    Vector2 sonPos;
    [SerializeField]
    Transform altZemin, ortaZemin;

    private void Start()
    {
        sonPos = transform.position;
    }
    private void Update()
    {
        kamerayiSinirla();
        zeminleriHareketEttir();
    }
    public void kamerayiSinirla()
    {
        transform.position = new Vector3(hedefTransform.position.x,
        Mathf.Clamp(hedefTransform.position.y, minY, MaxY), transform.position.z);
    }

    public void zeminleriHareketEttir()
    {
        Vector2 aradakiMiktar = new Vector2(transform.position.x-sonPos.x,transform.position.y-sonPos.y);
        altZemin.position += new Vector3(aradakiMiktar.x, aradakiMiktar.y,0f);
        ortaZemin.position += new Vector3(aradakiMiktar.x, aradakiMiktar.y,0f)*0.5f;
        sonPos = transform.position;
        

    }
}
