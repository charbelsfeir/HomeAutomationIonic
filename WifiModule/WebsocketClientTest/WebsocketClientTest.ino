/*
 * WebSocketClient.ino
 *
 *  Created on: 24.05.2015
 *
 */

#include <Arduino.h>

#include <ESP8266WiFi.h>
#include <ESP8266WiFiMulti.h>

#include <WebSocketsClient.h>

#include <Hash.h>

ESP8266WiFiMulti WiFiMulti;
WebSocketsClient webSocket;

void webSocketEvent(WStype_t type, uint8_t *payload, size_t length)
{

  switch (type)
  {
  case WStype_DISCONNECTED:
    // USE_SERIAL.printf("[WSc] Disconnected!\n");
    break;
  case WStype_CONNECTED:
  {
    // USE_SERIAL.printf("[WSc] Connected to url: %s\n", payload);

    // send message to server when Connected
    webSocket.sendTXT("Connected");
    //Serial.println("Connected");
  }
  break;
  case WStype_TEXT:
    Serial.print((char *)payload);

    // send message to server
    // webSocket.sendTXT("hello world");
    break;
  case WStype_BIN:
    // USE_SERIAL.printf("[WSc] get binary length: %u\n", length);
    hexdump(payload, length);

    // send data to server
    // webSocket.sendBIN(payload, length);
    break;
  case WStype_PING:
    webSocket.sendTXT("2");
    // pong will be send automatically
    // USE_SERIAL.printf("[WSc] get ping\n");
    break;
  case WStype_PONG:
  webSocket.sendTXT("2");
    // answer to a ping we send
    // USE_SERIAL.printf("[WSc] get pong\n");
    break;
  }
}

void setup()
{
  Serial.begin(115200);
  for (uint8_t t = 4; t > 0; t--)
  {
    
    delay(1000);
  }

  WiFiMulti.addAP("Samsung", "NRCEJs1234");

  while (WiFiMulti.run() != WL_CONNECTED)
  {
    delay(100);
  }
  Serial.println("connected");
  webSocket.begin("192.168.16.108", 8080, "/");

  webSocket.onEvent(webSocketEvent);

  webSocket.setReconnectInterval(5000);

  webSocket.enableHeartbeat(2500, 3000, 2);
}
char c;
void loop()
{
  if (Serial.available())
  {
    String data = "";
    while ((c = (char)Serial.read()) != '\n')
    {
      if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ':')
      {
        data += c;
      }
    }
    if (data != "")
      webSocket.sendTXT(data);
  }
  webSocket.loop();
  
}
