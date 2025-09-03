#include <math.h>

// LED Strip Pins
const int STRIP_PINS[4] = {3, 5, 9, 11}; // s1, s2, s3, s4

const unsigned long FRAME_INTERVAL = 20; // ~50 FPS

// Animation modes
enum Mode {
  OFF,
  SOLID,
  BREATHING,
  PULSING,
  CHASING,
  RANDOM_SPARKLE,
  WAVE,
  DUAL_BREATHING
};

Mode currentMode = OFF;
unsigned long prevMillis = 0;

// Animation variables
float breathPhase = 0.0;         // For BREATHING and DUAL_BREATHING
float pulsePhase = 0.0;          // <<< NEW: Dedicated phase for PULSING
float wavePhase[4];

struct {
  uint8_t state = 0;
  uint8_t brightness = 0;
  uint8_t countdown = 0;
} sparkleState[4];

uint8_t chaseIndex = 0;
unsigned long lastChaseChange = 0;

void setup() {
  Serial.begin(9600);
  randomSeed(analogRead(0));
  
  for (int i = 0; i < 4; i++) {
    pinMode(STRIP_PINS[i], OUTPUT);
    analogWrite(STRIP_PINS[i], 0);
    wavePhase[i] = i * (PI / 2);
  }
}

void loop() {
  if (Serial.available()) {
    char c = Serial.read();
    if (c >= '0' && c <= '7') {
      currentMode = static_cast<Mode>(c - '0');
      // Reset relevant phases
      breathPhase = 0;
      pulsePhase = 0;            // <<< Reset pulsePhase too!
      chaseIndex = 0;
      lastChaseChange = millis();
      for (int i = 0; i < 4; i++) {
        sparkleState[i].state = 0;
        sparkleState[i].brightness = 0;
        sparkleState[i].countdown = 0;
      }
    }
  }

  unsigned long currentMillis = millis();

  if (currentMillis - prevMillis >= FRAME_INTERVAL) {
    prevMillis = currentMillis;

    uint8_t ledValue[4] = {0};

    for (int i = 0; i < 4; i++) {
      ledValue[i] = 255; // Force all LEDs on in all modes
    }

    for (int i = 0; i < 4; i++) {
      analogWrite(STRIP_PINS[i], ledValue[i]);
    }
  }
}