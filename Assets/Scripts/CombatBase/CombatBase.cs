using UnityEngine;

[CreateAssetMenu(fileName = "CombatBase", menuName = "Scriptable Objects/CombatBase")]
public class CombatBase : ScriptableObject
{
    public float health;
    public float maxHealth;
    

    public float changeHP(float change){
        float newHealth = health + change;
        if(change > 0) {
            health = Mathf.Min(newHealth, maxHealth);
            }
        else if(change < 0){ 
            health = Mathf.Max(0, newHealth);
            }
        return health;
    }

}
