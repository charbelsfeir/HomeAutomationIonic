//				Temperature and Humidity and Tank Level Library
#ifndef	TempHumi_H
#define	TempHumi_H
#include <DHT.h>
DHT dht(4, DHTTYPE);  //sensor DHT11
#include "Nextion.h"

void setHeaterLimit(int limit)
{
  limitHeaterTemp=limit;
}
int getHeaterTemp()
{
//  analogReadResolution(10); 
  return analogRead(heaterTemp) *1.02;
}
void sendTempHum()
{
  int temper=dht.readTemperature(false)-1,humi=dht.readHumidity()+5;
  Serial2.print("#T.");
  Serial2.print(temper);
  Serial2.print('#');
  delay(5);
  Serial2.print("#H.");
  Serial2.print(humi);
  Serial2.print('#');
  Serial2.print("#t.");
  Serial2.print(getHeaterTemp());
  Serial2.print('#');
}
/*int getTankLevel()
{
  int i=map(analogRead(tankLevel), 0,1024, 0, 100);
  if(i==0)
    nextion.sendData("over","txt","Change Tank");
  return i;
}*/
void checkHeaterTemperature(String state)
{
  int temp=getHeaterTemp();
  if(temp>=limitHeaterTemp)
  {
    if(digitalRead(Relay_water_heater2)==HIGH)
    {
      heaterLastStatus="ON2";
      digitalWrite(Relay_water_heater2,LOW);
      T[4]=0;
    }
    else if(digitalRead(Relay_water_heater1)==HIGH)
    {
      heaterLastStatus="ON1";
      digitalWrite(Relay_water_heater1,LOW);
      T[3]=0;
    }
    else 
    {
      heaterLastStatus="";
    }
  }
  else if(temp<limitHeaterTemp-10)
  {
    if(heaterLastStatus=="ON2")
    {
      heaterLastStatus="";
      digitalWrite(Relay_water_heater2,HIGH);
      T[4]=1;
    }
    else if(heaterLastStatus=="ON1")
    {
      heaterLastStatus="";
      digitalWrite(Relay_water_heater1,HIGH);
      T[3]=1;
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
