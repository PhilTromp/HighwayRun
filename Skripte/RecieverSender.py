 

#!/usr/bin/env python3

from osc4py3.as_eventloop import *
from pythonosc import udp_client
from pythonosc import osc_message_builder
import time

# Zonen definieren
WIDTH = 640
HEIGHT = 480
LEFT_ZONE = WIDTH // 3
RIGHT_ZONE = 2 * (WIDTH // 3)
TOP_ZONE = HEIGHT // 3
BOTTOM_ZONE = 2 * (HEIGHT // 3)

# Set up the OSC client to send messages to another server
server = "149.222.135.182"  # Zielserver
port = 9003  # Zielport für den Client (anderer Server)
client = udp_client.SimpleUDPClient(server, port)

# Funktion zur Berechnung der Gesichtsposition
def calculate_face_zone(x, w, y, h):
    # Bestimme die horizontale Zone (links, Mitte, rechts)
    center_x = x + w // 2
    if center_x < LEFT_ZONE:
        horizontal_zone = "Links"
    elif center_x < RIGHT_ZONE:
        horizontal_zone = "Mitte"
    else:
        horizontal_zone = "Rechts"
    
    # Bestimme die vertikale Zone (oben, Mitte, unten)
    center_y = y + h // 2
    if center_y < TOP_ZONE:
        vertical_zone = "Springen"
    elif center_y < BOTTOM_ZONE:
        vertical_zone = "Nichts"
    else:
        vertical_zone = "Ducken"
    
    return horizontal_zone, vertical_zone

# OSC-Server für das Empfangen von Nachrichten einrichten
osc_udp_server("0.0.0.0", 9001, "mediaiplap")
osc_startup()

# Funktion zum Empfangen und Verarbeiten von Nachrichten
def handlerfunction(*args):
    if len(args) == 4:
        x, y, w, h = args
        print(f"Empfangene Nachricht: Position ({x}, {y}), Größe ({w}, {h})")

        # Berechne die Zone basierend auf der x- und y-Position des Gesichts
        horizontal_zone, vertical_zone = calculate_face_zone(x, w, y, h)
        print(f"Gesicht befindet sich in der {horizontal_zone} und {vertical_zone} Zone")

        # Sende die berechneten Zonen als OSC-Nachricht weiter
        msg = osc_message_builder.OscMessageBuilder(address="/faceZone")
        msg.add_arg(horizontal_zone)  # Horizontale Zone hinzufügen
        msg.add_arg(vertical_zone)    # Vertikale Zone hinzufügen
        msg = msg.build()  # Nachricht bauen
        client.send(msg)  # Nachricht weiterleiten
        print(f"Zone weitergeleitet: {horizontal_zone}, {vertical_zone}")

    else:
        print("Ungültige Nachricht erhalten")

# Verbinde die Empfangsfunktion mit der gewünschten OSC-Adresse
osc_method("/*", handlerfunction)

# Endlosschleife zum Verarbeiten der eingehenden Nachrichten
while True:
    osc_process()
    time.sleep(0.01)

# Bei Beendigung des Programms den OSC-Server korrekt schließen
osc_terminate()
