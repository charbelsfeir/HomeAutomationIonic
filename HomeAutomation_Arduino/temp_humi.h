//				Temperature and Humidity and Tank Level Library
#ifndef temp_humi_H
#define temp_humi_H
#include <DHT.h>
DHT dht(4, DHTTYPE); //sensor DHT11
#include "nextion.h"

void setHeaterLimit(int limit)
{
  heaterTempLimit = limit;
}
int getHeaterTemp()
{
  return analogRead(heaterTempPin) * 1.02;
}
void checkHeaterTemperature()
{
  int temp = getHeaterTemp();
  if (temp >= heaterTempLimit)
  {
    if (digitalRead(Relay_water_heater2) == HIGH)
    {
      heaterMotorLastStatus = HEATER_ON;
      digitalWrite(Relay_water_heater2, LOW);
      appliances_pins_status[3] = 0;
    }
    else if (digitalRead(Relay_water_heater1) == HIGH)
    {
      heaterEdlLastStatus = HEATER_ON;
      digitalWrite(Relay_water_heater1, LOW);
      appliances_pins_status[2] = 0;
    }
    else
    {
      heaterEdlLastStatus = HEATER_OFF;
      heaterMotorLastStatus = HEATER_OFF;
    }
  }
  else if (temp < heaterTempLimit - 10)
  {
    if (heaterMotorLastStatus)
    {
      heaterMotorLastStatus = HEATER_ON;
      digitalWrite(Relay_water_heater2, HIGH);
      appliances_pins_status[3] = 1;
    }
    else if (heaterEdlLastStatus)
    {
      heaterEdlLastStatus = HEATER_ON;
      digitalWrite(Relay_water_heater1, HIGH);
      appliances_pins_status[2] = 1;
    }
  }
  /*if(digitalRead(Relay_water_heater2)==HIGH && temp>=limitHeaterTemp)
  {
    heaterLastStatus="ON2";
    digitalWrite(Relay_water_heater2,LOW);
    alert3Message="alert:3:1";
    T[4]=0;
  }
  if(state=="EDL" && digitalRead(Relay_water_heater1)==HIGH && temp>=limitHeaterTemp)
  {
    heaterLastStatus="ON1";
    digitalWrite(Relay_water_heater1,LOW);
    alert3Message="alert:3:1";
    T[3]=0;
  }
  if(state=="EDL" && digitalRead(Relay_water_heater1)==LOW && heaterLastStatus=="ON1" && temp<=limitHeaterTemp-10)
  {
    digitalWrite(Relay_water_heater1,HIGH);
    T[3]=1;
  }
  if(digitalRead(Relay_water_heater2)==LOW && heaterLastStatus=="ON2" && temp<=limitHeaterTemp-10)
  {
    digitalWrite(Relay_water_heater2,HIGH);
    T[4]=1;
  }*/
}
#endif
