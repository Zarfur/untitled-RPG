using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{

    public Player player;
    public InputActionAsset inputActions;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = new Player();


    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
