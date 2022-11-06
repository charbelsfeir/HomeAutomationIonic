#include <Ammeter.h>
#include <WaterLevel.h>
#include <MeasurementTools.h>
#include <DHT.h>
#include <virtuabotixRTC.h>
#include <string.h>
// #include <PZEM004Tv30.h>
#include "led_lcd.h"
#define EDL_PIN 28
#define MOTOR_PIN 29
#define SOLAR_STATE 0
#define MOTOR_STATE 1
#define EDL_STATE 2
//#define PZEM_RX_PIN 16
//#define PZEM_TX_PIN 17
#define VOLTAGE_PIN A9
#define HEATER_PIN A10
uint8_t out_pins[10] = {30, 31, 32, 33, 34, 35, 36, 37, 38, 39};
uint8_t in_pins[9] = {A0, A1, A2, A3, A4, A5, A6, A7, A8};
uint8_t elecState = SOLAR_STATE;
uint8_t message_fields[2];

// PZEM004Tv30(SERIAL_PORT_HARDWARE3);
// PZEM004Tv30 pzem;
int houseTemp, heaterTemp, tankLevel, voltage;

String message_received = "";

WaterLevel tank(45, 44, 112, 25);
DHT dht(4, DHT11);
MeasurementTools multimeter;
Ammeter myAmmeter;
virtuabotixRTC myRTC(6, 7, 8);
// PZEM004Tv30 pzem(Serial3);

char c;

void createAmmeters(float pF)
{
  Ammeter::calibrate(pF);
  for (int i = A0, j = 0; i <= A8; i++, j++)
    multimeter.ammeters[j].init(i);
}

int getHeaterTemp()
{
  return analogRead(HEATER_PIN) * 1.02;
}
int getVoltage()
{
  return (analogRead(VOLTAGE_PIN) * 0.00488) * 198;
}

/*int getPinNumber(int number)
  {
  return 1/(log(2)/log(number));
  }*/

int getPinNumber(int number)
{
  if (number == 0)
    return 0;
  else if (number == 2)
    return 1;
  else
    return 1 + getPinNumber(number - 2);
}

uint8_t ctoi(int charNumber)
{
  return charNumber - '0';
}

void turnPin(uint8_t pin, uint8_t state)
{
  digitalWrite(out_pins[pin], state);
  multimeter.ammeters[pin].state = state;
}

void sendData()
{
  String content = "!{\"Current\":[";
  /*content += "\"AC9\":" + String(multimeter.ammeters[0].getPinPower()) + ",";
    content += "\"AC12\":" + String(multimeter.ammeters[1].getPinPower()) + ",";
    content += "\"HeaterE\":" + String(multimeter.ammeters[2].getPinPower()) + ",";
    content += "\"HeaterM\":" + String(multimeter.ammeters[3].getPinPower()) + ",";
    content += "\"Livingroom\":" + String(multimeter.ammeters[4].getPinPower()) + ",";
    content += "\"Beds\":" + String(multimeter.ammeters[5].getPinPower()) + ",";
    content += "\"Kitchen\":" + String(multimeter.ammeters[6].getPinPower()) + ",";
    content += "\"Washer\":" + String(multimeter.ammeters[7].getPinPower()) + ",";
    content += "\"Refrigerator\":" + String(multimeter.ammeters[8].getPinPower()) + "},";*/

  content += String(multimeter.ammeters[0].getPinPower()) + ",";
  content += String(multimeter.ammeters[1].getPinPower()) + ",";
  content += String(multimeter.ammeters[2].getPinPower()) + ",";
  content += String(multimeter.ammeters[3].getPinPower()) + ",";
  content += String(multimeter.ammeters[4].getPinPower()) + ",";
  content += String(multimeter.ammeters[5].getPinPower()) + ",";
  content += String(multimeter.ammeters[6].getPinPower()) + ",";
  content += String(multimeter.ammeters[7].getPinPower()) + ",";
  content += String(multimeter.ammeters[8].getPinPower()) + ",";
  content += String(0) + "],";
  content += "\"HouseTemp\":" + String(houseTemp) + ",";
  content += "\"HeaterTemp\":" + String(heaterTemp) + ",";
  content += "\"WaterLevel\":" + String(tankLevel) + ",";
  // content += "\"Water\":" + String(pzem.current()) + ",";
  content += "\"ElecState\":" + String(elecState) + "}";
  // content += "\"Voltage\":" + String(voltage) + "}";

  // content += "\"Voltage\":" + String(pzem.voltage()) + ",";

  // content += "\"Power\":" + String(pzem.power()) + ",";
  // content += "\"TotalAmp\":" + String(pzem.current()) + ",";
  // content += "\"Energy\":" + String(pzem.energy()) + "}";
  // Serial2.println(content);
  Serial.println(content);
}

void processReceviedMessage(uint8_t receivedNumber)
{
  // Serial2.print(receivedNumber[0]);Serial.print('\t');Serial.println(receivedNumber[1]);
  //   int finalNumber = receivedNumber[0]+receivedNumber[1];
  if (receivedNumber % 2 == 0)
  {
    int x = getPinNumber(receivedNumber);
    //    Serial2.println(x);
    turnPin(getPinNumber(receivedNumber), 1);
  }
  else
  {
    int x = getPinNumber(receivedNumber - 1);
    //    Serial2.println(x);
    turnPin(getPinNumber(receivedNumber - 1), 0);
  }
}

void setTime(int h, int m)
{
  myRTC.setDS1302Time(00, m, h, myRTC.dayofweek, myRTC.dayofmonth, myRTC.month, myRTC.year);
}
void setDate(int d, int m, int y)
{
  myRTC.setDS1302Time(myRTC.seconds, myRTC.minutes, myRTC.hours, myRTC.dayofweek, d, m, y);
}

void displayTime()
{
  char lcdMessageToPrint[6];
  strcpy(lcdMessageToPrint, ((myRTC.hours <= 9 ? "0" + String(myRTC.hours) : String(myRTC.hours)) + ":" + (myRTC.minutes <= 9 ? "0" + String(myRTC.minutes) : String(myRTC.minutes))).c_str());
  //  Serial2.print("Time: ");
  //  Serial2.println(lcdMessageToPrint);
  // Serial.print("Time: ");Serial.println(lcdMessageToPrint);
  //  Serial.print(myRTC.hours); Serial.print(":");Serial.println(myRTC.minutes);
  // Serial.println(((myRTC.hours <= 9 ? "0" + String(myRTC.hours) : String(myRTC.hours)) + ":" + (myRTC.minutes <= 9 ? "0" + String(myRTC.minutes) : String(myRTC.minutes))).c_str());
  printString(lcdMessageToPrint, 2, 0, 0);
}

void setup()
{
  Serial.begin(115200, SERIAL_8O1);
  // Serial3.begin(115200);
  //  Serial3.begin(9600);
  //  analogReadResolution(8);
  // Serial.begin(115200, Serial.Mode_8E1);
  // Serial2.begin(115200, SERIAL_8E2);
  //  Serial2.begin(115200);
  for (int i = 0; i <= sizeof(out_pins) / sizeof(int8_t); i++)
  {
    pinMode(out_pins[i], OUTPUT);
    // digitalWrite(out_pins[i], LOW);
  }
  pinMode(EDL_PIN, INPUT_PULLUP);
  pinMode(MOTOR_PIN, INPUT_PULLUP);
  matrix.begin();
  matrix.setPin(LCD_PIN);
  //  matrix.setTextWrap(false);
  matrix.setBrightness(15);
  matrix.setTextColor(colors[0]);
  setDate(9, 4, 2022);
  setTime(11, 22);
  createAmmeters(33.1);
}

void loop()
{
  myRTC.updateTime();

  while (Serial.available())
  {
    c = (char)Serial.read();
    if (c == '!')
    {
      // message_received = "";
      //      Serial2.println("Message Received");
      uint8_t numberReceived = 255; //[2]={50, 50};
      uint8_t idx = 0;
      while ((c = (char)Serial.read()) != '@')
      {
        numberReceived = c;
        //        Serial2.println((uint8_t)c);
        break;
        //              ++idx;
        //              if(idx==2)
        //                break;
        // numberRecevied = c;//message_received += c;
        // break;
      }
      // Serial.println(numberRecevied);
      if (numberReceived != 255)
      {
        processReceviedMessage(numberReceived); // message_fields[0] = ctoi(message_received[0]);
                                                //        Serial2.println();
      }
      // message_fields[1] = ctoi(message_received[2]);
      // turnPin(message_fields[0], message_fields[1]);
    }

    else if (c == '(')
    {
      int dateElements[3];
      String element = "";
      uint8_t idx = 0;
      while ((c = (char)Serial.read()) != ')')
      {
        if (c == '/')
        {
          dateElements[idx] = element.toInt();
          element = "";
          idx++;
          continue;
        }
        element += c;
      }
      dateElements[2] = element.toInt();
      if (idx == 2)
      {
        setDate(dateElements[0], dateElements[1], dateElements[2]);
      }
    }
    else if (c == '$')
    {
      int timeElements[2];
      String element = "";
      uint8_t idx = 0;
      while ((c = (char)Serial.read()) != '#')
      {
        if (c == ':')
        {
          timeElements[idx] = element.toInt();
          element = "";
          idx++;
          continue;
        }
        element += c;
      }
      timeElements[1] = element.toInt();
      if (idx == 1)
      {
        setTime(timeElements[0], timeElements[1]);
      }
    }
  }
  if (digitalRead(EDL_PIN) == LOW)
  {
    elecState = EDL_STATE;
  }
  else if (digitalRead(MOTOR_PIN) == LOW)
  {
    elecState = MOTOR_STATE;
  }
  else
  {
    elecState = SOLAR_STATE;
  }
  houseTemp = (int)dht.readTemperature(false);
  heaterTemp = getHeaterTemp();
  //  voltage = multimeter.getVoltage();
  tankLevel = tank.getWaterLevel();
  sendData();
  // getdata();
  // printString("hi", 2, 0, 0);
  displayTime();
  delay(275);
}
