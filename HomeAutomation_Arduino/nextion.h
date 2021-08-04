#ifndef Nextion_H
#define Nextion_H
#include <ourNextion.h>
#include "public_variables.h"
#include "temp_humi.h"
#include "rtcLibrary.h"
#include "power_control.h"
#include "WaterLevel.h"
void hidePins(int pin)
{
	String str = "vis " + String(screenAppliancesState[pin]) + ",0";
	nextion.sendCommand(str);
}
void showPins(int pin)
{
	String str = "vis " + String(screenAppliancesState[pin]) + ",1";
	nextion.sendCommand(str);
}
void enableOutput()
{
	String str;
	for (int i = 0; i < 2; i++)
	{
		str = "tsw " + String(disabledMotorButtons[i]) + ",1";
		nextion.sendCommand(str);
	}
}
void readFromNextion()
{
	String string = "";
	while (NEXTION_SERIAL.available())
	{
		char c = (char)NEXTION_SERIAL.read();
		int i;
		if (c >= '1' && c <= '9')
			i = (c - '0') - 1;
		switch (c)
		{
		case '1':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '2':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '3':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
				//heaterLastStatus="ON";
			}
			else
			{
				appliances_pins_status[i] = 0;
				heaterEdlLastStatus = HEATER_OFF;
			}
			break;
		}
		case '4':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
				//heaterLastStatus="ON";
			}
			else
			{
				appliances_pins_status[i] = 0;
				heaterMotorLastStatus = HEATER_OFF;
			}
			break;
		}
		case '5':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '6':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '7':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '8':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
				appliances_pins_status[i] = 0;
			break;
		}
		case '9':
		{
			if (appliances_pins_status[i] == 0)
			{
				appliances_pins_status[i] = 1;
			}
			else
			{
				appliances_pins_status[i] = 0;
				//refIsOff=true;
			}
			break;
		}
		case 'I':
		{
			Serial2.write(c);
			break;
		}
		case 'a':
		{
			Serial2.print('+');
			break;
		}
		case 'h':
		{
			char s;
			while ((s = (char)NEXTION_SERIAL.read()) != '.')
			{
				string += s;
			}
			int h = string.toInt();
			string = "";
			if ((char)NEXTION_SERIAL.read() == 'm')
				while ((s = (char)NEXTION_SERIAL.read()) != '.')
				{
					string += s;
				}
			int m = string.toInt();
			string = "";
			setTime(m, h);
			break;
		}
		case 'o':
		{
			tankLevel.sendWarning = false;
			turnOnOverloadedPins();
			break;
		}
		/*case 'R':
		{
			var = c;
			break;
		}
		case 'O':
		{
			var = c;
			break;
		}*/
		case 'd':
		{
			char s;
			while ((s = (char)NEXTION_SERIAL.read()) != '.')
			{
				string += s;
			}
			int d = string.toInt();
			string = "";
			if ((char)NEXTION_SERIAL.read() == 'm')
				while ((s = (char)NEXTION_SERIAL.read()) != '.')
				{
					string += s;
				}
			int m = string.toInt();
			string = "";
			if ((char)NEXTION_SERIAL.read() == 'Y')
				while ((s = (char)NEXTION_SERIAL.read()) != '.')
				{
					string += s;
				}
			int y = string.toInt();
			string = "";
			setDate(d, m, y);
			break;
		}
		case 's':
		{
			String str = "s.";
			char s;
			while ((char)NEXTION_SERIAL.read() != '.')
				;
			while ((s = (char)NEXTION_SERIAL.read()) != '.')
			{
				str += s;
				delay(5);
			}
			str += ".p.";
			delay(5);
			if ((char)NEXTION_SERIAL.read() == 'p')
			{

				while ((char)NEXTION_SERIAL.read() != '.')
				{
				}
				while ((s = (char)NEXTION_SERIAL.read()) != '.')
					str += s;
				str += ".";
				Serial2.print(str);
				str = "";
			}
			break;
		}
		case 'c':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '.')
				str += c;
			setHeaterLimit(str.toInt());
			break;
		}
		case 'T':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '#')
			{
				str += c;
			}
			translateTimerMessage(str, '.');
			break;
		}
		case 'A':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '#')
			{
				str += c;
			}
			translateAlarmMessage(str, '.');
			break;
		}
		case '#':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '#')
			{
				str += c;
			}
			break;
		}
		case 'E':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '!')
			{
				str += c;
			}
			Serial.println("Before : " + str);
			setEDLLimit(str);
			break;
		}
		case 'M':
		{
			String str = "";
			while ((c = (char)NEXTION_SERIAL.read()) != '!')
				str += c;
			Serial.println("Before : " + str);
			setMotorLimit(str);
			break;
		}
		}
	}
}
/*void requestingLogs(String str)
{
	Serial3.print("#");
	Serial3.print(str);
	Serial3.print("#");
}*/
void sendTankWarning()
{
	//nextion.sendData("j0","val",getTankLevel());
	nextion.sendCommand("vis over,1");
	nextion.sendData("over", "txt", "Refill Tank");
	//Serial3.println("#sr!FodeLBarmil.wav#");
	/*nextion.sendData("n120","val",getTankLevel());*/
}
void dataSentToNextion()
{
	runs();
	nextion.sendData("times", "txt", getTime());
	nextion.sendData("dates", "txt", getDate()); //https://cdn.instructables.com/FTF/LDHW/IFPONE85/FTFLDHWIFPONE85.LARGE.jp
	if (myRTC.seconds % 3 == 0 && isDataSentToScreen == false)
	{
		currentHeaterTemp = (int)getHeaterTemp();
		nextion.sendData("n5", "val", currentHeaterTemp);
		nextion.sendData("n120", "val", tankLevel.getWaterLevel(sendTankWarning));
		nextion.sendData("j0", "val", tankLevel.getWaterLevel(sendTankWarning));
		nextion.sendData("timer", "val", (int)tankLevel.getVoidDistance());
		isDataSentToScreen = true;
	}
	if (myRTC.minutes % 2 == 0 && myRTC.seconds == 0)
	{
		nextion.sendData("edlLimit", "txt", String(limitAmp_EDL));
		nextion.sendData("motorLimit", "txt", String(limitAmp_Motor));
		nextion.sendData("config.t6", "txt", String(heaterTempLimit));
	}
	else if (myRTC.seconds % 2 != 0)
		isDataSentToScreen = false;
	//nextion.sendData("n120","val",tankLevel.getWaterLevel(sendTankWarning));
	//nextion.sendData("j0","val",t);
	currentHouseTemp = (int)dht.readTemperature(false);
	currentHeaterTemp = getHeaterTemp();
	nextion.sendData("n0", "val", currentHouseTemp);
	nextion.sendData("n1", "val", (int)dht.readHumidity());
	if (currentTime != (myRTC.seconds + myRTC.minutes + myRTC.hours))
	{
		UpdateTime(); //int x=myRTC.seconds
		nextion.sendData("n3", "txt", String(multimeter.getTotalPower()));
		nextion.sendData("n4", "val", multimeter.getWatt());
		nextion.sendData("n2", "val", multimeter.getVoltage());
		for (int i = 0, j = A0; i < 9; i++, j++)
		{
			nextion.sendData(screenTextBoxes[i], "txt", String(multimeter.ammeters[i].getPinPower()));
		}
		//currentDisplay=true;
	}
	//  if(currentDisplay==true)
	//  {
	//    nextion.sendData("n3","txt",String(multimeter.getTotalPower()));
	//    nextion.sendData("n4","val",multimeter.getWatt());
	//    nextion.sendData("n2","val",multimeter.getVoltage());
	//    for(int i=0,j=A0;i<9;i++,j++)
	//    {
	//      nextion.sendData(textBoxes[i],"txt",String(multimeter.ammeters[i].getPinPower()));
	//    }
	//    currentDisplay=false;
	//  }
	if (ISPRESSED && IR_Sensor_Status == false)
	{
		Serial.println("IR SENSOR STATUS " + IR_Sensor_Status ? "ON" : "OFF");
		nextion.sendCommand("sleep=0");
		Serial.println("Exit Sleep");
		IR_Sensor_Status = true;
	}
	if (NOTPRESSED)
	{
		IR_Sensor_Status = false;
	}
}
#endif
//	Other FUNCTIONS
//				Convert Char TO Int
