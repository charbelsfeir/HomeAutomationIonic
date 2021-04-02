#ifndef	Nextion_H
#define	Nextion_H
#include <ourNextion.h>
#include "TempHumi.h"
#include "rtcLibrary.h"
#include "CurrentVoltage.h"
#include "WaterLevel.h"
void hidePins(int pin)
{
  str="vis "+buttons_state[pin]+",0";
  nextion.sendCommand(str);
}
void showPins(int pin)
{
  str="vis "+buttons_state[pin]+",1";
  nextion.sendCommand(str);
}
void enableOutput()
{
  String str;
  for(int i=0;i<2;i++)
  {
    str="tsw "+disabledButtons[i]+",1";
    nextion.sendCommand(str);
  }
}
void readFromNextion()
{
	String string="";
    while(Serial1.available())
    {
		char c=(char)Serial1.read();
    	int i=cToi(c);
    	switch(c)
    	{
    		case '1':
	    	{
	      		if(T[i]==0)
	      		{
	        		T[i]=1;
	      		}
	      		else T[i]=0;
	      		break;
	    	}
    		case '2':
	    	{
	      		if(T[i]==0)
	      		{
	        		T[i]=1;
	      		}
	      		else T[i]=0;
	      		break;
	    	}
	    	case '3':
		    {
		      if(T[i]==0)
		      {
		         T[i]=1;
		         //heaterLastStatus="ON";
		      }
		      else 
		      {
		        T[i]=0; 
		        heaterLastStatus="OFF";
		      }
		      break;
		    }
	     	case '4':
		    {
		      if(T[i]==0)
		      {
		        T[i]=1;
		        //heaterLastStatus="ON";
		      }
		      else 
		      {
		        T[i]=0;
		        heaterLastStatus="OFF";
		      }
		      break;
		    }
		    case '5':
		    {
		      if(T[i]==0)
		      {
		        T[i]=1;
		      }
		      else T[i]=0;
		      break;
		    }
		    case '6':
		    {
		       if(T[i]==0)
		       {
		         T[i]=1;
		       }
		       else T[i]=0;
		       break;
		    }
		    case '7':
		    {
		      if(T[i]==0)
		      {
		        T[i]=1;
		      }
		      else T[i]=0;
		      break;
		    }
		    case '8':
		    {
		      if(T[i]==0)
		      {
		        T[i]=1;
		      }
		      else T[i]=0;
		      break;
		    }
		    case '9':
		    {
		       if(T[i]==0)
		       {
		        T[i]=1;
		       }
		       else 
		       {
		          T[i]=0;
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
	          while((s=(char)Serial1.read())!='.')
	          {
	            string+=s;
	          }
	          h=string.toInt();
	          string="";
	          if((char)Serial1.read()=='m')
	          while((s=(char)Serial1.read())!='.')
	          {
	              string+=s;
	          }
	          m=string.toInt();
	          string="";
	          setTime(m,h);
	          break;
	        }
	        case 'o':
	        {
              tankLevel.sendWarning=false;
	            turnOnPins();
	            break;
	        }
	        case 'R':
	        {
	            var=c;
	            break;
	        }
          	case 'O':
          	{
            	var=c;
            	break;
          	}
	        case 'd':
	        {
	          while((s=(char)Serial1.read())!='.')
	          {
	            string+=s;
	          }
	          d=string.toInt();
	          string="";
	          if((char)Serial1.read()=='m')
	          while((s=(char)Serial1.read())!='.')
	            {
	              string+=s;
	            }
	            m=string.toInt();
	            string="";
	            if((char)Serial1.read()=='Y')
	            while((s=(char)Serial1.read())!='.')
	            {
	               string+=s;                  
	            }
	            y=string.toInt();
	            string="";
	            setDate(d,m,y);
	            break;
	          }
	        case 's':
	        {
	            str="s.";
	            while((char)Serial1.read()!='.')
	            {}
	            while((s=(char)Serial1.read())!='.')
	            {
	              str+=s;
	              delay(5);
	            }
	            str+=".p.";  
	            delay(5);
	            if((char)Serial1.read()=='p')
	            {
	                  
	              while((char)Serial1.read()!='.')
	              {}
	              while((s=(char)Serial1.read())!='.')
	              str+=s;
	              str+=".";
	              Serial2.print(str);
	              str="";
	            }
	            break;
	        }
	        case 'c':
	        {
	            str="";
	            while((c=(char)Serial1.read())!='.')
	              str+=c;
	            setHeaterLimit(str.toInt());
	            break;
	        }
	        case 'T':
	        {
	            str="";
	            while((c=(char)Serial1.read())!='#')
	            {
	              str+=c;
	            }
	            splitTimerMessage(str,'.');
	            break;
	        }
	        case 'A':
	        {
	            str="";
	            while((c=(char)Serial1.read())!='#')
	            {
	              str+=c;
	            }
	            splitAlarmMessage(str,'.');
	            break;
	        }
         case '#':
         {
            str="";
            while((c=(char)Serial1.read())!='#')
            {
              str+=c;
            }
            break;
         }
         case 'E':
         {
           str="";
           while((c=(char)Serial1.read())!='!')
           {
              str+=c;
           }
           Serial.println("Before : "+str);
           setEDLLimit(str);
           break;
         }
         case 'M':
         {
            str="";
            while((c=(char)Serial1.read())!='!')
              str+=c;
            Serial.println("Before : "+str);
            setMotorLimit(str);
            break;
         }
        }
    }
}
void requestingLogs(String str)
{
  Serial3.print("#");
  Serial3.print(str);
  Serial3.print("#");
}
void sendTankWarning()
{
  //nextion.sendData("j0","val",getTankLevel());
  nextion.sendCommand("vis over,1");
  nextion.sendData("over","txt","Refill Tank");
  //Serial3.println("#sr!FodeLBarmil.wav#");
  /*nextion.sendData("n120","val",getTankLevel());*/
}
void dataSentToNextion()
{
  runs();
  nextion.sendData("times","txt",getTime());
  nextion.sendData("dates","txt",getDate());//https://cdn.instructables.com/FTF/LDHW/IFPONE85/FTFLDHWIFPONE85.LARGE.jp
  if(myRTC.seconds%3==0 && sent==false)
  {
    heaterTemperature=(int)getHeaterTemp();
    nextion.sendData("n5","val",heaterTemperature);
    nextion.sendData("n120","val",tankLevel.getWaterLevel(sendTankWarning));
    nextion.sendData("j0","val",tankLevel.getWaterLevel(sendTankWarning));
    nextion.sendData("timer","val",(int)tankLevel.getVoidDistance());
    sent=true;
  }
  if(myRTC.minutes%2==0 && myRTC.seconds==0)
  {
    nextion.sendData("edlLimit","txt",String(limitAmp_EDL));
    nextion.sendData("motorLimit","txt",String(limitAmp_Motor));
    nextion.sendData("config.t6","txt",String(limitHeaterTemp));
  }
  else if(myRTC.seconds%2!=0)
    sent=false;
  //nextion.sendData("n120","val",tankLevel.getWaterLevel(sendTankWarning));
  //nextion.sendData("j0","val",t);
  houseTemperature=(int)dht.readTemperature(false);
  nextion.sendData("n0","val",houseTemperature);
  nextion.sendData("n1","val",(int)dht.readHumidity());
  if(currentTime!=(myRTC.seconds+myRTC.minutes+myRTC.hours))
  {
    UpdateTime();//int x=myRTC.seconds
    nextion.sendData("n3","txt",String(multimeter.getTotalPower()));
    nextion.sendData("n4","val",multimeter.getWatt());
    nextion.sendData("n2","val",multimeter.getVoltage());
    for(int i=0,j=A0;i<9;i++,j++)
    {
      nextion.sendData(textBoxes[i],"txt",String(multimeter.ammeters[i].getPinPower()));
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
  if(ISPRESSED && IRsensor==false)
  {
    nextion.sendCommand("sleep=0");
    Serial.println("Exit Sleep");
    IRsensor=true;
  }
  if(NOTPRESSED)
  {
    IRsensor=false;
  }
}
#endif
//	Other FUNCTIONS
//				Convert Char TO Int
