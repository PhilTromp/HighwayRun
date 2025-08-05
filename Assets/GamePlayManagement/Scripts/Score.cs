using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Für TextMeshPro

public class Score : MonoBehaviour
{
    public RoadSpawner roadSpawner; 
    public TextMeshProUGUI scoreText; 

    private float totalDistance = 0f; // Gesamte zurückgelegte Distanz
    private int score = 0; // Aktueller Score
    private float roadRunningSpeed; // Geschwindigkeit der Straßen

    void Start()
    {
        // Werte aus dem RoadSpawner übernehmen
        roadRunningSpeed = roadSpawner.RoadRunningSpeed; // Geschwindigkeit
        scoreText.color = Color.gray;

        // Score initialisieren
        UpdateScoreText();
    }

    void Update()
    {
        // Berechnet die Strecke, die in diesem Frame zurückgelegt wurde
        float distanceThisFrame = roadRunningSpeed * Time.deltaTime;
        totalDistance += distanceThisFrame;

        // Prüft, ob der Spieler eine Einheit zurückgelegt hat
        if (totalDistance >= 1f)
        {
            score += (int)totalDistance; // Score um volle Einheiten erhöhen
            totalDistance -= (int)totalDistance; // Restwert behalten
            UpdateScoreText();
        }

        if (score%100 == 0)
        {
            roadSpawner.IncreaseSpeed();
        }
    }

    void UpdateScoreText()
    {
        scoreText.text = score.ToString();
    }

    // Methode für die Kollisionserkennung
    void OnCollisionEnter(Collision collision)
    {
        // Überprüfen, ob die Kollision mit dem bestimmten Tag: "Player"
        if (collision.gameObject.CompareTag("Player")) 
        {
            ResetScore(); // Score zurücksetzen
        }
    }

    // Methode, um den Score zurückzusetzen
    void ResetScore()
    {
        score = 0; // Score auf 0 setzen
        totalDistance = 0f; // Zurückgelegte Distanz zurücksetzen
        UpdateScoreText(); // Score im UI aktualisieren
    }
}
