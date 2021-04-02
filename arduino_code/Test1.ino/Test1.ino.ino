#include <Wire.h>
#include "PublicVariables.h"
#include <splitFunction.h>
#include <stdlib.h>
#include "TempHumi.h"
#include "CurrentVoltage.h"
#include "WaterLevel.h"
#include "Nextion.h"
#include "rtcLibrary.h"
void setup() 
{
  Serial.begin(115200);
  Serial1.begin(115200);
  Serial2.begin(115200);
  Serial3.begin(57600);
  myRTC.updateTime();
  String TIME=String(myRTC.hours)+":"+String(myRTC.minutes)+":"+String(myRTC.seconds);
  String DATE=String(myRTC.dayofmonth)+"/"+String(myRTC.month)+"/"+String(myRTC.year);
  //serialToUno.sendMessageToUno("_System has restarted\n",WRITING);
  delay(5);
  dht.begin();
  Wire.begin();
  for (int i = 30; i <= 41; i++)
    pinMode(i, OUTPUT);
  pinMode(speaker, OUTPUT);
  pinMode(EDL,INPUT_PULLUP);
  pinMode(Motor,INPUT_PULLUP);
  pinMode(standbyButton,INPUT);
  default_statuse();
  nextion.sendCommand("vis n6,0");
  nextion.sendCommand("vis n16,0");
  createAmmeters(50.1);
  controlPower();
}
void loop() 
{
  delay(10);
  //sendTempHum();   
  delay(5);
  myRTC.updateTime();
  controlPower();
  dataSentToNextion();
  runs();
  readFromNextion();
  turnOnOff();
  checkAlarms();
  checkTimers();
  if(myRTC.hours==22 && night==true)
  {
    night=false;
    //serialToUno.sendMessageToUno("DimmerON",WRITING);
    delay(250);
    //serialToUno.sendMessageToUno(songsName[0],READING);
  }
  if(myRTC.hours==6 && night==false)
  {
    night=true;
    //serialToUno.sendMessageToUno("DimmerOFF",WRITING);
  }
}  
