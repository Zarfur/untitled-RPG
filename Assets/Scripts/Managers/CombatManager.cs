using UnityEngine;

public class CombatManager : MonoBehaviour
{


    // MANAGE TURNS
    public bool isPlayerTurn;


    // MANAGE PLAYER IN COMBAT

    // PARRY MECHANICS
    public ParryManager parryManager;

    // METHODS
    void Start(){
        isPlayerTurn = true;
    }

}