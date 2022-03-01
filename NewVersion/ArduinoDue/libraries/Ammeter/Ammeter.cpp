#include "Ammeter.h"
Ammeter::Ammeter()
{
}
void Ammeter::init(int p)
{
	pin = p;
	pinMode(p, INPUT);
}
float Ammeter::powerFactor;
// void Ammeter::calibrate(float pF);
void Ammeter::calibrate(float pF)
{
	Ammeter::powerFactor = pF;
}
float Ammeter::getPinPower()
{
	if (state == OFF)
		return 0;
	else if (state == ON)
		return analogRead(pin) * (powerFactor / 1023.0);
}
float Ammeter::getPinPower(int p)
{
	if (state == OFF)
		return 0;
	else if (state == ON)
		return analogRead(p) * (powerFactor / 1023.0);
}
int Ammeter::getPin()
{
	return pin;
}
void Ammeter::disableAmmeter()
{
	disabled = true;
}
void Ammeter::enableAmmeter()
{
	disabled = false;
}
