#ifndef	CurrentVoltage_H
#define	CurrentVoltage_H
#include <MeasurementTools.h>
#include "Nextion.h"
#include "TempHumi.h"
#include "rtcLibrary.h"
MeasurementTools  multimeter;
Ammeter myAmmeter;
//int pinPriority[3]={2,Amp_ref,Amp_wm};
//int restrictedRelays[3]={Relay_AC2,Relay_AC3,Relay_water_heater1};
void createAmmeters(float pF)
{
  Ammeter::calibrate(pF);
  for(int i=A0,j=0;i<=A8;i++,j++)
    multimeter.ammeters[j].init(i);
}
void defaultOn()                                      //DEFAULT ON
{
  int j=5;
  //        HIGH means ON
  for(int i=34;i<=38;i++)
  {
    T[j]=1;
    j++;
    digitalWrite(i,HIGH);
  }
}
void turnOffPin(int pin,float amp)
{
  //        HIGH means OFF
  
  int j=translateAtoD(pin);
  String TIME=String(myRTC.hours)+":"+String(myRTC.minutes)+":"+String(myRTC.seconds);
  String DATE=String(myRTC.dayofmonth)+"/"+String(myRTC.month)+"/"+String(myRTC.year);
  if(j>=30 && j<=38)
  {
    alert1Message="alert:1:"+String(j-29);
    runs();
    /*if(count==3)
    {
      currentTextBox++;
      if(currentTextBox==5)
        currentTextBox=0;
      count=0;
      logs="";
    }
    else
    {
      count++;
      logs+=TIME+" "+DATE+" "+names(pin)+" had crossed the limit! Amp :"+amp+"A.";
      nextion.sendData(displayLogs[currentTextBox],"txt",logs);
    }*/
    relayDown=true;
    //multimeter.ammeters[j-30].state=OFF;
    serialToUno.sendMessageToUno(String(j-29),READING);
    nextion.sendCommand("vis over,1");
    nextion.sendData("over","txt","Over Load");
    nextion.sendCommand("vis p0,1");
    Serial.println(j);
    digitalWrite(j,LOW);
    T[j-29]=0;
    pinsPoweredOff[0]=pinsPoweredOff[0]+1;
    pinsPoweredOff[pinsPoweredOff[0]]=j;
    String str="";
    delay(5);
    digitalWrite(speaker,HIGH);
    delay(1200);
    digitalWrite(speaker,LOW);
    if(j-29==3 || j-29==4)
    {
      heaterLastStatus="";
    }
    for(int i=30;i<=38;i++)
    {
      if(i!=j)
      {
        hidePins(i-29);
      }
    }
    for(int i=1;i<=pinsPoweredOff[0];i++)
    {
      showPins(pinsPoweredOff[i]-29);
    }
  }
  turnOnOff();
}
void controlPower()
{
  String TIME=String(myRTC.hours)+":"+String(myRTC.minutes)+":"+String(myRTC.seconds);
  String DATE=String(myRTC.dayofmonth)+"/"+String(myRTC.month)+"/"+String(myRTC.year);
  if(relayDown==true)
  {
    nextion.sendCommand("vis over,1");
    nextion.sendData("over","txt","Over Load");
    nextion.sendCommand("vis p0,1");
  }
  // LOW means On                  &&              HIGH means Off
  //          Power = EDL
  if(digitalRead(EDL)==LOW && digitalRead(Motor)==HIGH)
  {
    nextion.sendData("Moteur","pic",14);
    if(lastPowerSource!="EDL")
    {
      /*Serial3.print("#sw!At_"+TIME+"-#");
      Serial3.print("#sw!"+DATE+"_#");
      Serial3.write("#sw!Ejit Al Dawle\n#");
      Serial3.println("#S!EjitLD.wav#");*/
      alert2Message="alert:2:3";
      runs();
      serialToUno.sendMessageToUno("10",READING);
      //serialToUno.sendMessageToUno("EjitLD.wav",READING);
      delay(5);
    }
    if(lastPowerSource=="NONE" || lastPowerSource=="Motor")
    {
      defaultOn();
      lastPowerSource="EDL";
    }
    
    lastPowerSource="EDL";
    checkPowerEDL(limitAmp_EDL);
  }
  // LOW means On                  &&              HIGH means Off
  //           Power = MOTOR
  else if(digitalRead(EDL)==HIGH && digitalRead(Motor)==LOW)
  {
    nextion.sendData("Moteur","pic",15);
    if(lastPowerSource!="Motor")
    {
      alert2Message="alert:2:4";
      runs();
      serialToUno.sendMessageToUno("11",READING);
      //serialToUno.sendMessageToUno("EjaLM.wav",READING);
      delay(5);
    }
    if(lastPowerSource=="NONE")
    {
      lastPowerSource="Motor";
      onStatusSwitch(0);
    }
    lastPowerSource="Motor";
    checkPowerMotor(limitAmp_Motor);
  }
  // LOW means On                  &&              HIGH means Off
  //            Power = MOTOR
  else if(digitalRead(EDL)==LOW && digitalRead(Motor)==LOW)
  {
    checkPowerMotor(limitAmp_Motor);
  }
  else
  {
    if(lastPowerSource=="EDL")
    {
      alert2Message="alert:2:1";
      runs();
      serialToUno.sendMessageToUno("12",READING);
      //serialToUno.sendMessageToUno("Ra7itLD.wav",READING);
    }
    else if(lastPowerSource=="Motor")
    { 
      alert2Message="alert:2:2";
      runs();
      serialToUno.sendMessageToUno("13",READING);
      //serialToUno.sendMessageToUno("Ra7LM.wav",READING);
    }
    delay(5);  
    lastPowerSource="NONE";
    nextion.sendData("Moteur","pic",21);
    turnOffAll();
  }
}
void onStatusSwitch(int tm)
{
  disableOutput();
  //long int m=myRTC.minutes,s=myRTC.seconds,h=myRTC.hours,x,x1;
  bool enter=false;
  defaultON();
  controlPower();
  myRTC.updateTime();
  /*if(tm==0)
  {*/
    //splitTimerMessage(".0.on.3:M",'.');
    //long int m=myRTC.timers[0].getTime(),now;//=myRTC.minutes+myRTC.seconds+myRTC.hours+179,now;
    //nextion.sendData("timer","val",180);
    /*while(!myRTC.timers[0].timerReached())
    {
        myRTC.updateTime();
        //now=myRTC.minutes+myRTC.seconds+myRTC.hours;
        //nextion.sendData("timer","val",m-now);
        //Serial.println(m-now);
        dataSentToNextion();
        //runs();
        readFromNextion();
        if(digitalRead(Motor)==HIGH)
        {
          enter=true;
          break;
        }
    }
    if(enter==true)
    {
      controlPower();
    }
    else
    {*/
      T[9]=1;
      turnOnOff();
    //}
  /*}*/
  /*else
  {
    splitTimerMessage(".9.on.1:M",'.');
    while(!myRTC.timers[9].timerReached())
    {
        myRTC.updateTime();
        dataSentToNextion();
        turnOnOff();
        readFromNextion();
    }
  }*/
  //    Pending Testing      
  /*if(multimeter.getVoltage()>235)
  {
    onStatusSwitch(1);
  }*/
    //digitalWrite(Relay_ref,HIGH);
  //}
}
void turnOnPins()
{
  relayDown=false;
  int finish=pinsPoweredOff[0];
  nextion.sendCommand("vis over,0");
  nextion.sendCommand("vis p0,0");
  for(int i=1;i<=finish;i++)
  {
    if(pinsPoweredOff[i]!=30 && pinsPoweredOff[i]!=31 && pinsPoweredOff[i]!=32 && pinsPoweredOff[i]!=33)
    {
      //multimeter.ammeters[pinsPoweredOff[i]-30].state=ON;
      //digitalWrite(pinsPoweredOff[i],HIGH);
      T[pinsPoweredOff[i]-29]=1;
      turnOnOff();
      pinsPoweredOff[0]-=1;
    }
  }
  for(int i=1;i<=9;i++)
  {
    showPins(i);
  }
}
void defaultON()
{
  int j=5;
  for(int i=34;i<=36;i++)
  {
    T[j]=1;
    j++;
    //digitalWrite(i,HIGH);
  }
  turnOnOff();
}
void turnOffAll()
{
  int j=1;
  for(int i=30;i<=38;i++)
  {
    T[j]=0;
    j++;
    //digitalWrite(i,LOW);
    //multimeter.ammeters[i-30].state=OFF;
  }
  turnOnOff();
}
void disableOutput()
{
  String str;
  for(int i=0;i<2;i++)
  {
    str="tsw "+disabledButtons[i]+",0";
    nextion.sendCommand(str);
  }
}
bool getAmps()
{
  if(currentMeasured<3 && currentTime==(myRTC.seconds+myRTC.minutes+myRTC.hours))
  {
    currentMeasured++;
    return false;//multimeter.getTotalPower();
  }
  else if(currentMeasured>=3)
  {  
    currentMeasured=0;
    return true;
  }
}
void checkPowerMotor(float limit)
{
  int maxPowerPin; 
  float maxPower=0;
  bool found=false,entrance=false;
  disableOutput();
  checkHeaterTemperature("Motor");
  //          Pending Testing
  /*if(multimeter.getVoltage()>235)
  {
    onStatusSwitch(1);
  }*/
  for(int i=0;i<2;i++)
  {
    T[multimeter.restrictedRelays[i]-29]=0;
    digitalWrite(multimeter.restrictedRelays[i],LOW);
  }
  //          Option Added On 8/7/2018
  //if(multimeter.getTotalPower()>=limit)
  if(multimeter.getTotalPower()>=limit && getAmps())
  {
    Serial.println("First time");
    if(firstTime==true)
    {
      splitTimerMessage(".10.on.4:S",'.');
      //serialToUno.sendMessageToUno(songsName[0],READING);
      while(!myRTC.timers[10].timerReached())
      {
          myRTC.updateTime();
          dataSentToNextion();
          turnOnOff();
          //runs();
          readFromNextion();
      }
      firstTime=false;
    }
  }
  else //if(multimeter.getTotalPower()<limit)
  {
    
    firstTime=true;
  }
  //    End Of Option Added On 8/7/2018
  if(multimeter.getTotalPower()>=limit && firstTime==false)
  {
    Serial.println("Limit Reached");
    for(int i=0;i<4;i++)
    {
      //if(firstTime==false)
        //break;
      if(digitalRead(translateAtoD(multimeter.motorPowers[i]))==LOW)
      {
        continue;
      }
      else
      {
        float x=multimeter.ammeters[translateAtoD(multimeter.motorPowers[i])-30].getPinPower();
        if(x>maxPower)
        {
          maxPowerPin=multimeter.motorPowers[i];
          maxPower=x;  
          found=true; 
        }
      }
      delay(5);
      entrance=true;
    }
    /*if(firstTime==true)
      entrance=true;
    else
      entrance=false;*/
    if(found==true)
    {
      turnOffPin(maxPowerPin,maxPower);
      delay(500);
    }
  }
  if(multimeter.getTotalPower()>=limit /*&& entrance==true*/)
  {
    if(entrance==false)
      checkPowerMotor(limit);
    entrance=false;
    maxPower=0;
    float x;
    for(int j=1;j<=multimeter.pinPriority[0];j++)
    {
      x=myAmmeter.getPinPower(multimeter.pinPriority[j]);
      if(x>maxPower)
      {
        maxPowerPin=multimeter.pinPriority[j];
        maxPower=x;
      }
    }
    //if(firstTime==false)
    turnOffPin(maxPowerPin,maxPower);
  }
}
void checkPowerEDL(float limit)
{
  int maxPowerPin;
  float maxPower=0;
  bool found=false,entrance=false;
  enableOutput();
  checkHeaterTemperature("EDL");
  int pin;
  float x;
  //if(multimeter.getTotalPower()>=limit)
  if(multimeter.getTotalPower()>=limit && getAmps())
  {
    if(firstTime==true)
    {
      splitTimerMessage(".11.on.5:S",'.');
      while(!myRTC.timers[11].timerReached())
      {
          myRTC.updateTime();
          dataSentToNextion();
          turnOnOff();
          //runs();
          readFromNextion();
      }
      firstTime=false;
    }
  }
  else //if(multimeter.getTotalPower()<limit)
  {
    firstTime=true;
  }
  if(multimeter.getTotalPower()>=limit && firstTime==false)
  {
    entrance=true;
    for(int i=0;i<=6;i++)
    {
      if(T[i+1]==0)
      {
        continue;
      }
      pin=multimeter.ammeters[i].getPin();
      /*for(int j=1;j<=multimeter.pinPriority[0];j++)
      {
        if(pin==multimeter.pinPriority[j])
        {
          found=true;
          break;
        }
        else
          found=false;
      }
      if(found==true)
      {
        found=false;
        continue;
      }
      else
      {*/
        x=multimeter.ammeters[i].getPinPower();
        if(x>maxPower)
        {
          maxPower=x;
          maxPowerPin=pin;
        }
      //}
    }
    //if(firstTime==false)
    turnOffPin(maxPowerPin,maxPower);
  }
  if(multimeter.getTotalPower()>=limit /*&& entrance==true*/)
  {
    if(entrance==false)
      checkPowerEDL(limit);
    maxPower=0;
    entrance=false;
    for(int j=1;j<=multimeter.pinPriority[0];j++)
    {
      x=myAmmeter.getPinPower(multimeter.pinPriority[j]);
      if(x>maxPower)
      {
        maxPowerPin=multimeter.pinPriority[j];
        maxPower=x;
      }
    }
    //if(firstTime==false)
    turnOffPin(maxPowerPin,maxPower);
  }
}
void default_statuse()
{
  //T[i] = 0;
  for(int i=1;i<=9;i++)
  {
    //digitalWrite(i,HIGH);
    T[i]=0;
  }
  turnOnOff();
}
void turnOnOff()
{
  for(int k=1;k<=9;k++)
  {
    nextion.sendData(buttons_state[k],"val",T[k]);
    if(T[k]==0)
    {
      digitalWrite(29+k,LOW);
      multimeter.ammeters[k-1].state=OFF;
    }
    else
    {
       digitalWrite(29+k,HIGH);
       multimeter.ammeters[k-1].state=ON;
    }
  }
}
void setEDLLimit(String s)
{
  STRING string(s);
  String *ss=string.split('.');
  float limit,factor=1;
  limitAmp_EDL=ss[0].toInt();
  if(string.getLength()==2)
  {
    for(int i=0;i<ss[1].length();i++)
      factor*=0.1;
    limit=factor*ss[1].toInt();
    limitAmp_EDL+=limit;
    Serial.println("After : "+String(limitAmp_EDL));
  }
}
void setMotorLimit(String s)
{
  
  STRING string(s);
  String *ss=string.split('.');
  float limit,factor=1;
  limitAmp_Motor=ss[0].toInt();
  if(string.getLength()==2)
  {
    for(int i=0;i<ss[1].length();i++)
      factor*=0.1;
    limit=factor*ss[1].toInt();
    limitAmp_Motor+=limit;
    Serial.println("After : "+String(limitAmp_Motor));
  }
}
#endif
