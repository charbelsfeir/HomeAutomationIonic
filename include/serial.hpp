#pragma once
#include <stdlib.h>
#include <termios.h>
#include <iostream>
#include <fcntl.h>
#include <unistd.h>
#include <string.h>
#include <sstream>
#include <sys/ioctl.h>
#include <string.h>


namespace HomeAutomation
{
    class Serial
    {
        public:
            Serial();
            Serial(std::string port, uint32_t baudrate);
            uint32_t openDevice();
            bool print(std::string message);
            void closeDevice();
            int available();
            char* readString(char delimiter);
            std::string readLine();
            char readChar();
        private:
            std::string port;
            uint32_t baudrate;
            int fd;
    };

}