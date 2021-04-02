#include <screen.hpp>
// using namespace serial;
namespace HomeAutomation
{
    Screen::Screen()
    {
    }

    Screen::Screen(std::string com_port = "/dev/ttyUSB0", uint32_t baudrate = 115200)
    {
        this->com_port = com_port;
        this->baudrate = baudrate;
        init();
        // loadConfig();
    }

    void Screen::init()
    {
        // serial::Serial _serial(com_port, baudrate);
        serial = Serial(this->com_port, this->baudrate);
        std::cout << "Openning Device " << serial.openDevice() << "\n";
    }

    void Screen::sendMessage(std::string message)
    {
        sendCommand(message);
    }

    void Screen::sendMessage(std::string widget, std::string type, std::string value)
    {
        std::stringstream ss;
        if(type=="txt")
            ss << widget << "." << type << "=\"" << value << "\"";
        else
        {
            ss << widget << "." << type << "=" << value;

        }
        sendCommand(ss.str());
    }
    void Screen::sendMessage(std::string widget, std::string type, int value)
    {
        std::stringstream ss;
        if(type=="txt")
            ss << widget << "." << type << "=\"" << value << "\"";
        else
        {
            ss << widget << "." << type << "=" << value;

        }
        
        sendCommand(ss.str());
    }
    void Screen::sendMessage(std::string widget, std::string type, float value)
    {
        std::stringstream ss;
        if(type=="txt")
            ss << widget << "." << type << "=\"" << value << "\"";
        else
        {
            ss << widget << "." << type << "=" << value;

        }
        sendCommand(ss.str());
    }

    void Screen::sendCommand(std::string message)
    {
        Screen::queue.push_back(message);
    }

    void Screen::sendAllMessages()
    {
        while (!Screen::queue.empty())
        {
            std::stringstream ss;
            ss << Screen::queue.back() << "\xff\xff\xff";
            // std::cout << ss.str() << std::endl;

            bool res = Screen::serial.print(ss.str());
            // std::cout << "Sending to screen " << ss.str() << " " << res << std::endl;

            Screen::queue.pop_back();
            // usleep(750);
            std::this_thread::sleep_for(std::chrono::milliseconds(25));

        }
    }

    std::string Screen::readMessage()
    {
        if (serial.available() > 0)
        {
            return serial.readLine();
        }
        return "";
    }

    std::string Screen::getDate()
    {
        time_t now = time(0);
        tm *ltm = localtime(&now);
        std::stringstream datetime;
        datetime << ltm->tm_mday << "/" << 1 + ltm->tm_mon << "/" << 1900 + ltm->tm_year;
        return datetime.str();
    }

    std::string Screen::getTime()
    {
        time_t now = time(0);
        tm *ltm = localtime(&now);
        std::stringstream datetime;
        datetime << ltm->tm_hour << ":" << ltm->tm_min << ":" << ltm->tm_sec;
        return datetime.str();
    }

    void Screen::updateScreenData()
    {
        sendMessage("dates", "txt", this->getDate());
        sendMessage("times", "txt", this->getTime());
    }

    void Screen::wakeup()
    {
        sendCommand("sleep=0");
    }
} // namespace HomeAutomation