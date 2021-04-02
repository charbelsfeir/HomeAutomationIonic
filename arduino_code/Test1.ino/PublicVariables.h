#ifndef	PublicVariables_H
#define	PublicVariables_H
#include <ourNextion.h>
#include "WaterLevel.h"
//#include "rtcLibrary.h"
#include "ArduinoUno.h"
#define refTimer  2
#define DHTTYPE DHT11
ourNextion nextion(Serial1);
ArduinoUno  serialToUno(2);     // 2 = address of the slave
//ArduinoUno  serialToUno(Serial3,0.1);
WaterLevel  tankLevel(45,44,112,25);
//virtuabotixRTC myRTC(6, 7, 8);
//		Define ALL FUNCTIONS
//		rtcLibrary	
void time_date(int m, int h, int dow, int  dom, int mon, int y);
void setTime(int m,int h);
void setDate(int d,int m,int y);
long int setTimer(int h1,int m1,int s1,int seconds);
bool timerReached(int pin,long int x2),IRsensor=false;
void turnPinOnTimer(int pin,int timer,bool *x);
String getTime();
String getDate();
void adjustTimer(char c,int x,int pin);
void splitTimerMessage(String str,char seperator);
void checkAlarms();
void adjustAlarm(String pin,String state,String Hour,String Minute);
void splitAlarmMessage(String str,char seperator);
char convertStringToChar(String str,int i);
//			Current&Voltage Library
void createAmmeters(float pF);
void defaultOn();
void turnOffPin(int pin,float amp);
void controlPower();
void onStatusSwitch(int x);
void turnOnPins();
void defaultON();
void turnOffAll();
void disableOutput();
void checkPowerMotor(float limit);
void checkPowerEDL(float limit);
void default_statuse();
void turnOnOff();
//		NEXTION Library
void hidePins(int pin);
void showPins(int pin);
void enableOutput();
void readFromNextion();
void dataSentToNextion();
//		Temperature & Humidity Library
void setHeaterLimit(int limit);
int getHeaterTemp();
int getTankLevel();
void checkHeaterTemperature(String state);
void sendTempHum();
//			Other Functions
int translateAtoD(int pin);
//		END OF FUNCTIONS DEFINITIONS
int i=0,j,h,m,n=0,o=0,d,y;
char s,var;
// limit power reached
float limitAmp_Motor=10,limitAmp_EDL=15;
//xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx
const int Motor = 29, EDL = 28, speaker = 42, standbyButton = 43; //output pins
bool standbyButtonPressed=false,firstTime=true,relayDown=false,sent=false,currentDisplay=true,night=true;
long int currentTime;
#define ISPRESSED    digitalRead(standbyButton)
#define NOTPRESSED  !digitalRead(standbyButton)
// output pins for relays on EDL
const int Relay_AC2=30,Relay_AC3=31,Relay_water_heater1=32,Relay_water_heater2=33,Relay_lr_bath2=34,Relay_beds_bath1=35,Relay_k=36,Relay_wm=37,Relay_ref=38;
// input pins for ampermeter reading
const int Amp_AC2=A0,Amp_AC3=A1,Amp_water_heater1=A2,Amp_water_heater2=A3,Amp_lr_bath2=A4,Amp_beds_bath1=A5,Amp_k=A6,Amp_wm=A7,Amp_ref=A8;
int powerTimer[10];
String alert1Message="",alert2Message="",alert3Message="";
// output pins for Relays on MOTOR
String disabledButtons[3]={"bt0","bt1","bt2"},lastPowerSource="NONE",heaterLastStatus="";
String buttons_name[7]={"sc1","sc2","sc3","sc4","sc5","sc6","sc7"};
String buttons_state[10]={"","bt0","bt1","bt2","bt3","bt4","bt5","bt6","bt7","bt8"};
int T[13]={0,0,0,0,0,0,0,0,0,0,0,0,0},pinsPoweredOff[10]={0};
String textBoxes[9]={"n7","n8","n10","n9","n13","n14","n15","n11","n12"};
String songsName[2]={"_10pm.wav",""};
float volt,power;
int currentMeasured=0;
const int voltageLevel=A9;      //voltage measure
int limitHeaterTemp=40,tank,refControl=0,count=0,currentTextBox=0,heaterTemperature=0,houseTemperature=0;
//	Input Pins
int heaterTemp=A10;
//long int timer[10]{0,15,0,0,0,0,0,0,0,150};
String str="",logs,displayLogs[5]={"logsDisplayed1","logsDisplayed2","logsDisplayed3","logsDisplayed4","logsDisplayed5"};
int clientsConnected=0;
//        Libraries
#include "ESP8266.h"
//		Public FUNCTIONS
int cToi(char c)
{
  switch(c)
  {
  	case '1':
  		return 1;
  	case '2':
  		return 2;
  	case '3':
  		return 3;
  	case '4':
  		return 4;
  	case '5':
  		return 5;
  	case '6':
  		return 6;
  	case '7':
  		return 7;
  	case '8':
  		return 8;
  	case '9':
  		return 9;
  	default :
  		return -1;
  }
}
char convertStringToChar(String str,int i)
{
  char c=str.c_str()[i];
  return c;
}
int translateAtoD(int pin)
{
  switch(pin)
  {
    case A0:
      return 30;
    case A1:
      return 31;
    case A2:
      return 32;
    case A3:
      return 33;
    case A4:
      return 34;
    case A5:
      return 35;
    case A6:
      return 36;
    case A7:
      return 37;
    case A8:
      return 38;
    default : return -1;
  }
}
String names(int pin)
{
  switch(pin)
  {
    case A0:
      return "AC9";
    case A1:
      return "AC12";
    case A2:
      return "Heater E";
    case A3:
      return "Heater M";
    case A4:
      return "Living Room";
    case A5:
      return "Beds";
    case A6:
      return "Kitchen";
    case A7:
      return "Washer";
    case A8:
      return "Refrigerator";
    default: return "";
  }
}
void clearSerialBuffer(Stream &m_serialPort)
{
  while(m_serialPort.available())
  {
    char t=m_serialPort.read();
  }
}
#endif
