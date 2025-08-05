
// ----------------------------------- Steuerung über GUI / Ohen OSC Verbindung von der Kamera



using System;
using UnityEngine;

public class SlideController : MonoBehaviour
{
    Rigidbody rb;
    Animator animator;

    public Vector3 leftPosition;
    public Vector3 middlePosition;
    public Vector3 rightPosition;
    private Vector3 currentposition;

    public float moveSpeed = 0f;
    private int positionCount = 2; // Starten in der Mitte
    private bool isMoving = false;

    void Start()
    {
        // Referenz auf den Animator
        animator = GetComponent<Animator>();

        leftPosition = new Vector3(-3, 0, 0);
        middlePosition = new Vector3(0, 0, 0);
        rightPosition = new Vector3(3, 0, 0);

        currentposition = middlePosition;
    }

    void Update()
    {
        // Bewegung zu den Positionen
        switch (positionCount)
        {
            case 1:
                currentposition = leftPosition;
                break;
            case 2:
                currentposition = middlePosition;
                break;
            case 3:
                currentposition = rightPosition;
                break;
        }

       if (isMoving) {
        // Bewege den Cube zu der aktuellen Position
        transform.position = Vector3.MoveTowards(transform.position, currentposition, moveSpeed * Time.deltaTime);
        }
        if (transform.position == currentposition ) {
            isMoving = false;
            animator.SetBool("leftTurn", false);
            animator.SetBool("rightTurn", false);
        }
    }

    void OnGUI()
    {
        if (GUI.Button(new Rect(300, 10, 100, 50), "Links"))
        {
            if (positionCount > 1)
            {
                positionCount--;
                isMoving = true;
                animator.SetBool("leftTurn", true);
            }
        }

        if (GUI.Button(new Rect(500, 10, 100, 50), "Rechts"))
        {
            if (positionCount < 3)
            {
                positionCount++;
                isMoving = true;
                animator.SetBool("rightTurn", true);
            }
        }
    }
}

// ----------------------------------- 



// ----------------------------------- Steuerung: OSC Verbindung von der Kamera

/*
using System;
using UnityEngine;

public class SlideController : MonoBehaviour
{
    // Bahnpositionen
    public Vector3 leftPosition;
    public Vector3 middlePosition;
    public Vector3 rightPosition;
    private Vector3 currentposition;

    public float moveSpeed = 5f; // Geschwindigkeit der Bewegung
    private int positionCount = 2; // Starten in der Mitte
    private bool isMoving = false;
    Animator animator; // Animation Objekt

    void Start()
    {
        leftPosition = new Vector3(-3, 0, 0);
        middlePosition = new Vector3(0, 0, 0);
        rightPosition = new Vector3(3, 0, 0);

        currentposition = middlePosition; // Startposition ist Mitte

         // Referenz auf den Animator
        animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        OSCReceiver.OnDirectionReceived += HandleDirection; 
    }

    private void OnDisable()
    {
        OSCReceiver.OnDirectionReceived -= HandleDirection; 
    }




    private void HandleDirection(string direction)
    {
        switch (direction)
        {
            case "Links":
                Debug.Log("Reagiere auf Links");
                if (positionCount > 1)
                {
                    positionCount--;
                    isMoving = true;
                    animator.SetBool("leftTurn", true); 
                }
                break;

            case "Mitte":
                Debug.Log("Reagiere auf Mitte");
                positionCount = 2; 
                isMoving = true;
                break;

            case "Rechts":
                Debug.Log("Reagiere auf Rechts");
                if (positionCount < 3)
                {
                    positionCount++;
                    isMoving = true;
                    animator.SetBool("rightTurn", true); 
                }
                break;

            default:
                Debug.Log("Unbekannte Richtung empfangen");
                break;
        }
    }

    void Update()
    {
        // Bewegung zu den Positionen basierend auf positionCount
        switch (positionCount)
        {
            case 1:
                currentposition = leftPosition;
                break;
            case 2:
                currentposition = middlePosition;
                break;
            case 3:
                currentposition = rightPosition;
                break;
        }

        if (isMoving)
        {
            // Bewegung des Spielers zu der aktuellen Position
            transform.position = Vector3.MoveTowards(transform.position, currentposition, moveSpeed * Time.deltaTime);
        }

        // Wenn der Spieler die Zielposition erreicht hat, stoppen
        if (transform.position == currentposition)
        {
            isMoving = false;
            //Animation für den Wechseln der Bahn:
            animator.SetBool("leftTurn", false);
            animator.SetBool("rightTurn", false);
        }
    }
}
*/