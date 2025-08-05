# Highway Run  

**Highway Run** ist ein Subway-Surfer-ähnliches Spiel, das mit Gesichtserkennung gesteuert wird. Das Spiel nutzt eine innovative Kombination aus Kameratracking und Datenverarbeitung, um die Bewegungen des Spielers in Echtzeit auf die Spielfigur zu übertragen.  

---

## Voraussetzungen  

Damit das Spiel ordnungsgemäß funktioniert, müssen folgende Voraussetzungen erfüllt sein:  

1. **Python-Version:**  
   - Installiere Python in einer Version zwischen **3.7 und 3.11** (ältere oder neuere Versionen sind nicht mit der Kamera kompatibel).  

2. **Kamera:**  
   - Verwende die **Intel RealSense Depth Camera D435i** für die Gesichtserkennung.  

3. **Betriebssystem:**  
   - Die Kamera wurde mit **Windows** genutz, da sie mit **Mac** nicht kompatibel war 

---

## Installation und Ausführung  

### 1. **Systeme vorbereiten**  
Das Spiel besteht aus drei Teilsystemen, die nacheinander ausgeführt werden müssen:  

- **CameraSender:**  
  Erfasst die Spielerposition und sendet diese an das nächste System.  

- **ReceiverSender:**  
  Verarbeitet die Kameradaten, wertet die Position des Spielers aus und sendet die Informationen weiter.  

- **HighwayRun:**  
  Empfängt die Positionsdaten und steuert die Bewegung der Spielfigur im Spiel.  

### 2. **Konfiguration der Netzwerkeinstellungen**  
- **IP-Adressen:**  
  Stelle sicher, dass in jedem System die **korrekten IP-Adressen der Empfänger** angegeben sind.  

- **Ports:**  
  Überprüfe und passe die **Ports** an, um eine reibungslose Kommunikation zwischen den Systemen zu gewährleisten.  

---

## Spiel starten  

1. **Starte die drei Teilsysteme in der richtigen Reihenfolge:**  
   - Beginne mit **CameraSender.py** (unter Skripte), gefolgt von **ReceiverSender.py** (unter Skripte), und zuletzt **HighwayRun**, welches über Unity geöffnet werden muss.  

2. **Kamera verbinden:**  
   - Stelle sicher, dass die Intel RealSense Depth Camera D435i ordnungsgemäß mit deinem Rechner verbunden ist.  

3. **Spielen:**  
   - Das Spiel kann jetzt über die Gesichtserkennung gesteuert werden.

---

## Bekannte Probleme  

- **Mac-Kompatibilität:**  
  Es können Schwierigkeiten bei der Nutzung der Kamera auf einem Mac auftreten. Eine Windows-Umgebung wird dringend empfohlen.  

--- 

Viel Spaß beim Spielen von **Highway Run**! 🎮  
