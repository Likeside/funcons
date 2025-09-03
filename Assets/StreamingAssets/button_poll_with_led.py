import sys
import select
import time
import RPi.GPIO as GPIO
import board
import neopixel
import socket
import threading
from datetime import datetime

# NeoPixel settings
LED_COUNT = 108
PIXEL_PIN = board.D21
pixels = neopixel.NeoPixel(PIXEL_PIN, LED_COUNT, brightness=1.0, auto_write=False)

# Color definitions
mBlack = (0, 0, 0)
mGreen = (255, 0, 0)
mRed = (0, 255, 0)
mYellow = (255, 255, 0)
collorPINK = (20, 255, 147)
collorVIOLET = (43, 138, 226)

# GPIO setup
GPIO.setmode(GPIO.BCM)

# Pin definitions
YELLOW_BUTTON_PIN = 6
RED_BUTTON_PIN = 13
BLUE_BUTTON_PIN = 19
GREEN_BUTTON_PIN = 26

LED_YELLOW_PIN = 8
LED_RED_PIN = 25
LED_BLUE_PIN = 7
LED_GREEN_PIN = 1

JOY_RIGHT = 24
JOY_LEFT = 20
JOY_UP = 12
JOY_DOWN = 16

BUTTON_FEEDBACK_TIME = 300  # ms
MAX_BRIGHTNESS = 250
MIN_BRIGHTNESS = 150
BUTTONS_COUNT = 4

# Pin arrays
pinButton = [YELLOW_BUTTON_PIN, RED_BUTTON_PIN, BLUE_BUTTON_PIN, GREEN_BUTTON_PIN]
pinLedBut = [LED_YELLOW_PIN, LED_RED_PIN, LED_BLUE_PIN, LED_GREEN_PIN]
pinJoystick = [JOY_RIGHT, JOY_LEFT, JOY_UP, JOY_DOWN]
pinLedBut_animation = [LED_YELLOW_PIN, LED_RED_PIN, LED_BLUE_PIN, LED_GREEN_PIN]

# State variables
learnStates = [True] * BUTTONS_COUNT
feedBackStates = [True] * BUTTONS_COUNT
stateButt = [False] * 8  # 4 buttons + 4 joystick directions

# Timers
timers = {
    'led': 0,
    'read_buttons': 0,
    'blink': 0,
    'breathing': 0,
    'rainbow': 0,
    'comet': 0,
    'show': 0,
    'feedback': [0] * BUTTONS_COUNT
}

idexTemp = 0

# Animation variables
thisdelay = 70
breathingPeriod = 10
rainbowPeriod = 20
redLedPeriod = 70
msReadButtons = 40
msBlinkButtons = 200
police_dir = 0
breathing_brightness = MIN_BRIGHTNESS
breathing_dir = 1
rainbow_counter = 0
running_buttons_index = 0

# Mode enumeration
MODE_NONE = 0
MODE_WAIT = 1
MODE_WAIT_GREEN = 2
MODE_ANSWERED = 3
MODE_FIRST_ANSWERED = 4
MODE_CORRECT = 5
MODE_WRONG = 6
MODE_SLEEP = 7
MODE_LEARN = 8
MODE_START = 9
MODE_STAT = 10
MODE_GAME = 11
MODE_BOSS = 12
MODE_FUNF = 13
MODE_CONFIRMED = 14

# Setup GPIO
for pin in pinButton + pinJoystick:
    GPIO.setup(pin, GPIO.IN, pull_up_down=GPIO.PUD_UP)  # Added pull-up for joystick

for pin in pinLedBut:
    GPIO.setup(pin, GPIO.OUT)
    GPIO.output(pin, GPIO.LOW)

# Initialize NeoPixels
pixels.fill(mBlack)
pixels.show()

# ----------------------
# HELPER FUNCTIONS
# ----------------------

def mRGB(r, g, b):
    return (r, g, b)

def mWheel8(pos):
    pos = 255 - pos
    if pos < 85:
        return (255 - pos * 3, 0, pos * 3)
    elif pos < 170:
        pos -= 85
        return (0, pos * 3, 255 - pos * 3)
    else:
        pos -= 170
        return (pos * 3, 255 - pos * 3, 0)

def current_millis():
    return time.time() * 1000

# ----------------------
# ANIMATION FUNCTIONS
# ----------------------

def breathing_update(now):
    global breathing_brightness, breathing_dir
    
    if now - timers['breathing'] >= breathingPeriod:
        breathing_brightness += breathing_dir
        if breathing_brightness >= MAX_BRIGHTNESS:
            breathing_brightness = MAX_BRIGHTNESS
            breathing_dir = -1
        elif breathing_brightness < MIN_BRIGHTNESS:
            breathing_brightness = MIN_BRIGHTNESS
            breathing_dir = 1
            
        pixels.brightness = breathing_brightness / 255.0
        timers['breathing'] = now

def rainbow_update(now):
    global rainbow_counter
    
    if now - timers['rainbow'] >= rainbowPeriod:
        for i in range(LED_COUNT):
            color_value = (rainbow_counter + i * 255 // LED_COUNT) % 255
            pixels[i] = mWheel8(color_value)
        rainbow_counter = (rainbow_counter + 2) % 255
        timers['rainbow'] = now

def color_bounceFADE(now):
    global idexTemp
    
    if now - timers['led'] >= redLedPeriod:
        pixels[idexTemp] = mRed
        if idexTemp + 1 < LED_COUNT: pixels[idexTemp + 1] = mRed
        if idexTemp + 2 < LED_COUNT: pixels[idexTemp + 2] = mRed
        if idexTemp + 3 < LED_COUNT: pixels[idexTemp + 3] = mRed
        
        if idexTemp >= 1:
            pixels[idexTemp - 1] = mBlack
            
        if idexTemp >= LED_COUNT - 5:
            idexTemp = 0
            pixels.fill(mBlack)
        else:
            idexTemp += 1
            
        timers['led'] = now

def police_animation(now):
    global police_dir, breathing_brightness, breathing_dir
    
    if now - timers['breathing'] >= breathingPeriod:
        breathing_brightness += breathing_dir * 4
        if breathing_brightness >= MAX_BRIGHTNESS:
            breathing_brightness = MAX_BRIGHTNESS
            breathing_dir = -1
        elif breathing_brightness < 50:
            breathing_brightness = 50
            breathing_dir = 1
            police_dir = 1 - police_dir  # Toggle direction
            
        pixels.brightness = breathing_brightness / 255.0
        timers['breathing'] = now
    
    if police_dir:
        for i in range(LED_COUNT):
            ratio = i / (LED_COUNT - 1)
            pixels[i] = (
                0,
                int(255 * (1 - ratio)),
                int(255 * ratio)
            )
    else:
        for i in range(LED_COUNT):
            ratio = i / (LED_COUNT - 1)
            pixels[i] = (0, (int(255 * ratio)), int(255 * (1 - ratio)))

def runningButtons(now):
    global running_buttons_index
    
    if now - timers['led'] >= msBlinkButtons:
        for pin in pinLedBut:
            GPIO.output(pin, GPIO.LOW)
        GPIO.output(pinLedBut_animation[running_buttons_index], GPIO.HIGH)
        running_buttons_index = (running_buttons_index + 1) % 4
        timers['led'] = now

# ----------------------
# BUTTON FEEDBACK FUNCTIONS
# ----------------------

def buttonLight(pin_index):
    GPIO.output(pinLedBut[pin_index], GPIO.HIGH)

def buttonFeedBackLearn(now):
    global learnStates
    for i in range(BUTTONS_COUNT):
        GPIO.output(pinLedBut[i], GPIO.HIGH if learnStates[i] else GPIO.LOW)
        if not GPIO.input(pinButton[i]):  # Button pressed
            learnStates[i] = False

def buttonFeedBackAll(now):
    for i in range(BUTTONS_COUNT):
        GPIO.output(pinLedBut[i], GPIO.HIGH if feedBackStates[i] else GPIO.LOW)
        if not GPIO.input(pinButton[i]):  # Button pressed
            feedBackStates[i] = False
            timers['feedback'][i] = now
        if not feedBackStates[i] and now - timers['feedback'][i] >= BUTTON_FEEDBACK_TIME:
            feedBackStates[i] = True

def buttonFeedBackGreen(now):
    i = 3  # Green button index
    GPIO.output(pinLedBut[i], GPIO.HIGH if feedBackStates[i] else GPIO.LOW)
    if not GPIO.input(pinButton[i]):  # Button pressed
        feedBackStates[i] = False
        timers['feedback'][i] = now
    if not feedBackStates[i] and now - timers['feedback'][i] >= BUTTON_FEEDBACK_TIME:
        feedBackStates[i] = True
        
class SocketServer:
    def __init__(self, host='0.0.0.0', port=65432):
        self.host = host
        self.port = port
        self.server_socket = None
        self.client_socket = None
        self.client_address = None
        self.running = False
        self.current_mode = MODE_NONE
        self.last_button_states = [False] * 8
        self.lock = threading.Lock()  # For thread-safe operations
    
    def start(self):
        self.server_socket = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
        self.server_socket.setsockopt(socket.SOL_SOCKET, socket.SO_REUSEADDR, 1)
        self.server_socket.bind((self.host, self.port))
        self.server_socket.listen(1)
        self.running = True
        
        print(f"Socket server started on {self.host}:{self.port}")
        threading.Thread(target=self.accept_connections, daemon=True).start()
    
    def accept_connections(self):
        while self.running:
            try:
                self.client_socket, self.client_address = self.server_socket.accept()
                print(f"Connected by {self.client_address}")
                threading.Thread(target=self.handle_client, daemon=True).start()
            except Exception as e:
                if self.running:  # Only log if we're not shutting down
                    print(f"Connection error: {e}")
    
    def handle_client(self):
        with self.client_socket:
            while self.running:
                try:
                    # Check for incoming commands
                    ready = select.select([self.client_socket], [], [], 0.1)[0]
                    if ready:
                        data = self.client_socket.recv(1)
                        if not data:
                            break
                        
                        print(f"======== GOT DATA ({data})")
                        with self.lock:
                            self.process_command(data[0])
                    
                    # Send button states periodically
                    self.send_button_states()
                    
                except (ConnectionResetError, BrokenPipeError):
                    break
                except Exception as e:
                    print(f"Client handling error: {e}")
                    break
            print("Client disconnected")
    
    def process_command(self, byte):
        if byte == 0x00: self.current_mode = MODE_NONE
        elif byte == 0xA0: self.current_mode = MODE_WAIT
        elif byte == 0xA1: self.current_mode = MODE_ANSWERED
        elif byte == 0xA2: self.current_mode = MODE_CORRECT
        elif byte == 0xA3: self.current_mode = MODE_WRONG
        elif byte == 0xB0: self.current_mode = MODE_SLEEP
        elif byte == 0xB1: self.current_mode = MODE_LEARN
        elif byte == 0xB2: self.current_mode = MODE_GAME
        elif byte == 0xB3: self.current_mode = MODE_STAT
        elif byte == 0xB4: self.current_mode = MODE_GAME
        elif byte == 0xB5: self.current_mode = MODE_BOSS
        elif byte == 0xB6: self.current_mode = MODE_FUNF
        elif byte == 0xB7: self.current_mode = MODE_WAIT_GREEN
        elif byte == 0xB8: self.current_mode = MODE_FIRST_ANSWERED
        elif byte == 0xB9: self.current_mode = MODE_CONFIRMED
        
        if self.current_mode == MODE_LEARN:
            global learnStates
            learnStates = [True] * BUTTONS_COUNT
        
        print(f"Received: 0x{byte:02X}, Mode: {self.current_mode}")
    
    def send_button_states(self):
        with self.lock:
            states = stateButt.copy()
        
        states_str = ",".join(["1" if s else "0" for s in states])
        message = f"<{states_str}>\n"
        print(message)
        try:
            if self.client_socket:
                self.client_socket.sendall(message.encode('utf-8'))
                self.last_button_states = states
        except Exception as e:
            print(f"Error sending button states: {e}")
            self.client_socket = None
    
    def stop(self):
        self.running = False
        if self.client_socket:
            try:
                self.client_socket.shutdown(socket.SHUT_RDWR)
                self.client_socket.close()
            except:
                pass
        if self.server_socket:
            try:
                self.server_socket.close()
            except:
                pass

# ----------------------
# MAIN LOOP
# ----------------------

def read_buttons():
    global stateButt
    
    # Read physical buttons
    for i in range(4):
        stateButt[i] = not GPIO.input(pinButton[i])  # Invert because of pull-up
    
    # Read joystick
    for i in range(4):
        stateButt[4 + i] = not GPIO.input(pinJoystick[i])

print("Initialize and start socket server...")

socket_server = SocketServer()
socket_server.start()

try:
    while True:
        now = current_millis()
        
        # Read and report button states
        if now - timers['read_buttons'] >= msReadButtons:
            read_buttons()
            timers['read_buttons'] = now
        
        # Get current mode safely
        with socket_server.lock:
            current_mode = socket_server.current_mode
        
        # Handle current mode
        if current_mode == MODE_NONE:
            pixels.fill(mBlack)
            learnStates = [True] * BUTTONS_COUNT
            for pin in pinLedBut:
                GPIO.output(pin, GPIO.LOW)
                
        elif current_mode == MODE_WAIT:
            pixels.fill(collorPINK)
            breathing_update(now)
            buttonFeedBackAll(now)
            
        elif current_mode == MODE_WAIT_GREEN:
            pixels.fill(collorPINK)
            breathing_update(now)
            buttonFeedBackGreen(now)
            
        elif current_mode == MODE_ANSWERED or current_mode == MODE_FIRST_ANSWERED:
            pixels.fill(mYellow)
            breathing_update(now)
            for pin in pinLedBut:
                GPIO.output(pin, GPIO.LOW)
                
        elif current_mode == MODE_CORRECT:
            pixels.fill(mGreen)
            breathing_update(now)
            for pin in pinLedBut:
                GPIO.output(pin, GPIO.LOW)
            buttonLight(3)  # Green LED
            
        elif current_mode == MODE_WRONG:
            pixels.fill(mRed)
            breathing_update(now)
            for pin in pinLedBut:
                GPIO.output(pin, GPIO.LOW)
            buttonLight(1)  # Red LED
            
        elif current_mode == MODE_SLEEP:
            color_bounceFADE(now)
            buttonLight(3)  # Green LED
            buttonFeedBackGreen(now)
            
        elif current_mode == MODE_LEARN:
            # rainbow_update(now)
            buttonFeedBackLearn(now)
            
        elif current_mode == MODE_STAT:
            pixels.fill(mYellow)
            breathing_update(now)
            buttonLight(3)  # Green LED
            buttonFeedBackGreen(now)
            
        elif current_mode == MODE_GAME:
            pixels.fill(collorVIOLET)
            breathing_update(now)
            buttonFeedBackAll(now)
            
        elif current_mode == MODE_BOSS:
            rainbow_update(now)
            buttonFeedBackAll(now)
            
        elif current_mode == MODE_FUNF:
            runningButtons(now)
            police_animation(now)
            
        elif current_mode == MODE_CONFIRMED:
            for pin in pinLedBut:
                GPIO.output(pin, GPIO.LOW)
            pixels.fill(mGreen)
            breathing_update(now)
        
        # Update NeoPixels
        if now - timers['show'] >= 11:
            pixels.show()
            timers['show'] = now
        
        time.sleep(0.001)  # Prevent CPU overload

except KeyboardInterrupt:
    print("\nExiting...")
finally:
    pixels.fill(mBlack)
    pixels.show()
    for pin in pinLedBut:
        GPIO.output(pin, GPIO.LOW)
    GPIO.cleanup()
    socket_server.stop()