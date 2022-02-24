/*
 * WebSocketClient.ino
 *
 *  Created on: 24.05.2015
 *
 */

#include <Arduino.h>

#include <ESP8266WiFi.h>
#include <ESP8266WiFiMulti.h>
#include <ArduinoJson.h>
#include <WebSocketsClient.h>
#include <WiFiUdp.h>
#include <ESP_EEPROM.h>
#include <Hash.h>

ESP8266WiFiMulti WiFiMulti;
WebSocketsClient webSocket;

IPAddress APlocal_IP(192, 168, 4, 1);
IPAddress APgateway(192, 168, 4, 1);
IPAddress APsubnet(255, 255, 255, 0);

char *esp_ap_ssid = "ESPw0";
char *esp_ap_pass = "NRCEJsw0";
char packetBuffer[255];
#define MAXSC 4
String ap_ssid = "";
String ap_password = "";

#define USE_SERIAL Serial
String wifi_name = "w0";
String wifi_number = "0";

unsigned int UDPPort = 2390;
WiFiUDP Udp;

bool toPing = true;
int pingTime;
String data;
StaticJsonDocument<200> jsonBuffer;
bool configured_wireless_appliance = false;

void sendCmdToNano(uint8_t *data)
{
	String data_to_be_sent = String((char *)data);
	/*for (int i = 0; i < sizeof(data); i++)
	{
		data_to_be_sent += (char)data[i];
	}*/
	webSocket.sendTXT(data_to_be_sent.c_str());
	Serial.println(data_to_be_sent);
}

void webSocketEvent(WStype_t type, uint8_t *payload, size_t length)
{

	switch (type)
	{
	case WStype_DISCONNECTED:
		//USE_SERIAL.printf("[WSc] Disconnected!\n");
		break;
	case WStype_CONNECTED:
	{
		//USE_SERIAL.printf("[WSc] Connected to url: %s\n", payload);

		// send message to server when Connected
		webSocket.sendTXT(("Connected:" + wifi_name).c_str());
	}
	break;
	case WStype_TEXT:
		//USE_SERIAL.printf("[WSc] get text: %s\n", payload);
		sendCmdToNano(payload);
		// send message to server
		// webSocket.sendTXT("message here");
		break;
	case WStype_BIN:
		//USE_SERIAL.printf("[WSc] get binary length: %u\n", length);
		hexdump(payload, length);

		// send data to server
		// webSocket.sendBIN(payload, length);
		break;
	case WStype_PING:
		// pong will be send automatically
		//USE_SERIAL.printf("[WSc] get ping\n");
		break;
	case WStype_PONG:
		// answer to a ping we send
		//USE_SERIAL.printf("[WSc] get pong\n");
		break;
	}
}

String readEEPROM()
{
	int eeprom_address = 0;
	char eeprom_char;
	EEPROM.get(eeprom_address, eeprom_char);
	bool gotSsid = false;
	if (eeprom_char == 'S')
	{
		String ssid = "", pass = "";
		for (int i = 1; i < 50; i++)
		{
			EEPROM.get(i, eeprom_char);
			if (!gotSsid)
			{
				if (eeprom_char == 'P')
				{
					eeprom_address = i + 1;
					gotSsid = true;
					continue;
				}
			}
			else
			{
			}
			// else if (eeprom_char == '.') {}
		}
	}
}

void setup()
{
	USE_SERIAL.begin(115200);
	// EEPROM Saved SSID & PASS
	// [S]ssid_name[P]password.
	EEPROM.begin(50);
	char first_letter_eeprom;
	EEPROM.get(0, first_letter_eeprom);
	if (first_letter_eeprom == 'S')
	{
		Serial.println("Configured!");
		//configured_wireless_appliance = true;
	}
	for (uint8_t t = 4; t > 0; t--)
	{
		delay(1000);
	}
	WiFi.disconnect();

	if (configured_wireless_appliance)
	{
		WiFiMulti.addAP(ap_ssid.c_str(), ap_password.c_str());
		webSocket.begin("192.168.16.110", 8080, "/");

		webSocket.onEvent(webSocketEvent);

		webSocket.setReconnectInterval(5000);

		webSocket.enableHeartbeat(2000, 3000, 2);
		while (WiFiMulti.run() != WL_CONNECTED)
		{
			delay(100);
		}
	}
	else
	{
		WiFi.mode(WIFI_AP_STA);
		WiFi.softAPConfig(APlocal_IP, APgateway, APsubnet);
		WiFi.softAP(esp_ap_ssid, esp_ap_pass, 1, 0, MAXSC);
		Udp.begin(UDPPort);
	}
}

void loop()
{
	if (configured_wireless_appliance)
	{
		WirelessApplianceConfigured();
	}
	else
	{
		WirelessApplianceNotConfigured();
	}
}

void saveDataToEEPROM(const char *ssid, const char *pass)
{
	int eeprom_address = 0;
	EEPROM.put(eeprom_address, 'S');
	for (int i = 1; i < strlen(ssid); i++)
	{
		EEPROM.put(i, ssid[i]);
		eeprom_address = i;
	}
	EEPROM.put(eeprom_address, 'P');
	++eeprom_address;
	for (int i = 0; i < strlen(pass); i++)
	{
		EEPROM.put(eeprom_address + i, pass[i]);
	}
	EEPROM.commit();
}

void WirelessApplianceConfigured()
{
	if (toPing)
	{
		pingTime = millis();
		toPing = false;
	}
	if (millis() - pingTime >= 2000)
	{
		//webSocket.sendTXT("{\"amps\":10.0, \"wifi_number\":\"w0\"}");
		toPing = true;
	}
	if (Serial.available() > 0)
	{
		data = "";
		char c;
		while ((c = Serial.read()) != '}')
		{
			if ((c >= 'a' && c <= 'z') || c == '{' || c == '}' || c == '.' || c == ':' || c == ',' || c == '"' || (c >= '0' && c <= '9'))
				data += c;
		}
		if (data.length() > 0)
		{
			data += '}';
			webSocket.sendTXT(data);
		}
	}
	webSocket.loop();
}

String RemoveDoubleQuotes(char string[])
{
	String new_string = ""; //char new_string[strlen(string)-2];
	int i;
	for (i = 0; i < strlen(string); i++)
	{
		if ((string[i] >= 'a' && string[i] <= 'z') || (string[i] >= 'A' && string[i] <= 'Z') || string[i] == '{' || string[i] == '}' || (int)string[i] == '"' || string[i] == ':' || string[i] == ',')
		{
			new_string += string[i];
		}
	}
	if (new_string.endsWith("\""))
		new_string = new_string.substring(0, new_string.length() - 1);
	return new_string;
}

void WirelessApplianceNotConfigured()
{
	int packetSize = Udp.parsePacket();
	// Serial.println("reading udp");
	if (packetSize)
	{
		int len = Udp.read(packetBuffer, 255);
		Serial.println(len);
		if (len > 0)
		{
			packetBuffer[len] = 0;
		}
		Serial.println(packetBuffer);
		auto error = deserializeJson(jsonBuffer, packetBuffer);
		if (!error)
		{
			Serial.println("deserialization succeeded");
			const char *type = jsonBuffer["type"];
			if (strcmp(type, "connect") == 0)
			{
				Serial.println(type);
				Udp.beginPacket(Udp.remoteIP(), Udp.remotePort());
				Udp.write(("{\"name\":\"" + wifi_name + "\",\"id\":" + wifi_number + "}").c_str());
				Udp.endPacket();
			}
			else if (strcmp(type, "config") == 0)
			{
				const char *ssid = jsonBuffer["ssid"];
				const char *pass = jsonBuffer["pass"];
				Serial.print("ssid ");
				Serial.println(ssid);
				Serial.print("password ");
				Serial.println(pass);
				saveDataToEEPROM(ssid, pass);
			}
		}
		else
		{
			Serial.println(error.c_str());
		}
		Serial.print("From ");
		Serial.print(Udp.remoteIP());
		Serial.print(", port ");
		Serial.println(Udp.remotePort());
		Serial.println(packetBuffer);
	}
}
