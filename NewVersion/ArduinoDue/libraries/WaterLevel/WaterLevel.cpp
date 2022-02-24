#include "WaterLevel.h"
WaterLevel::WaterLevel(int echos, int trigs, int high, int low)
{
	echo = echos;
	trig = trigs;
	highestLevel = high;
	lowestLevel = low;
	init();
}
void WaterLevel::init()
{
	pinMode(trig, OUTPUT);
	pinMode(echo, INPUT);
}
float WaterLevel::getVoidDistance()
{
	digitalWrite(trig, LOW); // Added this line
	delayMicroseconds(2);	 // Added this line
	digitalWrite(trig, HIGH);
	delayMicroseconds(10); // Added this line
	digitalWrite(trig, LOW);
	int duration = pulseIn(echo, HIGH);
	return (duration / 2) / 29.1;
}
// int WaterLevel::getWaterLevel(void (*warning)())
// {
// 	waterLevel = highestLevel - getVoidDistance() + 7;
// 	if (waterLevel <= lowestLevel && sendWarning == true)
// 	{
// 		(*warning)();
// 	}
// 	else if (waterLevel > lowestLevel)
// 	{
// 		sendWarning = true;
// 	}
// 	int levelPourcentage = (waterLevel * 100) / highestLevel;
// 	return levelPourcentage;
// }
int WaterLevel::getWaterLevel()
{
	waterLevel = highestLevel - getVoidDistance() + 7;
	int levelPourcentage = (waterLevel * 100) / highestLevel;
	return levelPourcentage;
}
