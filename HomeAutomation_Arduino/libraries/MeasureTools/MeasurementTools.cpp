#include "MeasurementTools.h"
MeasurementTools::MeasurementTools()
{
	//if(tool=="Ammeter")
	//numberOfAmmeters=number;
}
float MeasurementTools::getTotalPower()
{
	int i = 1;
	float sum = 0;
	while (i < 9)
	{
		sum += ammeters[i++].getPinPower();
	}
	return sum;
}
int MeasurementTools::getVoltage()
{
	return ((analogRead(A9)) * 0.00488) * 198;
}
int MeasurementTools::getWatt()
{
	return getTotalPower() * getVoltage();
}
/*char convertStringToChar(String str,int i)
{
  char c=str.c_str()[i];
  return c;
}*/
float MeasurementTools::getSpecificPower(String pin)
{
	int x = 0;
	for (int i = 0; i < pin.length(); i++)
	{
		x += ((int)(char)pin[i]);
	}
	switch (x)
	{
	case 1:
		return ammeters[0].getPinPower();
	case 2:
		return ammeters[1].getPinPower();
	case 3:
		return ammeters[2].getPinPower();
	case 4:
		return ammeters[3].getPinPower();
	case 5:
		return ammeters[4].getPinPower();
	case 6:
		return ammeters[5].getPinPower();
	case 7:
		return ammeters[6].getPinPower();
	case 8:
		return ammeters[7].getPinPower();
	case 9:
		return ammeters[8].getPinPower();
	default:
		Serial.println("Error!! Pin doesn't EXIST !!");
		return 0;
	}
}
