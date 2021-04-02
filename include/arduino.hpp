#pragma once
#include <serial.hpp>
#include <fstream>
#include <sstream>
#include <vector>
#include <chrono>
#include <thread>
#include <string.h>

namespace HomeAutomation
{
    class Arduino
    {
    public:
        Arduino();
        Arduino(std::string com_port, uint32_t baudrate);
        void sendMessage(std::string message);
        char* readMessage();
        void sendAllMessages();
        static std::vector<std::string> queue;

    private:
        void init();
        std::string com_port;
        uint32_t baudrate;
        std::string message;
        Serial serial;
    };
} // namespace HomeAutomation