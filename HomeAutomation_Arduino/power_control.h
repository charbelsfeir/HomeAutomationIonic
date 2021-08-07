#ifndef power_control_H
#define power_control_H

#include "public_variables.h"
#include "nextion.h"
#include "temp_humi.h"
#include "rtcLibrary.h"

void createAmmeters(float pF)
{
    Ammeter::calibrate(pF);
    for (int i = A0, j = 0; i <= A8; i++, j++)
        multimeter.ammeters[j].init(i);
}

void turnOffOverloadedPin(int pin, float amp)
{
    //        HIGH means OFF

    int pinNumber = translateAtoD(pin);
    String TIME = String(myRTC.hours) + ":" + String(myRTC.minutes) + ":" + String(myRTC.seconds);
    String DATE = String(myRTC.dayofmonth) + "/" + String(myRTC.month) + "/" + String(myRTC.year);
    if (pinNumber >= 30 && pinNumber <= 38)
    {
        runs();
        relayDown = true;
        nextion.sendCommand("vis over,1");
        nextion.sendData("over", "txt", "Over Load");
        nextion.sendCommand("vis p0,1");
        Serial.print(pinNumber);
        digitalWrite(pinNumber, LOW);
        appliances_pins_status[pinNumber - 30] = 0;
        pinsPoweredOff[0] = pinsPoweredOff[0] + 1;
        pinsPoweredOff[pinsPoweredOff[0]] = pinNumber;
        if (pinNumber - 30 == 3 || pinNumber - 30 == 4)
        {
            heaterEdlLastStatus = HEATER_OFF;
            heaterMotorLastStatus = HEATER_OFF;
        }
        for (int i = 30; i <= 38; i++)
        {
            if (i != pinNumber)
            {
                hidePins(i - 29);
            }
        }
        for (int i = 1; i <= pinsPoweredOff[0]; i++)
        {
            showPins(pinsPoweredOff[i] - 29);
        }
        NANO_SERIAL.print(applianceTones[pinNumber - 30]);
    }
    turnOnOff();
}

void defaultSolarOn()
{
    for (int pinNumber = Relay_lr_bath2; pinNumber <= Relay_ref; pinNumber++)
    {
        if (pinNumber == Relay_wm)
            continue;
        appliances_pins_status[pinNumber - 30] = ON;
        digitalWrite(pinNumber, HIGH);
        String str = "tsw " + String(screenAppliancesState[pinNumber - 30]) + ",1";
        nextion.sendCommand(str);
    }
}

void defaultSolarEdlOn()
{
    appliances_pins_status[Relay_wm - 30] = ON;
    digitalWrite(Relay_wm, HIGH);
}

void defaultSolarMotorOn()
{
    appliances_pins_status[Relay_wm - 30] = OFF;
    digitalWrite(Relay_wm, LOW);
}

void dayTimeMode()
{
    // Serial.println("Solar mode");
    checkDayPowerSolar(limitAmp_Solar);
    if (digitalRead(Edl_In_Pin) == LOW && digitalRead(Motor_In_Pin) == HIGH) // EDL STATUS
    {
        nextion.sendData("Moteur", "pic", 14);
        if (lastPowerSource != STATUS_EDL)
        {
            NANO_SERIAL.print("EjitLD.wav!");
            Serial.println("Ejit l dawle");
            defaultSolarEdlOn();
            isToReadPower = false;
        }

        lastPowerSource = STATUS_EDL;
        checkDayPowerEDL(limitAmp_EDL);
    }
    else if (digitalRead(Edl_In_Pin) == HIGH && digitalRead(Motor_In_Pin) == LOW) // MOTOR STATUS
    {
        nextion.sendData("Moteur", "pic", 15);
        if (lastPowerSource != STATUS_MOTOR)
        {
            NANO_SERIAL.print("EjaLM.wav!");
            Serial.println("Eja el moteur");
            // Let nano speak
            defaultSolarMotorOn();
            delay(5);
        }
        if (lastPowerSource == STATUS_NOELEC)
        {
            isToReadPower = false;
            onStatusSwitch(0);
        }
        lastPowerSource = STATUS_MOTOR;
        checkDayPowerMotor(limitAmp_Motor);
    }
    else if (digitalRead(Edl_In_Pin) == LOW && digitalRead(Motor_In_Pin) == LOW)
    {
        checkDayPowerMotor(limitAmp_Motor);
    }
    else
    {
        if (lastPowerSource == STATUS_EDL)
        {
            Serial.println("Ra7it l dawle");
            // Let nano speak

            NANO_SERIAL.print("Ra7itLD.wav!");
        }
        else if (lastPowerSource == STATUS_MOTOR)
        {
            Serial.println("Ra7 el moteur");
            // Let nano speak
            NANO_SERIAL.print("Ra7LM.wav!");
        }
        delay(5);
        lastPowerSource = STATUS_NOELEC;
        nextion.sendData("Moteur", "pic", 21);
        turnSolarOffAll();
    }
}

float getDayEdlMotorPower()
{
    float amps = 0;
    for (int idx = 0; idx <= 4; idx++)
    {
        amps += multimeter.ammeters[idx].getPinPower();
    }
    return amps;
}

float getDaySolarPower()
{
    float amps = 0;
    for (int idx = 5; idx < 9; idx++)
    {
        if (Relay_wm - 30 == idx)
            continue;
        amps += multimeter.ammeters[idx].getPinPower();
    }
    return amps;
}

void checkDayPowerSolar(float limit)
{
    for (int i = 5; i < 9; i++)
    {
        String str = "tsw " + String(screenAppliancesState[i]) + ",1";
        nextion.sendCommand(str);
    }
    int maxPowerPin = 0;
    float maxPowerVal = 0;
    UpdateTime();
    if (getDaySolarPower() > limit)
    {
        if (!isToReadEdlMotorPower)
        {
            isToReadEdlMotorPower = true;
            startTimeDayEdlMotorPower = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
        }
        else if (currentTime - startTimeDayEdlMotorPower >= 3)
        {
            isToReadEdlMotorPower = false;
            for (int idx = 5; idx < 9; idx++)
            {
                if (Relay_wm - 30 == idx)
                    continue;
                if (multimeter.ammeters[idx].state)
                {
                    float powerVal = multimeter.ammeters[translateAtoD(multimeter.motorPowers[idx]) - 30].getPinPower();
                    if (powerVal > maxPowerVal)
                    {
                        maxPowerPin = multimeter.ammeters[idx].getPin();
                        maxPowerVal = powerVal;
                    }
                }
            }
        }
    }
}

void checkDayPowerEDL(float limit)
{
    for (int i = 0; i < 4; i++)
    {
        String str = "tsw " + String(screenAppliancesState[i]) + ",1";
        nextion.sendCommand(str);
    }
    int maxPowerPin = 0;
    float maxPowerVal = 0;
    UpdateTime();
    if (getDayEdlMotorPower() > limit)
    {
        if (!isToReadEdlMotorPower)
        {
            isToReadEdlMotorPower = true;
            startTimeDayEdlMotorPower = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
        }
        else if (currentTime - startTimeDayEdlMotorPower >= 3)
        {
            isToReadEdlMotorPower = false;
            for (int idx = 0; idx <= 4; idx++)
            {
                if (multimeter.ammeters[idx].state)
                {
                    float powerVal = multimeter.ammeters[translateAtoD(multimeter.motorPowers[idx]) - 30].getPinPower();
                    if (powerVal > maxPowerVal)
                    {
                        maxPowerPin = multimeter.ammeters[idx].getPin();
                        maxPowerVal = powerVal;
                    }
                }
            }
            float washerCurrent = multimeter.ammeters[Relay_wm - 30].getPinPower();
            if (washerCurrent > maxPowerVal)
            {
                maxPowerPin = multimeter.ammeters[Relay_wm - 30].getPin();
                maxPowerVal = washerCurrent;
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
            else if (maxPowerPin != 0)
            {
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
        }
    }
}

void checkDayPowerMotor(float limit)
{
    for (int i = 0; i < 2; i++)
    {
        String str = "tsw " + String(disabledMotorButtons[i]) + ",0";
        nextion.sendCommand(str);
    }
    for (int i = 2; i <= 4; i++)
    {
        String str = "tsw " + String(screenAppliancesState[i]) + ",1";
        nextion.sendCommand(str);
    }
    int maxPowerPin = 0;
    float maxPowerVal = 0;
    UpdateTime();
    if (getDayEdlMotorPower() > limit)
    {
        if (!isToReadEdlMotorPower)
        {
            isToReadEdlMotorPower = true;
            startTimeDayEdlMotorPower = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
        }
        else if (currentTime - startTimeDayEdlMotorPower >= 3)
        {
            isToReadEdlMotorPower = false;
            for (int idx = 0; idx <= 4; idx++)
            {
                if (multimeter.ammeters[idx].state)
                {
                    float powerVal = multimeter.ammeters[translateAtoD(multimeter.motorPowers[idx]) - 30].getPinPower();
                    if (powerVal > maxPowerVal)
                    {
                        maxPowerPin = multimeter.ammeters[idx].getPin();
                        maxPowerVal = powerVal;
                    }
                }
            }
            float washerCurrent = multimeter.ammeters[Relay_wm - 30].getPinPower();
            if (washerCurrent > maxPowerVal)
            {
                maxPowerPin = multimeter.ammeters[Relay_wm - 30].getPin();
                maxPowerVal = washerCurrent;
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
            else if (maxPowerPin != 0)
            {
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
        }
    }
}

void turnSolarOffAll()
{
    int j = 0;
    //        LOW means OFF
    for (int i = Relay_AC2; i <= Relay_water_heater2; i++)
    {
        appliances_pins_status[j] = OFF;
        j++;
        digitalWrite(i, LOW);
    }
    appliances_pins_status[Relay_wm - 30] = OFF;
    digitalWrite(Relay_wm, LOW);
}

void turnOffAll()
{
    for (int pinNumber = Relay_AC2; pinNumber <= Relay_ref; pinNumber++)
    {
        appliances_pins_status[pinNumber - 30] = OFF;
        digitalWrite(pinNumber, OFF);
    }
}

void defaultMotorPinOff()
{
    for (int pinNumber = Relay_AC2; pinNumber <= Relay_water_heater2; pinNumber++)
    {
        appliances_pins_status[pinNumber - 30] = OFF;
        digitalWrite(pinNumber, OFF);
    }
    appliances_pins_status[Relay_wm - 30] = OFF;
    digitalWrite(Relay_wm, OFF);
    turnOnOff();
}

void controlPower()
{
    if (relayDown == true)
    {
        nextion.sendCommand("vis over,1");
        nextion.sendData("over", "txt", "Over Load");
        nextion.sendCommand("vis p0,1");
    }
    /*if (digitalRead(Solar_In_Pin) == LOW)
    {
        dayTimeMode();
        if (!lastSolarStatus)
        {
            lastSolarStatus = true;
            defaultSolarOn();
        }
    }
    else*/
    {
        lastSolarStatus = false;
        // LOW means On                  &&              HIGH means Off
        //          Power = EDL
        if (digitalRead(Edl_In_Pin) == LOW && digitalRead(Motor_In_Pin) == HIGH)
        {
            nextion.sendData("Moteur", "pic", 14);
            if (lastPowerSource != STATUS_EDL)
            {
                NANO_SERIAL.print("EjitLD.wav!");
                Serial.println("Ejit el dawle");
                delay(5);
                /*Serial3.print("#sw!At_"+TIME+"-#");
      Serial3.print("#sw!"+DATE+"_#");
      Serial3.write("#sw!Ejit Al Dawle\n#");
      Serial3.print("#S!EjitLD.wav!#");*/
                // alert2Message = "alert:2:3";
                // runs();
                // serialToUno.sendMessageToUno("10",READING);
                //serialToUno.sendMessageToUno("EjitLD.wav!",READING);
                // delay(5);
            }
            if (lastPowerSource == STATUS_NOELEC || lastPowerSource == STATUS_MOTOR)
            {
                defaultEdlOn();
                isToReadPower = false;
            }

            lastPowerSource = STATUS_EDL;
            checkPowerEDL(limitAmp_EDL);
        }
        // LOW means On                  &&              HIGH means Off
        //           Power = MOTOR
        else if (digitalRead(Edl_In_Pin) == HIGH && digitalRead(Motor_In_Pin) == LOW)
        {
            nextion.sendData("Moteur", "pic", 15);
            if (lastPowerSource != STATUS_MOTOR)
            {
                Serial.println("Eja el moteur");
                NANO_SERIAL.print("EjaLM.wav!");
                // alert2Message = "alert:2:4";
                // runs();
                // serialToUno.sendMessageToUno("11",READING);
                //serialToUno.sendMessageToUno("EjaLM.wav!",READING);
                delay(5);
            }
            if (lastPowerSource == STATUS_NOELEC)
            {
                lastPowerSource = STATUS_MOTOR;
                isToReadPower = false;
                onStatusSwitch(0);
            }
            lastPowerSource = STATUS_MOTOR;
            checkPowerMotor(limitAmp_Motor);
        }
        // LOW means On                  &&              HIGH means Off
        //            Power = MOTOR
        else if (digitalRead(Edl_In_Pin) == LOW && digitalRead(Motor_In_Pin) == LOW)
        {
            checkPowerMotor(limitAmp_Motor);
        }
        else if (multimeter.getVoltage() > 0)
        {
            if (lastPowerSource == STATUS_EDL)
            {
                NANO_SERIAL.print("Ra7itLD.wav!");
                Serial.println("Ra7it el Dawle");
                defaultMotorPinOff();
                delay(5);
                // alert2Message = "alert:2:1";
                // runs();
                // serialToUno.sendMessageToUno("12",READING);
                //serialToUno.sendMessageToUno("Ra7itLD.wav!",READING);
            }
            else if (lastPowerSource == STATUS_MOTOR)
            {
                NANO_SERIAL.print("Ra7LM.wav!");
                Serial.println("Ra7 l Moteur");
                defaultMotorPinOff();
                delay(5);
                // alert2Message = "alert:2:2";
                // runs();
                // serialToUno.sendMessageToUno("13",READING);
                //serialToUno.sendMessageToUno("Ra7LM.wav!",READING);
            }
            delay(5);
            lastPowerSource = STATUS_NOELEC;
            nextion.sendData("Moteur", "pic", 21);
            checkPowerMotor(limitAmp_Motor);
        }
        else
        {
            lastPowerSource = STATUS_NOELEC;
            nextion.sendData("Moteur", "pic", 21);
            turnOffAll();
        }
    }
}

void defaultEdlOn() //DEFAULT ON
{
    int j = 4;
    //        HIGH means ON
    for (int i = 34; i <= 38; i++)
    {
        appliances_pins_status[j] = 1;
        j++;
        digitalWrite(i, HIGH);
    }
}

void defaultMotorOn()
{
    int j = 4;
    for (int i = 34; i <= 36; i++)
    {
        appliances_pins_status[j] = 1;
        j++;
        // digitalWrite(i,HIGH);
    }
    turnOnOff();
}

void onStatusSwitch(int tm)
{
    disableOutput();
    //long int m=myRTC.minutes,s=myRTC.seconds,h=myRTC.hours,x,x1;
    bool enter = false;
    defaultMotorOn();
    controlPower();
    myRTC.updateTime();
    appliances_pins_status[8] = 1;
    turnOnOff();
}

void disableOutput()
{
    String str;
    for (int i = 0; i < 2; i++)
    {
        str = "tsw " + String(disabledMotorButtons[i]) + ",0";
        nextion.sendCommand(str);
    }
}

void checkPowerMotor(float limit)
{
    int maxPowerPin = 0;
    float maxPowerVal = 0;
    bool foundMaxPowerPin = false;
    disableOutput();
    checkHeaterTemperature();
    for (int i = 0; i < 2; i++)
    {
        appliances_pins_status[multimeter.restrictedRelays[i] - 30] = 0;
        digitalWrite(multimeter.restrictedRelays[i], LOW);
    }

    UpdateTime();
    if (multimeter.getTotalPower() >= limit)
    {
        if (!isToReadPower)
        {
            isToReadPower = true;
            startTimePowerControl = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
            for (int i = 0; i < 4; i++)
            {
                if (digitalRead(translateAtoD(multimeter.motorPowers[i])) == LOW)
                {
                    continue;
                }
                else
                {
                    float powerVal = multimeter.ammeters[translateAtoD(multimeter.motorPowers[i]) - 30].getPinPower();
                    if (powerVal > maxPowerVal)
                    {
                        maxPowerPin = multimeter.motorPowers[i];
                        maxPowerVal = powerVal;
                    }
                }
            }
            if (maxPowerPin != 0)
            {
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
        }
        else if (currentTime - startTimePowerControl >= 3)
        {
            isToReadPower = false;
            for (int idx = 1; idx <= multimeter.pinPriority[0]; ++idx)
            {
                float powerVal = myAmmeter.getPinPower(multimeter.pinPriority[idx]);
                if (powerVal > maxPowerVal)
                {
                    maxPowerPin = multimeter.pinPriority[idx];
                    maxPowerVal = powerVal;
                }
            }
            turnOffOverloadedPin(maxPowerPin, maxPowerVal);
        }
    }
}

void checkPowerEDL(float limit)
{
    int maxPowerPin = 0;
    float maxPowerVal = 0;
    bool foundMaxPowerPin = false;
    enableOutput();
    checkHeaterTemperature();

    UpdateTime();
    if (multimeter.getTotalPower() >= limit)
    {
        if (!isToReadPower)
        {
            isToReadPower = true;
            startTimePowerControl = myRTC.seconds * 60 + myRTC.minutes * 60 + myRTC.hours;
            for (int i = 0; i < 4; i++)
            {
                if (digitalRead(translateAtoD(multimeter.motorPowers[i])) == LOW)
                {
                    continue;
                }
                else
                {
                    float powerVal = multimeter.ammeters[translateAtoD(multimeter.motorPowers[i]) - 30].getPinPower();
                    if (powerVal > maxPowerVal)
                    {
                        maxPowerPin = multimeter.ammeters[i].getPin();
                        maxPowerVal = powerVal;
                    }
                }
            }
            if (maxPowerPin != 0)
            {
                turnOffOverloadedPin(maxPowerPin, maxPowerVal);
            }
        }
        else if (currentTime - startTimePowerControl >= 3)
        {
            isToReadPower = false;
            for (int idx = 1; idx <= multimeter.pinPriority[0]; ++idx)
            {
                float powerVal = myAmmeter.getPinPower(multimeter.pinPriority[idx]);
                if (powerVal > maxPowerVal)
                {
                    maxPowerPin = multimeter.pinPriority[idx];
                    maxPowerVal = powerVal;
                }
            }
            turnOffOverloadedPin(maxPowerPin, maxPowerVal);
        }
    }
}

void turnOnOff()
{
    for (int k = 0; k <= 8; k++)
    {
        nextion.sendData(screenAppliancesState[k], "val", appliances_pins_status[k]);
        if (appliances_pins_status[k] == 0)
        {
            digitalWrite(30 + k, LOW);
            multimeter.ammeters[k].state = OFF;
        }
        else
        {
            digitalWrite(30 + k, HIGH);
            multimeter.ammeters[k].state = ON;
        }
    }
}

void setEDLLimit(String s)
{
    STRING string(s);
    String *ss = string.split('.');
    float limit, factor = 1;
    limitAmp_EDL = ss[0].toInt();
    if (string.getLength() == 2)
    {
        for (int i = 0; i < ss[1].length(); i++)
            factor *= 0.1;
        limit = factor * ss[1].toInt();
        limitAmp_EDL += limit;
        Serial.print("After : " + String(limitAmp_EDL));
    }
}

void setMotorLimit(String s)
{

    STRING string(s);
    String *ss = string.split('.');
    float limit, factor = 1;
    limitAmp_Motor = ss[0].toInt();
    if (string.getLength() == 2)
    {
        for (int i = 0; i < ss[1].length(); i++)
            factor *= 0.1;
        limit = factor * ss[1].toInt();
        limitAmp_Motor += limit;
        Serial.print("After : " + String(limitAmp_Motor));
    }
}

void turnOnOverloadedPins()
{
    relayDown = false;
    int finish = pinsPoweredOff[0];
    nextion.sendCommand("vis over,0");
    nextion.sendCommand("vis p0,0");
    for (int i = 1; i <= finish; i++)
    {
        if (pinsPoweredOff[i] != 30 && pinsPoweredOff[i] != 31 && pinsPoweredOff[i] != 32 && pinsPoweredOff[i] != 33)
        {
            //multimeter.ammeters[pinsPoweredOff[i]-30].state=ON;
            //digitalWrite(pinsPoweredOff[i],HIGH);
            appliances_pins_status[pinsPoweredOff[i] - 30] = 1;
            turnOnOff();
            pinsPoweredOff[0] -= 1;
        }
    }
    for (int i = 1; i <= 9; i++)
    {
        showPins(i);
    }
}

#endif
