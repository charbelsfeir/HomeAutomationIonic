#include "Timerr.h"
Timerr::Timerr()
{
}
void Timerr::setTimer(long int num)
{
	second=num;
	timeToPass=Timerr::rHour*3600+Timerr::rMinute*60+Timerr::rSecond+second;
	turnOn();
}
bool Timerr::timerOnOFF()
{
	return (timerONOFF==1)?true:false;
}
bool Timerr::timerReached()
{
	long int x=Timerr::rHour*3600+Timerr::rMinute*60+Timerr::rSecond;
	if(x>=timeToPass && timerExist==true)
	{
		timerExist=false;
		return true;
	}
	return false;
}
void Timerr::turnOn()
{
	timerONOFF=1;
	timerExist=true;
}
void Timerr::turnOff()
{
	timerONOFF=0;
	timerExist=true;
}
int Timerr::rHour;
int Timerr::rMinute;
int Timerr::rSecond;
void Timerr::updateClock(int h,int m,int s)
{
	Timerr::rHour=h;
	Timerr::rMinute=m;
	Timerr::rSecond=s;
}
long int Timerr::getTime()
{
	return timeToPass;
}
