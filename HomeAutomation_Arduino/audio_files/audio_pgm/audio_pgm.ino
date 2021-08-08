//#include <SoftwareSerial.h>
#include <Wire.h>
#include "SD.h"
#define SD_ChipSelectPin 4
#include <TMRpcm.h>
#include "SPI.h"
//SoftwareSerial serial1(7, 8); // 7: RX, 8: TX
int vol = 5;
TMRpcm tmrpcm;
File file;
void setup()
{
  //serial1.begin(115200);
  //serial1.setTimeout(250);
  Serial.begin(115200);
  tmrpcm.speakerPin = 9;
  vol = 6;
  if (!SD.begin(SD_ChipSelectPin))
  {
    Serial.println("SD fail");
    return;
  }
}
void speakAudio(String str)
{
  tmrpcm.setVolume(vol);
  tmrpcm.play(str.c_str());
}

void loop()
{
  if (Serial.available())
  {
    char c;
    String filename = "";
    while ((c = Serial.read()) != '!')
    {
      if (c >= 'A' && c <= 'Z' || c >= 'a' && c <= 'z' || c == '.' || c >= '0' && c <= '9')
        filename += c;
    }
    if (filename != "")
    {
      //Serial.println(filename);
      speakAudio(filename);
    }
  }
}
