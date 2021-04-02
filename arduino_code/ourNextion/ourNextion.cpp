#include "Arduino.h"
#include "ourNextion.h"
ourNextion::ourNextion(Stream &stream, bool flushSerialBeforeTx)
    : m_serialPort(stream)
    , m_timeout(500)
    , m_flushSerialBeforeTx(flushSerialBeforeTx)
    {
	}
void ourNextion::sendData(String page,String type,String var)
{
	page+=".";
	page+=type;
	page+="=";
	page+="\"";
	page+=var;
	page+="\"";
     if (m_flushSerialBeforeTx)
    m_serialPort.flush();

  m_serialPort.print(page);
  for(int i=1;i<=3;i++)
  m_serialPort.write(0xFF);
}
void ourNextion::sendData(String page,String type,int var)
{
	page+=".";
	page+=type;
	page+="=";
	page+=var;
	if (m_flushSerialBeforeTx)
    m_serialPort.flush();
    m_serialPort.print(page);
	for(int i=1;i<=3;i++)
	m_serialPort.write(0xff);
}
void ourNextion::sendData(String page,String type,float var)
{
	page+=".";
	page+=type;
	page+="=";
	page+=var;
	if (m_flushSerialBeforeTx)
    m_serialPort.flush();
    m_serialPort.print(page);
	for(int i=1;i<=3;i++)
	m_serialPort.write(0xff);
}
void ourNextion::sendCommand(String command)
{
	if (m_flushSerialBeforeTx)
    m_serialPort.flush();
    m_serialPort.print(command);
	for(int i=1;i<=3;i++)
	m_serialPort.write(0xff);
}
