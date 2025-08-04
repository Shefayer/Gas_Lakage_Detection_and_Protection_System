#include <Servo.h>
#include <LiquidCrystal_I2C.h>
#include <DHT.h>

// Pin Definitions
#define gasSensor A0
#define flameSensor 2
#define buzzer 8
#define servoPin 9
#define dhtPin 7
#define fanPin 10
#define ledPin 11
#define resetButtonPin 3
#define DHTTYPE DHT11 // Change to DHT22 if you're using DHT22

// Initialize LCD and DHT sensor
LiquidCrystal_I2C lcd(0x27, 16, 2); // I2C address 0x27 for a 16x2 LCD
DHT dht(dhtPin, DHTTYPE);
Servo servoMotor;

// Variables to track system state
bool hazardDetected = false;

void setup() {
  // Initialize components
  lcd.begin(16, 2);
  lcd.backlight();
  dht.begin();
  servoMotor.attach(servoPin);

  pinMode(gasSensor, INPUT);
  pinMode(flameSensor, INPUT);
  pinMode(buzzer, OUTPUT);
  pinMode(fanPin, OUTPUT);
  pinMode(ledPin, OUTPUT);
  pinMode(resetButtonPin, INPUT_PULLUP);  // Use internal pull-up resistor for button

  lcd.setCursor(0, 0);
  lcd.print("Gas/Fire Detect.");
  delay(2000);
  lcd.clear();
}

void loop() {
  // Read sensor values
  int gasValue = analogRead(gasSensor);  // Read gas sensor value
  int flameValue = digitalRead(flameSensor); // Read flame sensor value
  float humidity = dht.readHumidity();  // Read humidity
  float temperature = dht.readTemperature();  // Read temperature

  lcd.setCursor(0, 0);
  lcd.print("Temp: ");
  lcd.print(temperature);
  lcd.print("C");

  lcd.setCursor(0, 1);
  lcd.print("Hum: ");
  lcd.print(humidity);
  lcd.print("%");

  // Check for hazard (gas leak or fire)
  if (gasValue > 300 || flameValue == LOW) {
    hazardDetected = true;
    lcd.clear();
    if (gasValue > 300) {
      lcd.setCursor(0, 0);
      lcd.print("Gas Leak Detected!");
    } else {
      lcd.setCursor(0, 0);
      lcd.print("Fire Detected!");
    }
    activateHazardActions();
  }

  // Reset system if button is pressed
  if (digitalRead(resetButtonPin) == LOW) {
    resetSystem();
  }

  delay(2000); // Wait before next reading
}

void activateHazardActions() {
  digitalWrite(buzzer, HIGH);  // Sound alarm
  servoMotor.write(90);        // Rotate servo to close valve
  digitalWrite(fanPin, HIGH);  // Turn on fan
  digitalWrite(ledPin, HIGH);  // Turn on LED
}

void resetSystem() {
  hazardDetected = false;
  digitalWrite(buzzer, LOW);   // Turn off buzzer
  servoMotor.write(0);         // Reset servo to default position
  digitalWrite(fanPin, LOW);   // Turn off fan
  digitalWrite(ledPin, LOW);   // Turn off LED
  lcd.clear();
  lcd.setCursor(0, 0);
  lcd.print("System Reset");
  delay(2000);
  lcd.clear();
}
