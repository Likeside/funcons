import time
import board
import neopixel
import RPi.GPIO as GPIO

# GPIO Pins for Buttons
YELLOW_BUTTON_PIN = 6
RED_BUTTON_PIN = 13
BLUE_BUTTON_PIN = 19
GREEN_BUTTON_PIN = 26

# Colors
COLOR_YELLOW = (255, 255, 0)
COLOR_RED = (255, 0, 0)
COLOR_BLUE = (0, 0, 255)
COLOR_GREEN = (0, 255, 0)
COLOR_BLACK = (0, 0, 0)

# Setup GPIO
GPIO.setmode(GPIO.BCM)
buttons = [YELLOW_BUTTON_PIN, RED_BUTTON_PIN, BLUE_BUTTON_PIN, GREEN_BUTTON_PIN]
for pin in buttons:
    GPIO.setup(pin, GPIO.IN, pull_up_down=GPIO.PUD_UP)

# Setup NeoPixels
LED_COUNT = 108
PIXEL_PIN = board.D21
pixels = neopixel.NeoPixel(PIXEL_PIN, LED_COUNT, brightness=1.0, auto_write=True)

def set_all_leds(color):
    pixels.fill(color)

print("Test script running. Press any of the 4 buttons...")

try:
    while True:
        if not GPIO.input(YELLOW_BUTTON_PIN):
            set_all_leds(COLOR_YELLOW)
        elif not GPIO.input(RED_BUTTON_PIN):
            set_all_leds(COLOR_RED)
        elif not GPIO.input(BLUE_BUTTON_PIN):
            set_all_leds(COLOR_BLUE)
        elif not GPIO.input(GREEN_BUTTON_PIN):
            set_all_leds(COLOR_GREEN)
        else:
            set_all_leds(COLOR_BLACK)

        time.sleep(0.05)

except KeyboardInterrupt:
    print("\nTest ended.")

finally:
    set_all_leds(COLOR_BLACK)
    GPIO.cleanup()
