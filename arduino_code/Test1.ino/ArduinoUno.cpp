#include "ArduinoUno.h"
#include <Wire.h>
#include <splitFunction.h>
String filesName[14]={"","1","2","3","4","5","6","7","8","9","10","11","12","13"};     //    10 = Ejit el dawle  -   11 = Eja el moteur  -   12 = Ra7it el dawle   -  13 = Ra7 el mpteur
//String filesName[10]={"","Ta2AC9.wav","Ta2AC12.wav","Ta2HD.wav","Ta2HM.wav","Ta2LR.wav","Ta2Beds.wav","Ta2Kit.wav","Ta2WM.wav","Ta2LRef.wav"};  //Audio files store on arduino uno
ArduinoUno::ArduinoUno(int adr)
{
  address=adr;
}
/*ArduinoUno::ArduinoUno(Stream &stream, float sec)
    : serial_(stream)
    , timeout(sec*1000000)
    {
  }*/
void ArduinoUno::sendMessageToUno(String i,String state)
{
  //Wire.beginTransmission(address);
  String msg=i;
  serial_.print(msg);
  //Wire.print(msg);
  //Wire.endTransmission();
}
/*void ArduinoUno::sendMessageToUno(String message,String state)
{
	acknowledgment=0;
	messageSent=message;
  String s;
	serial_.print("#"+state+"!"+messageSent+"#");
	resetTime();
  //Serial.println("HERE");
	while(acknowledgment==0 && timeOut()==false)
	{
		readUnoMessage();
    s=messageReceived;
    Serial.println(messageReceived);
		if(messageReceived=="ok")
		{
			acknowledgment=1;
     
      //Serial.println("OK");
      messageReceived="";
      break;
		}
		else if(messageReceived=="bad")
		{
      
			clearBuffer();
			delayMicroseconds(10);
			serial_.print("#"+state+"!"+messageSent+"#");
      messageReceived="";
		}
	}
	if(timeOut()==true)
  {
		sendMessageToUno(message,state);
    
  }
}*/
/*void ArduinoUno::clearBuffer()
{
	while(serial_.available())
		char t=serial_.read();
}
void ArduinoUno::readUnoMessage()
{
	if(serial_.available())
	{
		if((char)serial_.read()=='#')
		{
			String str;
			char c;
			resetTime();
			while((c=(char)serial_.read())!='#' && timeOut()==false)
			{
				str+=c;
			}
			messageReceived=str;
		}
	}
}
bool ArduinoUno::timeOut()
{
	if(timeElapsed>=timeout)
	{
		return true;
	}
	else
	{
		timeElapsed++;
		delayMicroseconds(1);
    return false;
	}
}
void ArduinoUno::resetTime()
{
	timeElapsed=0;
}*/
