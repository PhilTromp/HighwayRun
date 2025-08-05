
import cv2
import pyrealsense2 as rs
import numpy as np
from pythonosc import udp_client
from pythonosc.udp_client import SimpleUDPClient
from pythonosc import osc_message_builder
import time

server = "149.222.135.182"
port = 9001
client = SimpleUDPClient(server, port)  


pipeline = rs.pipeline()


config = rs.config()
config.enable_stream(rs.stream.color, 640, 480, rs.format.bgr8, 30) 

pipeline.start(config)


face_cascade = cv2.CascadeClassifier(cv2.data.haarcascades + 'haarcascade_frontalface_default.xml')


WIDTH = 640
HEIGHT = 480
LEFT_ZONE = WIDTH // 3
RIGHT_ZONE = 2 * (WIDTH // 3)


TOP_ZONE = HEIGHT // 3
BOTTOM_ZONE = 2 * (HEIGHT // 3)

try:
    while True:
       
        frames = pipeline.wait_for_frames()

        
        color_frame = frames.get_color_frame()


        if not color_frame:
            continue

        
        color_image = np.asanyarray(color_frame.get_data())

        
        gray_image = cv2.cvtColor(color_image, cv2.COLOR_BGR2GRAY)

        
        cv2.line(color_image, (LEFT_ZONE, 0), (LEFT_ZONE, HEIGHT), (0, 255, 0), 2)  
        cv2.line(color_image, (RIGHT_ZONE, 0), (RIGHT_ZONE, HEIGHT), (0, 255, 0), 2)  
        
        cv2.line(color_image, (0, TOP_ZONE), (WIDTH, TOP_ZONE), (0, 255, 0), 2)  
        cv2.line(color_image, (0, BOTTOM_ZONE), (WIDTH, BOTTOM_ZONE), (0, 255, 0), 2)  

        
        faces = face_cascade.detectMultiScale(gray_image, scaleFactor=1.1, minNeighbors=5, minSize=(30, 30))

       
        if len(faces) > 0:
            for (x, y, w, h) in faces:
             
                print(f"Gesicht gefunden! Position: x={x}, y={y}, Breite={w}, Höhe={h}")
                
               
                cv2.rectangle(color_image, (x, y), (x + w, y + h), (0, 255, 0), 2)

                
                msg = osc_message_builder.OscMessageBuilder(address='/facePosition')
                msg.add_arg(x, arg_type='i') 
                msg.add_arg(y, arg_type='i')  
                msg.add_arg(w, arg_type='i')  
                msg.add_arg(h, arg_type='i') 
                msg = msg.build()  
                client.send(msg)  
                print(f"Gesicht Position gesendet: /facePosition {x} {y} {w} {h}")

        
        cv2.imshow('Color Image', color_image)

        
        key = cv2.waitKey(1) & 0xFF
        if key == ord('q'):
            break

finally:
   
    pipeline.stop()
    cv2.destroyAllWindows()
