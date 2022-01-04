#ifndef Timerr_h
#define Timerr_h
#include "Arduino.h"
class Timerr
{
	public :
		Timerr();
		void setTimer(long int num);
		bool timerReached();
		bool timerOnOFF();
		void turnOff();
		void turnOn();
		long int getTime();
		static void updateClock(int h,int m,int s);	
	private :
		long int timeToPass,second;
		static int rMinute,rHour,rSecond;
		int timerONOFF=0;
		long int time;
		bool timerExist;
};
#endif
