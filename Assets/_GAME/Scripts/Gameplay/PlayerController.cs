using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float gravity = -9.81f; // Schwerkraftwert, der auf den Spieler wirkt m/s²
    public float jumpHeight = 3f; // Sprunghöhe des Spielers in Metern
    public int maxJumpCount = 2; // Maximale Anzahl der Sprünge, die der Spieler ausführen kann (für Doppelsprünge)

    private Vector3 velocity = Vector3.zero; // Geschwindigkeit des Spielers

    private Vector2 moveInput = Vector2.zero;// Eingabevektor für die Bewegung
    private CharacterController characterController;

    private Transform camTransform; // Referenz auf die Kamera-Transform-Komponente

    private int jumpCount = 0; // Zählt die Anzahl der Sprünge, um Doppelsprünge zu verhindern

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>(); //Hol die CharacterController-Komponente
        camTransform = Camera.main.transform; // Hol die Transform-Komponente der Hauptkamera
    }

    // Update is called once per frame
    void Update()
    {
        // MOVEMENT auf der Ebene

        //Lege einen Bewegungsvektor basierend auf der Eingabe fest, multipliziert mit der Geschwindigkeit und der Zeit seit dem letzten Frame
        Vector3 move = new Vector3(moveInput.x * Time.deltaTime * speed, 0f, moveInput.y * Time.deltaTime * speed);

        move = Quaternion.Euler(0f, camTransform.eulerAngles.y, 0f) * move; // Drehe den Bewegungsvektor basierend auf der Kamerarotation

        characterController.Move(move); // Nutze den CharacterController, um die Bewegung auszuführen

        if(move != Vector3.zero) // Wenn der Bewegungsvektor nicht null ist, drehe den Spieler in die Bewegungsrichtung
        {
            transform.forward = move; // Drehe den Spieler in die Bewegungsrichtung
        }

        // GRAVITY

        velocity.y = velocity.y + gravity * Time.deltaTime; // Berechne die neue vertikale Geschwindigkeit basierend auf der Schwerkraft

        characterController.Move(velocity * Time.deltaTime); // Bewege den Spieler basierend auf der vertikalen Geschwindigkeit
    
        if(characterController.isGrounded) // Wenn der Spieler den Boden berührt
        {
            jumpCount = 0; // Setze die Sprunganzahl zurück, da der Spieler wieder auf dem Boden ist
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>(); //Lies den Input des Spielers und speichere ihn im moveInput-Vektor
    }

    public void Jump(InputAction.CallbackContext context)
    {

        //if (context.performed && characterController.isGrounded) //wenn der Spieler auf dem Boden steht
        if (context.performed && jumpCount < maxJumpCount)
        {
            velocity.y = Mathf.Sqrt(gravity * jumpHeight * -2f);// Setze die vertikale Geschwindigkeit auf die Startgeschwindigkeit, wenn der Spieler springt
            jumpCount++; // Erhöhe die Sprunganzahl um 1, gleich zu jumpCount = jumpCount + 1
        }
    }
}
