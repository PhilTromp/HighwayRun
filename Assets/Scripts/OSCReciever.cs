
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using TMPro;
using UnityEngine;

public class OSCReceiver : MonoBehaviour
{
    public static event Action<string> OnDirectionReceived; // Event zur Übertragung von "Links", "Mitte", "Rechts"

    // OSC 
    private UdpClient udpClient;
    private IPEndPoint remoteEndPoint;

    // Texturen der Skybox
    public Texture skyboxTexture1; // Erste Skybox-Textur
    public Texture skyboxTexture2; // Zweite Skybox-Textur
    private bool useSkybox1 = true; // Aktueller Zustand der Skybox

    // Material der Skybox (das in Unity verwendet wird)
    public Material skyboxMaterial;
    public TextMeshProUGUI scoretext;

    private void Start()
    {
        udpClient = new UdpClient(9007); // Empfangsport 9003
        remoteEndPoint = new IPEndPoint(IPAddress.Any, 9007);
    }

    private void Update()
    {
        // Prüfe, ob Daten verfügbar sind
        if (udpClient.Available > 0)
        {
            try
            {
                // Empfangene Bytes auslesen
                byte[] receivedBytes = udpClient.Receive(ref remoteEndPoint);
                // Decodierung der Bytes in einen String
                string received = Encoding.UTF8.GetString(receivedBytes);
                Debug.Log("Decoded message: " + received);

                // OSC Nachricht decodieren (verwende hier deine Methode zum Decodieren)
                Message message = Decoder.FromOSC(received);
                Debug.Log("Decoded OSC message: " + message.Data);

                
                foreach (var data in message.Data)
                {
                    string direction = data.ToString().Trim().ToLower(); // Trimmen und in Kleinbuchstaben umwandeln

                    
                    Debug.Log("Direction received: " + direction);

                    // Event auslösen je nach empfangener Richtung
                    switch (direction)
                    {
                        case "links":
                            OnDirectionReceived?.Invoke("Rechts"); // "Rechts" Event auslösen
                            break;
                        case "mitte":
                            OnDirectionReceived?.Invoke("Mitte"); // "Mitte" Event auslösen
                            break;
                        case "rechts":
                            OnDirectionReceived?.Invoke("Links"); // "Links" Event auslösen
                            break;
                        case "springen":
                            OnDirectionReceived?.Invoke("Springen"); // "Springen" Event auslösen
                            break;
                        case "ducken":
                            OnDirectionReceived?.Invoke("Ducken"); // "Springen" Event auslösen
                            break;
                        case "nichts": 
                            break;
                        case "fremde": // "fremde" Event auslösen --> Wichtig für Skybox 
                            Debug.Log("Wechsle Skybox");
                            SwitchSkyboxTextures();
                            break;

                        default:
                            Debug.LogWarning($"Unbekannte Richtung empfangen: {direction}");
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Fehler beim Empfangen oder Decodieren der Nachricht: {e}");
            }
        }
    }

    private void SwitchSkyboxTextures()
    {
        // Überprüfen, welche Skybox-Textur gerade aktiv ist
        if (useSkybox1)
        {
            skyboxMaterial.SetTexture("_Tex", skyboxTexture2);
            scoretext.color = Color.white;
        }
        else
        {
            skyboxMaterial.SetTexture("_Tex", skyboxTexture1);
            scoretext.color = Color.gray;
        }

        useSkybox1 = !useSkybox1;

        // Aktualisierung der globalen Beleuchtung
        DynamicGI.UpdateEnvironment();
    }

    private void OnDestroy()
    {
        udpClient?.Close();
    }
}
