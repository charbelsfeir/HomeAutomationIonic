#ifndef rtcLibrary_H
#define rtcLibrary_H
#include <virtuabotixRTC.h>
//#include <timer.h>
#include <alarm.h>
#include "ESP8266.h"
#include "temp_humi.h"
virtuabotixRTC myRTC(6, 7, 8); //RTC DS1302
void time_date(int m, int h, int dow, int dom, int mon, int y)
{
  myRTC.setDS1302Time(00, m, h, dow, dom, mon, y);
}
void setTime(int m, int h)
{
  myRTC.setDS1302Time(00, m, h, myRTC.dayofweek, myRTC.dayofmonth, myRTC.month, myRTC.year);
}
void setDate(int d, int m, int y)
{
  myRTC.setDS1302Time(myRTC.seconds, myRTC.minutes, myRTC.hours, myRTC.dayofweek, d, m, y);
}
long int setTimer(int h1, int m1, int s1, int seconds)
{
  return h1 * 3600 + m1 * 60 + s1 + seconds;
}
/*bool timerReached(int pin,long int x2)
{  
  long int x=myRTC.hours*3600+myRTC.minutes*60+myRTC.seconds;
  long int x3=x2+timer[pin-29];
  return (x==x3)?true:false;
}*/
/*void turnPinOnTimer(int pin,int timer,bool *x)
{
  while(!timerReached(pin,timer))
  {
    sendTempHum();
    myRTC.updateTime();
    dataSentToNextion();
    readFromWiFi();
    readFromNextion();
    if(digitalRead(Motor)==HIGH)
    {
      controlPower();
      *x=false;
      break;
    }
    *x=true;
  }
}*/
void adjustTimers(int pin, String state, int num, String timeUnit)
{
  myRTC.updateTime();
  if (timeUnit == "S")
    myRTC.timers[pin].setTimer(num);
  else if (timeUnit == "M")
    myRTC.timers[pin].setTimer(num * 60);
  else
    myRTC.timers[pin].setTimer(num * 3600);
  if (state == "on")
  {
    myRTC.timers[pin].turnOn();
  }
  else if (state == "off")
    myRTC.timers[pin].turnOff();
}

void translateTimerMessage(String strToSplit, char seperator)
{
  STRING string(strToSplit);
  String *s = string.split(seperator);
  STRING string1(s[string.getLength() - 1]);
  String *s1 = string1.split(':');
  for (int i = 0; i < string.getLength() - 2; i++)
    adjustTimers(s[i].toInt() - 1, s[string.getLength() - 2], s1[0].toInt(), s1[1]);
}
void checkTimers()
{
  for (int i = 0; i < 9; i++)
  {
    if (myRTC.timers[i].timerReached())
    {
      appliances_pins_status[i] = (myRTC.timers[i].timerOnOFF() == true) ? 1 : 0;
      turnOnOff();
    }
  }
}
String getTime()
{
  String s = "";
  s += myRTC.hours;
  s += ":";
  s += myRTC.minutes;
  s += ":";
  s += myRTC.seconds;
  return s;
}
String getDate()
{
  String s = "";
  s += myRTC.dayofmonth;
  s += "/";
  s += myRTC.month;
  s += "/";
  s += myRTC.year;
  return s;
}
void checkAlarms()
{
  for (int i = 0; i < 9; i++)
  {
    myRTC.updateTime();
    if (myRTC.alarms[i].alarmReached())
    {
      appliances_pins_status[i] = (myRTC.alarms[i].alarmOnOff() == true) ? 1 : 0;
      turnOnOff();
      break;
    }
  }
}
void adjustAlarm(String pin, String state, String Hour, String Minute)
{
  myRTC.updateTime();
  int pinNumber = pin.toInt() - 1;
  myRTC.alarms[pinNumber].setAlarm(Hour.toInt(), Minute.toInt());
  if (state == "on")
    myRTC.alarms[pinNumber].turnOn();
  else if (state == "off")
    myRTC.alarms[pinNumber].turnOff();
}
void translateAlarmMessage(String str, char seperator)
{
  STRING string(str);
  String *s = string.split(seperator);
  STRING string1(s[string.getLength() - 1]);
  String *s1 = string1.split(':');
  for (int i = 0; i < string.getLength() - 2; i++)
  {
    adjustAlarm(s[i], s[string.getLength() - 2], s1[0], s1[1]);
  }
}
void UpdateTime()
{
  myRTC.updateTime();
  currentTime = myRTC.seconds + myRTC.minutes * 60 + myRTC.hours * 3600;
}
#endif
//						Other FUNCTIONS