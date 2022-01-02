#include <stdlib.h>
#include <Wire.h>
#include <string.h>
#include <splitFunction.h>
#include "public_variables.h"
#include "temp_humi.h"
#include "power_control.h"
#include "WaterLevel.h"
#include "nextion.h"
#include "rtcLibrary.h"
#include "led_lcd.h"

long lastTimeMsgPrinted, blinkingTime, buzzerTime, currentMillis;

void setup()
{
  Serial.begin(115200);
  //  Wire.begin();
  NEXTION_SERIAL.begin(115200);
  // NEXTION_SERIAL.setTimeout(250);
  ESP_SERIAL.begin(115200);
  matrix.begin();
  matrix.setPin(LCD_PIN);
  //  matrix.setTextWrap(false);
  matrix.setBrightness(15);
  matrix.setTextColor(colors[0]);

  myRTC.updateTime();
  // heartbeatTime = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
  String TIME = String(myRTC.hours) + ":" + String(myRTC.minutes) + ":" + String(myRTC.seconds);
  String DATE = String(myRTC.dayofmonth) + "/" + String(myRTC.month) + "/" + String(myRTC.year);
  delay(5);
  for (int pinNUmber = 30; pinNUmber <= 41; pinNUmber++)
    pinMode(pinNUmber, OUTPUT);
  pinMode(buzzerPin, OUTPUT);
  pinMode(Edl_In_Pin, INPUT_PULLUP);
  pinMode(Motor_In_Pin, INPUT_PULLUP);
  // pinMode(Solar_In_Pin, INPUT);
  pinMode(standByButton, INPUT);
  turnOffAll();
  nextion.sendCommand("vis n6,0");
  nextion.sendCommand("vis n16,0");
  createAmmeters(50.1);
  lastTimeMsgPrinted = millis();
  isBlinking = true;
  blinkingTime = millis();
}

void loop()
{
  // Serial.println("Loop is working");
  myRTC.updateTime();
  controlPower();
  dataSentToNextion();
  runs();
  readFromNextion();
  turnOnOff();
  checkAlarms();
  checkTimers();
  /*if(isFirstTimeBlinking)
    {
    isFirstTimeBlinking = false;
    isBlinking = true;
    blinkingTime = millis();
    }*/
  currentMillis = millis();
  if (isSomethingToWrite)
  {
    if (!isBuzzerOn)
    {
      buzzerTime = currentMillis;
      isBuzzerOn = true;
      digitalWrite(buzzerPin, HIGH);
    }
    else if (isBuzzerOn && currentMillis - buzzerTime > BUZZER_TIME)
    {
      digitalWrite(buzzerPin, LOW);
    }
    if (isBlinking && currentMillis - blinkingTime > BLINKING_TIME)
    {
      isBlinking = false;
      blinkingTime = currentMillis;
      Serial.println("LCD OFF");
    }
    else if (!isBlinking && currentMillis - blinkingTime > BLINKING_TIME - 50)
    {
      isBlinking = true;
      blinkingTime = currentMillis;
      Serial.println("LCD ON");
      //isFirstTimeBlinking = true;
    }
    printInPlace(lcdMessageToPrint, 0, 1);
  }

  if (isFirstTimeToPrint && isSomethingToWrite)
  {
    isFirstTimeToPrint = false;
    lastTimeMsgPrinted = currentMillis;
  }
  if (isSomethingToWrite && currentMillis - lastTimeMsgPrinted > 5000)
  {
    isSomethingToWrite = false;
    isSomethingWrong = false;
    isFirstTimeToPrint = true;
    strcpy(lcdMessageToPrint, "");
  }
  else if (!isSomethingToWrite)
  {
    strcpy(lcdMessageToPrint, ((myRTC.hours <= 9 ? "0" + String(myRTC.hours) : String(myRTC.hours)) + ":" + (myRTC.minutes <= 9 ? "0" + String(myRTC.minutes) : String(myRTC.minutes))).c_str());
    printString(lcdMessageToPrint, 2, 0, 0);
    isSomethingWrong = false;
    isBuzzerOn = false;
    //Serial.println(lcdMessageToPrint);
  }
  //  else {
  //    printInPlace(lcdMessageToPrint, 0, 1);
  //    // Serial.println("Here");
  //  }
  // if (!isToSendHeartbeat)
  // {
  //   heartbeatTime = true;
  // }
  // if (myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours - heartbeatTime > 2)
  // {
  //   Serial.println("Sent to Nano heartbeat");
  //   heartbeatTime = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
  //   sendMessageToNano("#Heartbeat!");
  // }
}