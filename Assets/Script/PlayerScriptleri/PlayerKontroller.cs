using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerKontroller : MonoBehaviour
{
    [SerializeField]
    float hareketHizi;

    [SerializeField]
    float ziplamaGucu;
    Rigidbody2D rb;
    public Transform zeminKoontrolNoktasi;
    public LayerMask zeminLayer;

    bool yerdeMi;
    bool ikiKezZiplayabilirMi;
    
    Animator anim;
    
    public float geriTepmeSuresi, geriTepmeGucu;
    float geriTepmeSayaci;
    bool yonSagmý;

    public float KurbagaÝkiKezZýplaGuc;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }
    private void Update()
    {
        if (geriTepmeSayaci<=0)
        {
            HareketEttir();
            ZiplaFNC();
            YonDegsistir();
        }
        else
        {
            if (yonSagmý)
            {
                rb.velocity = new Vector2(-geriTepmeGucu, rb.velocity.y);
            }
            else
            {
                rb.velocity = new Vector2(geriTepmeGucu, rb.velocity.y);
            }
            geriTepmeSayaci -= Time.deltaTime;
        }
        anim.SetFloat("hareketHizi", Mathf.Abs(rb.velocity.x));
        anim.SetBool("yerdemi", yerdeMi);
    }
    void HareketEttir()
    {
        float h = Input.GetAxis("Horizontal");
        float hiz = h * hareketHizi;
        rb.velocity = new Vector2(hiz, rb.velocity.y); 
    }
    void ZiplaFNC()
    {
        yerdeMi = Physics2D.OverlapCircle(zeminKoontrolNoktasi.position, 0.2f, zeminLayer);
        if (yerdeMi)
        {
            ikiKezZiplayabilirMi = true;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (yerdeMi)
            {
                rb.velocity = new Vector2(rb.velocity.x, ziplamaGucu);
                sesKontroller.instance.sesEfektiCikar(5);
            }
            else
            {
                if (ikiKezZiplayabilirMi)
                {
                    rb.velocity = new Vector2(rb.velocity.x, ziplamaGucu);
                    ikiKezZiplayabilirMi = false;
                    sesKontroller.instance.sesEfektiCikar(5);
                } 
            }
        }
    }
    public void KurbagaÝkiZýpla()
    {
        rb.velocity = new Vector2(rb.velocity.x, KurbagaÝkiKezZýplaGuc);
    }
    void YonDegsistir()
    {
        Vector2 geciciScale = transform.localScale;
        if (rb.velocity.x>0)
        {
            yonSagmý = true;
            geciciScale.x = 1f;
        }
        else if (rb.velocity.x<0)
        {
            yonSagmý = false;
            geciciScale.x = -1f;
        }
        transform.localScale = geciciScale;
    }
    public void geriTepmeFNC()
    {
        geriTepmeSayaci = geriTepmeSuresi;
        rb.velocity = new Vector2(0, rb.velocity.y);
        anim.SetTrigger("Hasar");
    }
}
