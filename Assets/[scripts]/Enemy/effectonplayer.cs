using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonsterAreaEffect : MonoBehaviour
{
    public GameObject playerCamera;
    public GameObject effect;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            effect.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            effect.SetActive(false);
        }
    }
}
