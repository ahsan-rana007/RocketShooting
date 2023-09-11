using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerControls PM;
    public CollisionHandlerPlayer collisionPlayer;
    public ScoreBoard objScore;
    public ScriptableValuesObject myScriptsObj;
    public GameObject[] lasers;
    public int levelCounter;
    public ParticleSystem explosion;
    public GameObject playerPlane;

}
