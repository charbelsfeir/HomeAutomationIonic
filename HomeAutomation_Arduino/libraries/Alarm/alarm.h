#ifndef alarm_h
#define alarm_h
#include "Arduino.h"
class alarm
{
	public :
		alarm();
		void setAlarm(int h,int m);
		bool alarmReached();
		bool alarmOnOff();
		void turnOff();
		void turnOn();
		static void updateClock(int h,int m);
	private :
		int minute,hour;
		static int rMinute,rHour;
		int alarmONOFF;
		long int time;
		bool alarmExist;
};
#endif
