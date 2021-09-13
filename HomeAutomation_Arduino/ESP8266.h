#ifndef ESP8266_H
#define ESP8266_H
#include <splitFunction.h>
bool messageSent = false;
void runs()
{
  String received = "";
  char c;
  if (Serial2.available())
  {
    if ((char)Serial2.read() == '#')
    {
      while ((c = (char)Serial2.read()) != '#')
      {
        if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '!' && c <= '>'))
          received += c;
      }
      STRING s(received);
      if (received == "reqTemp" || s.contain("qTem") || s.contain("Temp"))
      {

        Serial2.print("#h." + String(currentHeaterTemp) + ".H." + String(currentHouseTemp) + ".#");
        Serial.print("#h." + String(currentHeaterTemp) + ".H." + String(currentHouseTemp) + ".#");
      }
      else if (received == "reqStats" || s.contain("reqSa") || s.contain("qSta") || s.contain("Stats")) //if(received=="stats")
      {
        //Serial.println("Sending");
        //delay(100);
        String x = "@";
        x += (lastPowerSource == STATUS_MOTOR) ? "M" : (lastPowerSource == STATUS_EDL) ? "E"
                                                                                       : "N";
        x += "#";
        for (int i = 0; i < 9; i++)
        {
          x += String(i) + '.' + String(appliances_pins_status[i]) + '.' + '#';
        }
        x += String(multimeter.getTotalPower()) + "#";
        x += "#h." + String(currentHeaterTemp) + ".H." + String(currentHouseTemp) + ".#";
        x += "!";
        Serial.print(x);
        Serial2.print(x.c_str());
      }
      else if (received == "connected" || s.contain("con") || s.contain("ect") || s.contain("ted"))
      {
        clientsConnected++;
      }
      else if (received == "disconnected" || s.contain("dis") || s.contain("scon"))
      {
        clientsConnected--;
      }
      /*else if(received=="reqSongs" || str.contain("qSon") || str.contain("ongs"))
          {
              Serial2.print('$');
              for(int i=0;i<songsAvailable;i++)
              {
                Serial2.print("#!"+songs[i]+"!@");
              }
              Serial2.print('$');
          }*/
      else if (s.contain("ONOFF"))
      {
        Serial.println("ONOFF");
        String *string = s.split('.');
        if (string[2] == "on")
        {
          appliances_pins_status[string[1].toInt() - 1] = 1;
          turnOnOff();
        }
        else if (string[2] == "off")
        {
          appliances_pins_status[string[1].toInt() - 1] = 0;
          turnOnOff();
        }
        /*String x = "!";
        x += "@.";
        x += (lastPowerSource == STATUS_MOTOR) ? "M" : (lastPowerSource == STATUS_EDL) ? "E"
                                                                                       : "N";
        x += ".#";
        for (int i = 0; i < 9; i++)
        {
          x += "@." + String(i) + '.' + String(appliances_pins_status[i]) + '.' + '#';
        }
        x += "!";
        Serial.print(x);
        Serial2.print(x.c_str());*/
      }
      else if (received = "reqNotifitcation" || s.contain("reqN") || s.contain("qNoti") || s.contain("fica") || s.contain("cation"))
      {
        /*if (alert1Message.length() != 0)
        {
          alert1Message = "<" + alert1Message + ">";
          Serial2.println(alert1Message.c_str());
          alert1Message = "";
          Serial.println("Notification1");
        }
        else if (alert2Message.length() != 0)
        {
          alert2Message = "<" + alert2Message + ">";
          Serial2.println(alert2Message.c_str());
          alert2Message = "";
          Serial.println("Notification2");
        }
        else if (alert3Message.length() != 0)
        {
          alert3Message = "<" + alert3Message + ">";
          Serial2.println(alert3Message.c_str());
          alert3Message = "";
          Serial.println("Notification3");
        }
        else
        {
          Serial2.println("Nothing");
        }*/
      }
      received = "";
    }
  }
}
/*void runs()
{
  while(Serial3.available())
  {
    char c;
    String received="";
    if((char)Serial3.read()=='%')
    {
      STRING s(received);
      while((c=(char)Serial3.read())!='%')
      {
        if((c>='a' && c<='z') || (c>='A' && c<='Z') || (c>='!' && c<='>'))
         received+=c;
      }
      if(received=="reqTemp" || s.contain("Temp") || s.contain("req"))
      {
        Serial3.print("%#h."+String(heaterTemperature)+".H."+String(houseTemperature)+".#%");
      }
      else if(received=="reqStats")
      {
        String x="!";
        for(int i=1,j=0;i<10;i++,j++)
        {
              x+="@."+String(j)+'.'+String(T[i])+'.'+'#';
        }
        x+="!";
        Serial3.print("%"+x+"%");
      }
      else if(s.startWith("ONOFF"))
      {
        String *string=s.split('.');
        if(string[2]=="on")
          T[string[1].toInt()]=1;
        else if(string[2]=="off")
          T[string[1].toInt()]=0;
        turnOnOff();
      }
    }
  }
}*/
#endif
