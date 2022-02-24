#ifndef WaterLevel_H
#define WaterLevel_H
#include "Arduino.h"
//#define maxHeight 120
class WaterLevel
{
public:
	WaterLevel(int echo, int trig, int highestLevel, int lowestLevel);
	// int getWaterLevel(void (*otherFunction)());
	int getWaterLevel();
	// bool levelWarning();
	float getVoidDistance();
	bool sendWarning = false;

private:
	int echo, trig, highestLevel, lowestLevel;
	void init();
	float waterLevel;
	float literPerCm;
	// int maxLiter;
};
#endif
