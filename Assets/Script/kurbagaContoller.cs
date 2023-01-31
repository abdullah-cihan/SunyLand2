using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class kurbagaContoller : MonoBehaviour
{
    public float hareketHizi;
    public Transform sagHedef, solHedef;
    Rigidbody2D rb;
    public float hareketSuresi, beklemeSuresi;
    float hareketSayaci, beklemeSayaci;
    bool sagTarafta;
    [SerializeField]
    SpriteRenderer sr;
    Animator anim;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        solHedef.parent = null;
        sagHedef.parent = null;
        sagTarafta = true;
        hareketSayaci = hareketSuresi;
    }
    private void Update()
    {
        if (hareketSayaci > 0)
        {
            hareketSayaci -= Time.deltaTime;
            if (sagTarafta)
            {
                sr.flipX = true;
                rb.velocity = new Vector2(hareketHizi, rb.velocity.y);
                if (transform.position.x > sagHedef.position.x)
                {
                    sagTarafta = false;
                }
            }
            else
            {
                rb.velocity = new Vector2(-hareketHizi, rb.velocity.y);
                sr.flipX = false;
                if (transform.position.x < solHedef.position.x)
                {
                    sagTarafta = true;
                }
            }

            if (hareketSayaci <= 0)
            {
                beklemeSayaci = beklemeSuresi;
            }
            anim.SetBool("hareketEdiyor", true);
        }
        else if (beklemeSayaci > 0)
        {
            beklemeSayaci -= Time.deltaTime;
            rb.velocity = new Vector2(0, rb.velocity.y);
            if (beklemeSayaci <= 0)
            {
                hareketSayaci = hareketSuresi;
            }
            anim.SetBool("hareketEdiyor", false);
        }
        }
    }