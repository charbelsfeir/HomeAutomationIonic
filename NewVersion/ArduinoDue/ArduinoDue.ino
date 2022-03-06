#include <Ammeter.h>
#include <WaterLevel.h>
#include <MeasurementTools.h>
#include <DHT.h>

#define EDL_PIN 28
#define MOTOR_PIN 29
#define SOLAR_STATE 0
#define MOTOR_STATE 1
#define EDL_STATE 2

#define VOLTAGE_PIN A9
#define HEATER_PIN A10
uint8_t out_pins[9] = {30, 31, 32, 33, 34, 35, 36, 37, 38};
uint8_t in_pins[9] = {A0, A1, A2, A3, A4, A5, A6, A7, A8};
uint8_t elecState = SOLAR_STATE;
uint8_t message_fields[2];

int houseTemp, heaterTemp, tankLevel;

String message_received = "";

WaterLevel tank(45, 44, 112, 25);
DHT dht(4, DHT11);
MeasurementTools multimeter;
Ammeter myAmmeter;

char c;

void createAmmeters(float pF)
{
    Ammeter::calibrate(pF);
    for (int i = A0, j = 0; i <= A8; i++, j++)
        multimeter.ammeters[j].init(i);
}

int getHeaterTemp()
{
    return analogRead(HEATER_PIN) * 1.02;
}

uint8_t ctoi(int charNumber)
{
    return charNumber - '0';
}

void turnPin(uint8_t pin, byte state)
{
    digitalWrite(out_pins[pin], state);
    multimeter.ammeters[pin].state = state;
}

void sendData()
{
    String content = "!{\"Current\":[";
    /*content += "\"AC9\":" + String(multimeter.ammeters[0].getPinPower()) + ",";
    content += "\"AC12\":" + String(multimeter.ammeters[1].getPinPower()) + ",";
    content += "\"HeaterE\":" + String(multimeter.ammeters[2].getPinPower()) + ",";
    content += "\"HeaterM\":" + String(multimeter.ammeters[3].getPinPower()) + ",";
    content += "\"Livingroom\":" + String(multimeter.ammeters[4].getPinPower()) + ",";
    content += "\"Beds\":" + String(multimeter.ammeters[5].getPinPower()) + ",";
    content += "\"Kitchen\":" + String(multimeter.ammeters[6].getPinPower()) + ",";
    content += "\"Washer\":" + String(multimeter.ammeters[7].getPinPower()) + ",";
    content += "\"Refrigerator\":" + String(multimeter.ammeters[8].getPinPower()) + "},";*/
    content += String(multimeter.ammeters[0].getPinPower()) + ",";
    content += String(multimeter.ammeters[1].getPinPower()) + ",";
    content += String(multimeter.ammeters[2].getPinPower()) + ",";
    content += String(multimeter.ammeters[3].getPinPower()) + ",";
    content += String(multimeter.ammeters[4].getPinPower()) + ",";
    content += String(multimeter.ammeters[5].getPinPower()) + ",";
    content += String(multimeter.ammeters[6].getPinPower()) + ",";
    content += String(multimeter.ammeters[7].getPinPower()) + ",";
    content += String(multimeter.ammeters[8].getPinPower()) + "],";
    content += "\"HouseTemp\":" + String(houseTemp) + ",";
    content += "\"HeaterTemp\":" + String(heaterTemp) + ",";
    content += "\"WaterLevel\":" + String(tankLevel) + ",";
    content += "\"ElecState\":" + String(elecState) + "}";
    Serial2.println(content);
    Serial.println(content);
}

void setup()
{
    Serial.begin(115200, Serial.Mode_8E1);
    Serial2.begin(115200, SERIAL_8E2);
    for (int i = 0; i <= sizeof(out_pins) / sizeof(int8_t); i++)
    {
        pinMode(out_pins[i], OUTPUT);
        digitalWrite(out_pins[i], LOW);
    }
    pinMode(EDL_PIN, INPUT_PULLUP);
    pinMode(MOTOR_PIN, INPUT_PULLUP);
    createAmmeters(50.1);
}

void loop()
{
    while (Serial.available())
    {
        if ((char)Serial.read() == '!')
        {
            message_received = "";
            while ((c = (char)Serial.read()) != '@')
            {
                message_received += c;
            }
            message_fields[0] = ctoi(message_received[0]);
            message_fields[1] = ctoi(message_received[2]);
            turnPin(message_fields[0], message_fields[1]);
        }
    }
    if (digitalRead(EDL_PIN) == LOW)
    {
        elecState = EDL_STATE;
    }
    else if (digitalRead(MOTOR_PIN) == LOW)
    {
        elecState = MOTOR_STATE;
    }
    else
    {
        elecState = SOLAR_STATE;
    }
    houseTemp = (int)dht.readTemperature(false);
    heaterTemp = getHeaterTemp();
    tankLevel = tank.getWaterLevel();
    sendData();
    // delayMicroseconds(1000);
}
