// ----------------------------------- ORIGINAL FUNKTIONIERT ALLES (Ducken nur mit GUI)
/*
using System;
using System.Collections;
using UnityEngine;

public class CrouchingController : MonoBehaviour
{
    public bool isCrouching = false;
    public bool canCrouch = true; // Diese Variable steuert, ob das Ducken möglich ist.
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update wird einmal pro Frame aufgerufen
    void Update()
    {
        // Wenn der Cube duckt, setze den Zustand auf normal, führe das Ducken aus und starte die Coroutine.
        if (isCrouching)
        {
            isCrouching = false; 
            Crouching();
            StartCoroutine(DelayCoroutine());
        }
    }

    // Methode zum Ducken: Ändert die Größe des Cubes.
    void Crouching()
    {
        transform.localScale = new Vector3(1, 0.5f, 1);
    }

    // Methode zur Normalisierung: Setzt die Größe des Cubes zurück.
    void Normalize()
    {
        transform.localScale = new Vector3(1, 1, 1);
    }

    // Coroutine, die eine Verzögerung einfügt.
    IEnumerator DelayCoroutine()
    {
        // Warte 1 Sekunde.
        yield return new WaitForSeconds(1f);

        // Code, der nach der Verzögerung ausgeführt wird.
        Debug.Log("1 Sekunde ist vergangen!");
        rb.AddForce(Vector3.up * 2f, ForceMode.Impulse);
        Normalize();
        
        // Erlaubt es dem Spieler wieder, sich zu ducken.
        canCrouch = true;
    }

    // Zeichnet eine GUI-Schaltfläche zum Ducken.
    void OnGUI()
    {
        // Nur wenn der Spieler sich nicht bereits duckt, darf die Taste betätigt werden.
        if (GUI.Button(new Rect(10, 200, 100, 30), "Ducken") && canCrouch)
        {
            isCrouching = true;
            canCrouch = false; // Verhindert, dass der Spieler erneut duckt, bevor die Coroutine beendet ist.
        }
    }
}
*/


// ----------------------------------- FUNKTIONIERT ALLES (Ducken nur mit empfangenen Nachrichten)

using System;
using System.Collections;
using UnityEngine;

public class CrouchingController : MonoBehaviour
{
    public bool isCrouching = false;
    public bool canCrouch = true; // Diese Variable steuert, ob das Ducken möglich ist.
    Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Wenn der Cube duckt, setze den Zustand auf normal, führe das Ducken aus und starte die Coroutine.
        if (isCrouching)
        {
            isCrouching = false; 
            Crouching();  // Cube wird geduckt
            StartCoroutine(DelayCoroutine());
        }
    }

    // Methode zum Ducken: Ändert die Größe des Cubes.
    void Crouching()
    {
        transform.localScale = new Vector3(1, 0.5f, 1); // Cube wird kleiner, um den Ducken-Effekt zu zeigen
    }

    // Methode zur Normalisierung: Setzt die Größe des Cubes zurück.
    void Normalize()
    {
        transform.localScale = new Vector3(1, 1, 1); // Cube wird wieder normal
    }

    // Coroutine, die eine Verzögerung einfügt.
    IEnumerator DelayCoroutine()
    {
        // Warte 1 Sekunde, bevor der Cube wieder normalisiert wird
        yield return new WaitForSeconds(1f);

        // Nach der Verzögerung wird der Cube normalisiert
        Debug.Log("1 Sekunde ist vergangen!");
        rb.AddForce(Vector3.up * 2f, ForceMode.Impulse); // Ein kleiner Impuls nach oben nach dem Ducken
        Normalize();
        
        // Erlaubt es dem Spieler wieder, sich zu ducken
        canCrouch = true;
    }

    // Methode zum Bearbeiten der empfangenen Steuerungsrichtung
    private void HandleDirection(string direction)
    {
        if (direction == "Ducken" && canCrouch)
        {
            isCrouching = true;
            canCrouch = false; // Verhindert, dass der Spieler sofort wieder duckt
        }
        else if (direction == "Unbekannt")
        {
            Debug.Log("Unbekannte Richtung empfangen");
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

