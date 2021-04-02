#include <LiquidCrystal_I2C.h>
#include <Wire.h>
#include <Ultrasonic.h>
#include <DHT.h>
// DHT dht(4, DHTTYPE);
const short int Motor = 29, EDL = 28;
const short int IRSensorPin = 43, voltagePin = 63, heaterPin = 64;
// const short int msg.substr(5, msg.length())
bool pins_status[] = {false, false, false, false, false, false, false, false, false};
LiquidCrystal_I2C lcd = LiquidCrystal_I2C(0x3f, 16, 2);
Ultrasonic tank(45, 44);
void setup()
{
  tank.init();
  lcd.init();
  lcd.backlight();
  lcd.setCursor(0, 0);
  lcd.print("Hello");
  Serial.begin(115200);
  Serial.setTimeout(500);
  for (int x = 30; x <= 38; x++)
    pinMode(x, OUTPUT);
  for (int x = 54; x <= 62; x++)
    pinMode(x, INPUT);
  pinMode(IRSensorPin, INPUT_PULLUP);
  pinMode(voltagePin, INPUT);
  pinMode(Motor, INPUT);
  pinMode(EDL, INPUT);
  pinMode(heaterPin, INPUT);
  attachInterrupt(digitalPinToInterrupt(IRSensorPin), wakeup, CHANGE);
}

void sendHeaterTemperature()
{
  float heaterTemp = analogRead(heaterPin) * 1.02;
  Serial.print("heater:");
  Serial.println(heaterPin);
  // int temper=dht.readTemperature(false)-1,humi=dht.readHumidity()+5;
}

void sendHouseTempHumid()
{
  //int temper=dht.readTemperature(false)-1,humi=dht.readHumidity()+5;
  //Serial.print("temp:");Serial.println(temper);
  //Serial.print("humi:");Serial.println(humi);
}

void sendAcknowledgement()
{
  Serial.println("OK");
}

void sendPowerSourceStatus()
{
  if (digitalRead(EDL) == LOW && digitalRead(Motor) == HIGH)
  {
    Serial.println("power:EDL");
  }
  else if (digitalRead(EDL) == HIGH && digitalRead(Motor) == LOW)
  {
    Serial.println("power:Motor");
  }
  else if (digitalRead(EDL) == LOW && digitalRead(Motor) == LOW)
  {
    Serial.println("power:Motor");
  }
  else
  {
    Serial.println("power:Nopower");
  }
}

void sendPowerValue(int pin)
{
  Serial.println("amps:" + String(pin) + ":" + String((analogRead(pin) * 24.1) / 1024));
}

void turnOnOff(int pin, bool state)
{
  if (state)
  {
    digitalWrite(pin, HIGH);
    pins_status[pin - 30] = true;
  }
  else
  {
    digitalWrite(pin, LOW);
    pins_status[pin - 30] = false;
  }
}

int sendVoltageValue()
{
  Serial.println("volts:" + String((int)(analogRead(voltagePin) * 0.00488) * 197));
}

void wakeup()
{
  Serial.println("wakeup");
}

void sendWaterDistance()
{
  Serial.print("tank:");
  Serial.println(tank.getDistanceByCm());
}

String data = "";
char c;

void loop()
{
  if (Serial.available())
  {
    data = "";
    int i = 0;
    lcd.setCursor(i, 0);
    lcd.print("Serial");
    while ((c = (char)Serial.read()) != '\n')
    {
      if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ':')
      {
        data += c;
        lcd.setCursor(i, 0);
        lcd.print(c);
        i++;
      }
    }
    if (data.startsWith("IO:"))
    {
      int pin = data.substring(3, 5).toInt();
      bool state;
      if (data.substring(6) == "ON")
      {
        turnOnOff(pin, true);
      }
      else if (data.substring(6) == "OFF")
        turnOnOff(pin, false);
    }
    /*else if(data=="volt")
    {
      sendAcknowledgement();
    }*/
  }

  for (int in = 54; in <= 62; in++)
  {
    if (pins_status[in - 54])
      sendPowerValue(in);
  }
  sendPowerSourceStatus();
  sendVoltageValue();
  sendHeaterTemperature();
  sendWaterDistance();
  delay(250);
}
