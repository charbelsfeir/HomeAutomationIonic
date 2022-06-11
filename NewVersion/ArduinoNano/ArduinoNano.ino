/*
Copyright (c) 2021 Jakub Mandula

Example of using one PZEM module with Software Serial interface.
================================================================

If only RX and TX pins are passed to the constructor, software
serial interface will be used for communication with the module.

*/

#include <PZEM004Tv30.h>
#include <SoftwareSerial.h>

#if defined(ESP32)
#error "Software Serial is not supported on the ESP32"
#endif

/* Use software serial for the PZEM
 * Pin 12 Rx (Connects to the Tx pin on the PZEM)
 * Pin 13 Tx (Connects to the Rx pin on the PZEM)
 */
#if !defined(PZEM_RX_PIN) && !defined(PZEM_TX_PIN)
#define PZEM_RX_PIN 12
#define PZEM_TX_PIN 13
#endif
char c;
SoftwareSerial pzemSWSerial(PZEM_RX_PIN, PZEM_TX_PIN);
PZEM004Tv30 pzem(pzemSWSerial);

void setup()
{
    /* Debugging serial */
    Serial.begin(115200, SERIAL_8E1);
    //    pzemSWSerial.begin(115200);
}
void sendData()
{
    /*float voltage = pzem.voltage();
    float current = pzem.current();
    float power = pzem.power();
    float energy = pzem.energy();*/
    /*    float frequency = pzem.frequency();
    //    float pf = pzem.pf();
    //  String content = "\"Current\":";*/
    String content = "${\"voltage\":" + String(pzem.voltage()) + ",";
    // String content = "${\"voltage\":" + String(0) + ",";
    content += "\"current\":" + String(pzem.current()) + ",";
    content += "\"power\":" + String(pzem.power()) + ",";
    content += "\"energy\":" + String(pzem.energy()) + "}";
    /*String content = "${\"Current\":[";
    content += String(0) + "],";
      content += String(0) + ",";
      content += String(0) + ",";
      content += String(0) + ",";
      content += String(0) + ",";*/

    //  content += "\"ElecState\":" + String(0) + "}";
    //  pzemSWSerial.println(content);
    Serial.println(content);
}
void loop()
{
    while (Serial.available())
    {
        c = (char)Serial.read();
        if (c == '!')
        {
            pzem.resetEnergy();
            Serial.println("energy reset");
        }
    }
    /*Serial.print("Custom Address:");
    Serial.println(pzem.readAddress(), HEX);

    // Read the data from the sensor


    // Check if the data is valid
    if(isnan(voltage)){
        Serial.println("Error reading voltage");
    } else if (isnan(current)) {
        Serial.println("Error reading current");
    } else if (isnan(power)) {
        Serial.println("Error reading power");
    } else if (isnan(energy)) {
        Serial.println("Error reading energy");
    } else if (isnan(frequency)) {
        Serial.println("Error reading frequency");
    } else if (isnan(pf)) {
        Serial.println("Error reading power factor");
    } else {

        // Print the values to the Serial console
        Serial.print("Voltage: ");      Serial.print(voltage);      Serial.println("V");
        Serial.print("Current: ");      Serial.print(current);      Serial.println("A");
        Serial.print("Power: ");        Serial.print(power);        Serial.println("W");
        Serial.print("Energy: ");       Serial.print(energy,3);     Serial.println("kWh");
        Serial.print("Frequency: ");    Serial.print(frequency, 1); Serial.println("Hz");
        Serial.print("PF: ");           Serial.println(pf);
    }

    Serial.println();*/
    sendData();
    delay(500);
}
