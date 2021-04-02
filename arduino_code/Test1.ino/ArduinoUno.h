#ifndef ArduinoUno_H
#define ArduinoUno_H
#include <Arduino.h>
#define WRITING	"sw"
#define	READING	"sr"
class ArduinoUno
{
	public :
		//ArduinoUno(Stream &serial,float sec);
    ArduinoUno(int adr);
		void sendMessageToUno(String message,String state);
		void readUnoMessage();
	private :
    int address;
		//Stream &serial_;
		String messageSent="";
		String messageReceived="";
		int acknowledgment;
		bool timeOut();
		long long timeout;
		long long timeElapsed=0;
		void resetTime();
		void translateMessage(String str);
		void clearBuffer();
};
#endif
