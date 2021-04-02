#pragma once
#include <serial.hpp>
#include <sstream>
#include <ctime>
#include <vector>
#include <chrono>
#include <thread>

#define SCREEN_EOF "\xff\xff\xff"

// using namespace serial;
namespace HomeAutomation
{
    class Screen
    {
    public:
        Screen();
        Screen(std::string com_port, uint32_t baudrate);
        void sendMessage(std::string message);
        void sendMessage(std::string widget, std::string type, std::string value);
        void sendMessage(std::string widget, std::string type, int value);
        void sendMessage(std::string widget, std::string type, float value);
        void sendAllMessages();
        std::string readMessage();
        void updateScreenData();
        void wakeup();
        static std::vector<std::string> queue;
    private:
        void init();
        std::string getDate();
        std::string getTime();
        Serial serial;
        void sendCommand(std::string message);
        std::string com_port;
        uint32_t baudrate;
        std::string message;
    };
} // namespace HomeAutomation
