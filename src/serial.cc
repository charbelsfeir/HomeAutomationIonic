#include <serial.hpp>
// #include <serialib/serialib.h>
namespace HomeAutomation
{
    Serial::Serial()
    {
    }

    Serial::Serial(std::string port, int baudrate)
    {
        this->port = port;
        this->baudrate = baudrate;
    }

    int Serial::openDevice()
    {
        this->fd = open(this->port.c_str(), O_RDWR | O_NONBLOCK | O_NOCTTY);
        struct termios options;
        tcgetattr(fd, &options);
        // options.c_cflag |= PARENB;
        // options.c_lflag &= ~ICANON;
        // options.c_lflag &= ~ECHO;
        // options.c_lflag &= ~ECHOE;
        // options.c_lflag &= ~ISIG;
        // options.c_iflag &= ~(IXON | IXOFF | IXANY);
        // options.c_iflag &= ~(IGNBRK | BRKINT | PARMRK | ISTRIP | INLCR | IGNCR | ICRNL);
        options.c_cc[VTIME] = 5;
        options.c_cc[VMIN] = 0;
        speed_t speed;
        switch (this->baudrate)
        {
        case 9600:
            speed = B9600;
            break;
        case 115200:
            speed = B115200;
            break;
        default:
            return -1;
        }
        std::cout << "Baudrate " << speed << std::endl;
        cfsetispeed(&options, this->baudrate);
        cfsetospeed(&options, this->baudrate);
        // cfsetispeed(&options, speed);
        // cfsetospeed(&options, speed);
        // ioctl(this->fd, TCSETS2, &options);
        tcflush(this->fd, TCIFLUSH);
        if (tcsetattr(this->fd, TCSANOW, &options) != 0)
        {
            std::cout << "Error setting serial port configuration" << std::endl;
            //printf("Error %i from tcsetattr: %s\n", errno, strerror(errno));
            return 0;
        }
        return 1;
    }

    bool Serial::print(std::string message)
    {
        /*try
        {*/
        int res = write(this->fd, message.c_str(), message.length());
        // std::cout << "Writing Result " << res << " " << message.length() << std::endl;
        return res == message.length();
        /*}
        catch(const std::exception& e)
        {
            std::cerr << e.what() << '\n';
            return false;
        }*/
    }

    void Serial::closeDevice()
    {
        close(this->fd);
    }

    int Serial::available()
    {
        int nBytes;
        ioctl(this->fd, FIONREAD, &nBytes);
        return (uint32_t)nBytes;
    }

    char Serial::readChar()
    {
        char buf;
        //try
        //{
        int x = read(this->fd, &buf, 1);
        if (x > 0)
        {
            char c = buf;
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '!' || c == '@' || c == ':' || c == '/' || c == '\n')
            {
                // std::cout << "here " << (int)c << " | " << c << std::endl;
                return c;
            }
            else
                return '\0';
        }
        /*}
        catch(const std::exception& e)
        {
            std::cerr << e.what() << '\n';
            return '\0';
        }*/
    }

    char *Serial::readString(char delimiter)
    {
        char resultMessage[50];
        uint8_t idx = 0;
        // std::string resultMessage = "";
        while (this->available() > 0)
        {
            char c = this->readChar();
            // std::cout << c << std::endl;
            if (idx == 48)
            {
                resultMessage[idx] = '\0';
                break;
            }
            if (c == delimiter)
            {
                resultMessage[idx] = '\0';
                break;
            }
            if (c != '\0')
            {
                // std::cout << "Arduino data " << (int)c << " " << c << std::endl;
                resultMessage[idx] = c;
                idx++;
            }
        }
        resultMessage[idx] = '\0';
        // std::cout << "Arduino " << resultMessage << std::endl;

        return strdup(resultMessage);
    }

    std::string Serial::readLine()
    {
        std::string msg = "";
        while (this->available() > 0)
        {
            char c = this->readChar();
            if (c != '\0')
            {
                msg += c;
            }
        }
        return msg;
    }
} // namespace HomeAutomation