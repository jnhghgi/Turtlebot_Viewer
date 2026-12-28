# Turtlebot_Viewer

To start the Programm 
```
TURTLE_KEY="<YourAPIKey>" dotnet run --project Turtlebot_Frontend
```
###### Sketch:
![alt text](images/image.png)

Claude Prompt:

Message:
```
https://github.com/jnhghgi/Turtlebot_Viewer this is my frontend
https://github.com/jnhghgi/Turtlebot_Mapping_Backend this is my backend

the map in karte is a png
can you make the viewer based on the image i sent. The Session columne should show a list of all the sessions from the backend and when selection a session the maps columne should show a list of all the maps from one session. Finaliy when selecting a map the png of the map should show where i drew a sketch of the map

can you give me the code for that
```
Response:

All Code Files for the Viewer and a Updatet init_db.py


Message:
```
header:
  frame_id: "map"
info:
  resolution: 0.05        # Meter pro Zelle
  width: 384              # Zellen in x
  height: 384             # Zellen in y
  origin:                 # Weltpose der Zelle (0,0)
    position: {x: -10.0, y: -10.0, z: 0.0}
    orientation: {w: 1.0}
data: [-1, -1, 0, 0, 0, 100, -1, ...]   # int8, Länge = width * height

the map is actually not a png it is a occupancy grid which i sent you, can you update the code so it workis with this format from the turtle bot with ros2
```

Updatet Code Files for API, MainWindow.axaml and init_db.py
