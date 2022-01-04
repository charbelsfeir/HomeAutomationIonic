#ifndef MeasurementTools_h
#define MeasurementTools_h
#include "Arduino.h"
#include <Ammeter.h>
class MeasurementTools
{
public:
	MeasurementTools();
	float getTotalPower();
	float getSpecificPower(String);
	int getVoltage();
	int getWatt();
	int motorPowers[6] = {A3, A4, A5, A6, A7, A8};
	int restrictedRelays[2] = {31, 32};
	int pinPriority[6] = {2, A7, A8};
	Ammeter ammeters[9];

private:
	int numberOfAmmeters;
};
#endif
