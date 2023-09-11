using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionHandlerEnemy : MonoBehaviour
{
    [SerializeField] GameObject alternative;
     void OnParticleCollision(GameObject other)
     {
        alternative.SetActive(true);
        this.gameObject.SetActive(false);
     }
}
