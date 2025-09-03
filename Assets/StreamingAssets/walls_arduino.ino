#include <math.h>

const int LED_PIN = 3; // Single PWM pin
const unsigned long FRAME_INTERVAL = 20; // 50 FPS

// Animation states
enum Mode {
  OFF,           // 0
  SOLID,         // 1
  BREATHING,     // 2
  PULSING,       // 3
  CHASING,       // 4 (Now a single-LED blink)
  RANDOM_SPARKLE,// 5
  WAVE,          // 6 (Same as breathing for 1 LED)
  DUAL_BREATHING // 7 (Same as breathing for 1 LED)
};

Mode currentMode = OFF;
unsigned long prevMillis = 0;

// Animation variables
float breathPhase = 0.0;
struct {
  uint8_t state = 0; // 0=off, 1=fade_in, 2=on, 3=fade_out
  uint8_t brightness = 0;
  uint8_t countdown = 0;
} sparkleState;

void setup() {
  Serial.begin(9600);
  pinMode(LED_PIN, OUTPUT);
  randomSeed(analogRead(0));
}

void loop() {
  // Handle serial commands
  if (Serial.available()) {
    char c = Serial.read();
    if (c >= '0' && c <= '7') {
      currentMode = static_cast<Mode>(c - '0');
      breathPhase = 0; // Reset animation phase
    }
  }

  // Animation updates
  unsigned long currentMillis = millis();
  if (currentMillis - prevMillis >= FRAME_INTERVAL) {
    prevMillis = currentMillis;
    uint8_t ledValue = 0;

    switch (currentMode) {
      case OFF:
        ledValue = 0;
        break;

      case SOLID:
        ledValue = 255;
        break;

      case BREATHING:
        breathPhase += 0.042; // 3 sec/cycle
        if (breathPhase > 2 * PI) breathPhase -= 2 * PI;
        ledValue = (sin(breathPhase) + 1) * 127.5;
        break;

      case PULSING:
        breathPhase += 0.126; // 1 sec/cycle
        if (breathPhase > 2 * PI) breathPhase -= 2 * PI;
        ledValue = (sin(breathPhase) + 1) * 127.5;
        break;

      case CHASING:
        // Single LED blink (simplified "chase")
        ledValue = (millis() % 500 < 250) ? 255 : 0;
        break;

      case RANDOM_SPARKLE:
        switch (sparkleState.state) {
          case 0: // Off
            if (random(100) < 3) { // 3% chance to activate
              sparkleState.state = 1;
            }
            break;
          case 1: // Fade in
            sparkleState.brightness = min(255, sparkleState.brightness + 15);
            if (sparkleState.brightness == 255) {
              sparkleState.state = 2;
              sparkleState.countdown = random(10, 26); // 0.2-0.5 sec
            }
            break;
          case 2: // On
            if (--sparkleState.countdown == 0) {
              sparkleState.state = 3;
            }
            break;
          case 3: // Fade out
            sparkleState.brightness = max(0, sparkleState.brightness - 15);
            if (sparkleState.brightness == 0) {
              sparkleState.state = 0;
            }
            break;
        }
        ledValue = sparkleState.brightness;
        break;

      case WAVE:
        // Same as breathing for 1 LED
        breathPhase += 0.0314; // 2 sec/cycle
        if (breathPhase > 2 * PI) breathPhase -= 2 * PI;
        ledValue = (sin(breathPhase) + 1) * 127.5;
        break;

      case DUAL_BREATHING:
        // Same as breathing for 1 LED
        breathPhase += 0.042; // 3 sec/cycle
        if (breathPhase > 2 * PI) breathPhase -= 2 * PI;
        ledValue = (sin(breathPhase) + 1) * 127.5;
        break;
    }

    analogWrite(LED_PIN, ledValue);
  }
}