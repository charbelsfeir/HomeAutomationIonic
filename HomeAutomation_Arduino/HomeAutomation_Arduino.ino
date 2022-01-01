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

long lastTimeMsgPrinted;

void setup()
{
  Serial.begin(115200);
  Wire.begin();
  NEXTION_SERIAL.begin(115200);
  // NEXTION_SERIAL.setTimeout(250);
  ESP_SERIAL.begin(115200);
  matrix.begin();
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
  pinMode(Edl_In_Pin, INPUT_PULLUP);
  pinMode(Motor_In_Pin, INPUT_PULLUP);
  // pinMode(Solar_In_Pin, INPUT);
  pinMode(standByButton, INPUT);
  turnOffAll();
  nextion.sendCommand("vis n6,0");
  nextion.sendCommand("vis n16,0");
  createAmmeters(50.1);
  lastTimeMsgPrinted = millis();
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
  if (isFirstTimeToPrint && isSomethingToWrite)
  {
    isFirstTimeToPrint = false;
    lastTimeMsgPrinted = millis();
  }
  if (isSomethingToWrite && millis() - lastTimeMsgPrinted > 5000)
  {
    isSomethingToWrite = false;
    isSomethingWrong = false;
    isFirstTimeToPrint = true;
    strcmp(lcdMessages, "");
  }
  printInPlace(lcdMessageToPrint, colors[0], 4);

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
