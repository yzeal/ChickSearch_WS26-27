using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;

    private Vector2 moveInput = Vector2.zero;// Eingabevektor für die Bewegung
    private CharacterController characterController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>(); //Hol die CharacterController-Komponente
    }

    // Update is called once per frame
    void Update()
    {
        // MOVEMENT auf der Ebene

        //Lege einen Bewegungsvektor basierend auf der Eingabe fest, multipliziert mit der Geschwindigkeit und der Zeit seit dem letzten Frame
        Vector3 move = new Vector3(moveInput.x * Time.deltaTime * speed, 0f, moveInput.y * Time.deltaTime * speed);

        characterController.Move(move); // Nutze den CharacterController, um die Bewegung auszuführen
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>(); //Lies den Input des Spielers und speichere ihn im moveInput-Vektor
    }

    public void Jump(InputAction.CallbackContext context)
    {
        //Debug.Log("Jump: " + context.performed);
    }
}
