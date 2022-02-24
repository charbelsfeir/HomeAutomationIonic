#include <arduino.hpp>
namespace HomeAutomation
{
    Arduino::Arduino()
    {

    }
    
    Arduino::Arduino(std::string com_port = "/dev/ttyACM0", uint32_t baudrate=115200)
    {
        this->com_port = com_port;
        this->baudrate = baudrate;
        this->init();
    }

    void Arduino::init()
    {
        serial = Serial(this->com_port, this->baudrate);
        std::cout << "Openning Device " << serial.openDevice() << "\n";

    }

    void Arduino::sendMessage(std::string message)
    {
        Arduino::queue.insert(Arduino::queue.begin(), message);
    }

    void Arduino::sendAllMessages()
    {
        while (!Arduino::queue.empty())
        {
            std::stringstream ss;
            ss << Arduino::queue.back();
            bool res;
            res = Arduino::serial.print(ss.str());
            Arduino::queue.pop_back();

        }
    }

    char* Arduino::readMessage()
    {
        if (serial.available() > 0)
        {
            char *str;
            str=serial.readString('\n');
            return strdup(str); 
        }
        else
        {
            return "\0";
        }
        
    }

} // namespace HomeAutomation