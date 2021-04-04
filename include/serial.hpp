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
#include <errno.h> // Error integer and strerror() function

namespace HomeAutomation
{
    class Serial
    {
    public:
        Serial();
        Serial(std::string port, int baudrate);
        int openDevice();
        bool print(std::string message);
        void closeDevice();
        int available();
        char *readString(char delimiter);
        std::string readLine();
        char readChar();

    private:
        std::string port;
        int baudrate;
        int fd;
    };

}