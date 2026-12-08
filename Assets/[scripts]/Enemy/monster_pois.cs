using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class monster_havia : MonoBehaviour
{
    public GameObject monster;
    public Collider collision1;

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            monster.SetActive(false);
            collision1.enabled = false;
        }
    }
}
