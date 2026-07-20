using UnityEngine;
using UnityEngine.InputSystem;
public class NewMonoBehaviourScript : MonoBehaviour
{
    
    private Animator animator;
    private Vector2 movetInput; //Coordenadas del movimiento
    private bool sprintInput; //Si el jugador esta corriendo o no


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>(); //Obtenemos el componente Animator del personaje

    }

    // Update is called once per frame
    void Update()
    {
        UpdateAnimator();
    }

    private void OnMove(InputValue value)
    {
        movetInput = value.Get<Vector2>();
        
    }

    public void OnSprint(InputValue value)
    {
        sprintInput = value.isPressed;
        
    }

    private void UpdateAnimator() 
    {
        bool hasMovement = movetInput.magnitude > 0;

        animator.SetBool("isWalking", hasMovement && !sprintInput);
        animator.SetBool("isRunning", hasMovement && sprintInput);
    }

}
