using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionHandlerEnemy : MonoBehaviour
{
    [SerializeField] GameObject alternative;
    [SerializeField] ParticleSystem enemyDie;
    [SerializeField] Transform parent;

     void OnParticleCollision(GameObject other)
     {
         toDoAction();
     }

     void toDoAction()
     {
         alternative.SetActive(true);
         this.gameObject.SetActive(false);
         ParticleSystem 
         DieTemp = Instantiate(enemyDie, this.gameObject.transform.position, Quaternion.identity);
         DieTemp.transform.parent = parent;

     }
}
