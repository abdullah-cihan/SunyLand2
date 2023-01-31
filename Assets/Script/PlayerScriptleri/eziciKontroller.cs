using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class eziciKontroller : MonoBehaviour
{
    [SerializeField]
    GameObject yokOlmaEfekti;

    PlayerKontroller playerKontroller;

    private void Awake()
    {
        playerKontroller = Object.FindObjectOfType<PlayerKontroller>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("kurbaga"))
        {
            other.transform.parent.gameObject.SetActive(false);
            Instantiate(yokOlmaEfekti, transform.position, transform.rotation);
            playerKontroller.KurbagaÝkiZýpla();
        }
    }
}
