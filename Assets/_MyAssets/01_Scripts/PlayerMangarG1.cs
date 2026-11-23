using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerManayerG1: MonoBehaviour
{
    MyinputActions inputActions;

    Vector2 movePlayer;

    float riughtX;

    private void Awake()
    {
        inputActions = new MyinputActions();

        inputActions.Player.Move.performed += ctx => movePlayer = ctx.ReadValue<Vector2>();
        inputActions.Player.Move.canceled += _ => movePlayer = Vector2.zero;

        inputActions.Player.RS_horizontal.performed += ctx => riughtX = ctx.ReadValue<float>();
        inputActions.Player.RS_horizontal.canceled += ctx => riughtX = 0f;




    }

    private void FixedUpdate()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        print(movePlayer.y);
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable(); 
    }





}