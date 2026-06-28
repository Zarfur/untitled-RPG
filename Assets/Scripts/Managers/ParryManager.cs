using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class ParryManager : MonoBehaviour
{

    private CombatControlScheme inputs;
    private InputAction[] combatActions;
    
    void Awake()
    {
        inputs = new CombatControlScheme();
        combatActions = new InputAction[]
        {
            inputs.Combat.Attack,
            inputs.Combat.Dodge,
            inputs.Combat.DownParry,
            inputs.Combat.UpParry,
            inputs.Combat.FrontParry
        };

    }

    void OnEnable()
    {
        inputs.Combat.Enable();
        foreach(var action in combatActions)
        {
            action.performed += OnCombatAction;
        }
    }
    void OnDisable()
    {
        foreach(var action in combatActions)
        {
            action.performed -= OnCombatAction;
        }
        inputs.Combat.Disable();
    }
    private void OnCombatAction(InputAction.CallbackContext context)
    {
        Debug.Log($"{context.action.name} action!");
    }

    public enum ParryState
    {
        Inactive,
        Waiting,
    }
    
    private ParryState state = ParryState.Inactive;
    private float parryWindow = 0.2f;
    private List<float> hitTimes = new List<float>();
    private int currentHitIndex;
    private float sequenceStart;


// METHODS

    void Update(){
        if(state != ParryState.Waiting)
            return;
        if(getParry())
        {
            CheckAccuracy();
            return;
        }
    }

    public void CheckNextParry()
    {
        if(currentHitIndex >= hitTimes.Count)
        {
            state = ParryState.Inactive;
            return;
        }
        state = ParryState.Waiting;
    }

    public bool getParry(){ // manage with inputs
        return true;
    }

    public void StartParrySequence(List<float> timings)
    {
        hitTimes = timings;
        currentHitIndex = 0;
        sequenceStart = Time.time;
        CheckNextParry();
    }

    public void CheckAccuracy(){
        float currentTime = Time.time - sequenceStart;
        float targetTime = hitTimes[currentHitIndex];
        float diff = Mathf.Abs(currentTime - targetTime);
        if(diff <= parryWindow)
            Debug.Log("Parry.");
        else if(currentTime > targetTime + parryWindow)
            Debug.Log("Miss!");
        
        currentHitIndex++;
        CheckNextParry();

    }


}