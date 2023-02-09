using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class tankEziciKonroller : MonoBehaviour
{
    PlayerKontroller playerkontroller;
    tankcontroller tankcontroller;
    private void Awake()
    {
        playerkontroller = Object.FindObjectOfType<PlayerKontroller>();
        tankcontroller = Object.FindObjectOfType<tankcontroller>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && playerkontroller.transform.position.y>transform.position.y)
        {
            tankcontroller.DarbeALFNC();
            playerkontroller.KurbagaÝkiZýpla();
            gameObject.SetActive(false);
        }
    }
}
