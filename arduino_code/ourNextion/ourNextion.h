#ifndef ourNextion_h
#define ourNextion_h
#include <Arduino.h>
//#include "application.h"
class ourNextion
{
	public :
		ourNextion(Stream &stream, bool flushSerialBeforeTx=true);
		void sendData(String,String,String);
		void sendData(String,String,int);
		void sendData(String,String,float);
		void sendCommand(String);
		void getData(String);
		//String receive(SoftwareSerial);
		String data[10];
	private :
		Stream &m_serialPort;
		bool m_flushSerialBeforeTx;
		uint32_t m_timeout;
};
#endif
