


// ----------------------------------- ORIGINAL FUNKTIONIERT ALLES (Springen nur mit GUI)
/*
using UnityEngine;

public class JumpController : MonoBehaviour
{
    private Rigidbody rb;

    public bool isJumping = false;
       public float fallMultiplier = 2.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        

        // Rotation um alle Achsen einfrieren, damit der Cube sich nicht dreht.
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Update()
    {
        // Überprüfen, ob der Spieler am Boden ist, um das Springen zu ermöglichen
        // Optional: Erhöhe die Fallgeschwindigkeit, wenn der Cube fällt.
        
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        //Debug.Log(isJumping);
    }

    void OnGUI()
    {
         if (GUI.Button(new Rect(10, 10, 100, 50), "Drück mich"))
        {
            
              // Nur springen, wenn der Cube nicht bereits springt
            if (!isJumping)
            {
                rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
                isJumping = true; // Sprungstatus auf true setzen
            }
            
        }
    }

  

    void OnCollisionEnter(Collision collision)
    {
        // Überprüfen, ob der Boden berührt wird
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false; // Zurücksetzen des Sprungstatus
            //Debug.Log("Es kollidiert");
        }
    }
}
*/


// ----------------------------------- FUNKTIONIERT ALLES (Springen nur mit empfangenen Nachrichten)


using UnityEngine;

public class JumpController : MonoBehaviour
{
    private Rigidbody rb;
    public float jumpForce = 10f; // Sprungkraft
    public bool isJumping = false; // Ist der Cube gerade am Springen?
    public float fallMultiplier = 2.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Rotation um alle Achsen einfrieren, damit der Cube sich nicht dreht.
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Update()
    {
        // Überprüfen, ob der Spieler am Boden ist, um das Springen zu ermöglichen
        // Optional: Erhöhe die Fallgeschwindigkeit, wenn der Cube fällt.
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
    }

    // Methode, die aufgerufen wird, wenn die "springen"-Nachricht empfangen wird
    private void HandleDirection(string direction)
    {
        // Prüfen, ob die empfangene Richtung "Springen" ist
        if (direction == "Springen" && !isJumping)
        {
            Jump();
        }
        else if (direction == "Unbekannt")
        {
            Debug.Log("Unbekannte Richtung empfangen");
        }
    }

    // Sprung auslösen
    void Jump()
    {
        if (!isJumping) // Nur springen, wenn der Cube nicht bereits in der Luft ist
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isJumping = true; // Sprungstatus auf true setzen
        }
    }

    // Wenn der Cube den Boden berührt, den Sprungstatus zurücksetzen
    void OnCollisionEnter(Collision collision)
    {
        // Überprüfen, ob der Boden berührt wird
        if (collision.gameObject.CompareTag("Ground"))
        {
            isJumping = false; // Zurücksetzen des Sprungstatus
        }
    }

    // Hier wird das Ereignis abonniert, damit die Funktion HandleDirection ausgelöst wird
    private void OnEnable()
    {
        OSCReceiver.OnDirectionReceived += HandleDirection; // Ereignis abonnieren
    }

    private void OnDisable()
    {
        OSCReceiver.OnDirectionReceived -= HandleDirection; // Ereignis abbestellen
    }
}
