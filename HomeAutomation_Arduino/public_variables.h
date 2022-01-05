#ifndef public_variables_H
#define public_variables_H

#define REF_TIMER 2
#define DHTTYPE DHT11

#define NEXTION_SERIAL Serial1
#define ESP_SERIAL Serial2
// #define NANO_SERIAL Serial3

#define STATUS_MOTOR 0
#define STATUS_EDL 1
#define STATUS_NOELEC 2

#define HEATER_OFF 0
#define HEATER_ON 1
#define BLINKING_TIME 500
#define BUZZER_TIME 2
#include <ourNextion.h>
#include "WaterLevel.h"
#include <MeasurementTools.h>

// XXXXXXXXXXXXXXXXXXXXXXXXXX Variables Declarations XXXXXXXXXXXXXXXXXXXXXXXXXX

ourNextion nextion(NEXTION_SERIAL);
WaterLevel tankLevel(45, 44, 112, 25);
MeasurementTools multimeter;
Ammeter myAmmeter;

bool standbyButtonPressed = false, firstTime = true, relayDown = false, isDataSentToScreen = false, currentDisplay = true, night = true, IR_Sensor_Status = false;
bool isToReadPower = false, isToReadSolarPower = false, isToReadEdlMotorPower = false;
bool lastSolarStatus = false, isToSendHeartbeat = false, isLastPowerSourceNoElec = true;
bool isBatteriesRechargingAt6 = false;
bool isSomethingWrong = false, isSomethingToWrite = false, isFirstTimeToPrint = true, isBlinking = false, isFirstTimeBlinking = false, isBuzzerOn = false;

byte heaterEdlLastStatus = HEATER_OFF, heaterMotorLastStatus = HEATER_OFF;
byte appliances_pins_status[9] = {0, 0, 0, 0, 0, 0, 0, 0, 0};

const int Relay_AC2 = 30, Relay_AC3 = 31, Relay_water_heater1 = 32, Relay_water_heater2 = 33, Relay_lr_bath2 = 34, Relay_beds_bath1 = 35, Relay_k = 36, Relay_wm = 37, Relay_ref = 38;
const int Amp_AC2 = A0, Amp_AC3 = A1, Amp_water_heater1 = A2, Amp_water_heater2 = A3, Amp_lr_bath2 = A4, Amp_beds_bath1 = A5, Amp_k = A6, Amp_wm = A7, Amp_ref = A8;
int Edl_In_Pin = 28, Motor_In_Pin = 29, Solar_In_Pin = 2, standByButton = 43, buzzerPin = 46;
int voltageLevelIn = A9;
int heaterTempPin = A10;
int heaterTempLimit = 60;
int lastPowerSource = STATUS_NOELEC;
int currentHeaterTemp = 0, currentHouseTemp = 0;
int pinsPoweredOff[10] = {0};

int clientsConnected = 0;

long currentTime = 0, heartbeatTime = 0, buzzerTime;
long startTimePowerControl = 0; //, startTimeDayEdlMotorPower = 0, startTimeSolarPower = 0;

float limitAmp_Motor = 10.0, limitAmp_EDL = 16.0, limitAmp_Solar = 10;

char disabledMotorButtons[2][4] = {"bt1", "bt2"};
char screenAppliancesState[9][4] = {"bt0", "bt1", "bt2", "bt3", "bt4", "bt5", "bt6", "bt7", "bt8"};
char screenTextBoxes[9][4] = {"n7", "n8", "n10", "n9", "n13", "n14", "n15", "n11", "n12"};
char applianceTones[9][13] = {"Ta2AC9.wav!", "Ta2AC12.wav!", "Ta2HD.wav!", "Ta2HM.wav!", "Ta2LR.wav!", "Ta2Beds.wav!", "Ta2Kit.wav!", "Ta2WM.wav!", "Ta2LRef.wav!"};
const char lcdMessages[14][12] = {"AC9", "AC12", "HeatD", "HeatM", "LiviR", "Beds", "Kit", "Washer", "Ref", "Motor", "Dawle", "Motor", "Dawle", "WaterLvl"};
char lcdMessageToPrint[12];

#define ISPRESSED digitalRead(standByButton)
#define NOTPRESSED !digitalRead(standByButton)

// XXXXXXXXXXXXXXXXXXXXXXXXXX Functions Declarations XXXXXXXXXXXXXXXXXXXXXXXXXX

int translateAtoD(int pin)
{
    switch (pin)
    {
    case A0:
        return 30;
    case A1:
        return 31;
    case A2:
        return 32;
    case A3:
        return 33;
    case A4:
        return 34;
    case A5:
        return 35;
    case A6:
        return 36;
    case A7:
        return 37;
    case A8:
        return 38;
    default:
        return -1;
    }
}

String applianceName(int pin)
{
    switch (pin)
    {
    case A0:
        return "AC9";
    case A1:
        return "AC12";
    case A2:
        return "Heater E";
    case A3:
        return "Heater M";
    case A4:
        return "Living Room";
    case A5:
        return "Beds";
    case A6:
        return "Kitchen";
    case A7:
        return "Washer";
    case A8:
        return "Refrigerator";
    default:
        return "";
    }
}

void setTime(int m, int h);
void setDate(int d, int m, int y);
String getTime();
String getDate();
void adjustTimers(int pin, String state, int num, String timeUnit);
void translateTimerMessage(String strToSplit, char seperator);
void translateAlarmMessage(String strToSplit, char seperator);
void createAmmeters(float pF);
void checkPowerMotor(float limit);
void checkPowerEDL(float limit);
void defaultMotorOn();
void defaultEdlOn();
void turnOffOverloadedPin(int pin, float amp);
void controlPower();
void onStatusSwitch(int x);
void turnOnOverloadedPins();
void turnOffAll();
void turnOnOff();
void setEDLLimit(String str);
void setMotorLimit(String str);
void checkDayPowerSolar(float limit);
void checkDayPowerEDL(float limit);
void checkDayPowerMotor(float limit);
float getDaySolarPower();
float getDayEdlMotorPower();
void turnSolarOffAll();
void defaultMotorPinOff();
//		NEXTION Library
void hidePins(int pin);
void showPins(int pin);
void enableOutput();
void disableOutput();
void readFromNextion();
void dataSentToNextion();

//		Temperature & Humidity Library
void setHeaterLimit(int limit);
int getHeaterTemp();
int getTankLevel();
void checkHeaterTemperature();
void sendTempHum();

void sendMessageToNano(String message)
{
    Wire.beginTransmission(0x08);
    for (int idx = 0; idx < message.length(); idx++)
        Wire.write(message[idx]);
    Wire.endTransmission();
}

void printString(char *msg, int color, int cur, int len);
void printInPlace(char *msg, int color, int cur);
#endif