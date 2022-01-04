#include "alarm.h"
int alarm::rHour;
int alarm::rMinute;
alarm::alarm()
{
}
void alarm::setAlarm(int h,int m)
{
	hour=h;
	minute=m;
	time=hour*3600+minute*60;
	turnOn();
}
bool alarm::alarmReached()
{
	long int x=alarm::rHour*3600+alarm::rMinute*60;
	if(x>=time && alarmExist==true)
	{
		alarmExist=false;
		return true;
	}
	return false;
}
bool alarm::alarmOnOff()
{
	return (alarmONOFF==1)?true:false;
}
void alarm::turnOn()
{
	alarmONOFF=1;
	alarmExist=true;
}
void alarm::turnOff()
{
	alarmONOFF=0;
	alarmExist=true;
}
void alarm::updateClock(int h,int m)
{
	alarm::rHour=h;
	alarm::rMinute=m;
}
