using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandlerPlayer : MonoBehaviour
{
    public GameManager Gm;

    void OnTriggerEnter(Collider other)
    {
        actionToDo();
    }

    void actionToDo()
    {
        disablingScript();
        Gm.playerPlane.gameObject.GetComponent<Rigidbody>().useGravity = true;
        Gm.playerPlane.gameObject.GetComponent<Rigidbody>().isKinematic = false;
        Gm.playerPlane.gameObject.GetComponent<Collider>().enabled = false;
        Invoke("reloadLevel", 1.5f);
        Gm.explosion.Play();
    }

    void disablingScript()
    {
        Gm.playerPlane.gameObject.GetComponent<PlayerControls>().enabled = false;
    }

    void reloadLevel()
    {
        Gm.levelCounter = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(Gm.levelCounter);
    }
}
