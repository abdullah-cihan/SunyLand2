using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sesKontroller : MonoBehaviour
{
    public static sesKontroller instance;
    public AudioSource[] sesEfektleri;
    private void Awake()
    {
        instance = this;
    }
    public void sesEfektiCikar(int hangiSes)
    {
        sesEfektleri[hangiSes].Stop();
        sesEfektleri[hangiSes].Play();
    }
}
