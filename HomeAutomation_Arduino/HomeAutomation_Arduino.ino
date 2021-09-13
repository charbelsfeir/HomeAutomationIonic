#include <stdlib.h>
#include <Wire.h>
#include <splitFunction.h>
#include "public_variables.h"
#include "temp_humi.h"
#include "power_control.h"
#include "WaterLevel.h"
#include "nextion.h"
#include "rtcLibrary.h"

void setup()
{
  Serial.begin(115200);
  Wire.begin();
  NEXTION_SERIAL.begin(115200);
  // NEXTION_SERIAL.setTimeout(250);
  ESP_SERIAL.begin(115200);
  // ESP_SERIAL.setTimeout(1500);
  // NANO_SERIAL.begin(115200);
  // NANO_SERIAL.setTimeout(1500);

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
