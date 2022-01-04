#ifndef Ammeter_h
#define	Ammeter_h
#include "Arduino.h"
#define ON 1
#define OFF 0
class Ammeter
{
	public :
		Ammeter();
		void  init(int pin);
		static void calibrate(float powerFactor);
		float getPinPower();
		float getPinPower(int pin);
		int getPin();
		void disableAmmeter();
		void enableAmmeter();
		bool state;	
	private	:
		int pin;
		static float powerFactor;
		bool disabled=false;	
};
#endif
