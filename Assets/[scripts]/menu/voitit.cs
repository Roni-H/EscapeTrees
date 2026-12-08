using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class voitit : MonoBehaviour
{
    public GameObject pelaaja;
    public string sceneNamee;
    public Collider collisionn;

    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneNamee);
            collisionn.enabled = false;
        }
    }
}
