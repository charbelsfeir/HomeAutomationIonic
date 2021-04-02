#include <stdlib.h>
#include <termios.h>
#include <string.h>
#include <iostream>
#include <fcntl.h>
#include <unistd.h>
#include <sstream>
#include <sys/ioctl.h>
#include <thread>
int available(int fd)
{
    int nBytes;
    ioctl(fd, FIONREAD, &nBytes);
    return (uint32_t)nBytes;
}
int main()
{
    int fd = open("/dev/ttyACM0", O_RDWR | O_NONBLOCK);
    struct termios options;
    tcgetattr(fd, &options);
    options.c_cflag |= PARENB;
    options.c_iflag &= ~(IXON | IXOFF | IXANY);
    options.c_iflag &= ~(IGNBRK | BRKINT | PARMRK | ISTRIP | INLCR | IGNCR | ICRNL);
    options.c_cc[VTIME] = 10;
    options.c_cc[VMIN] = 0;
    cfsetispeed(&options, B115200);
    cfsetospeed(&options, B115200);
    char eof[] = "\xff\xff\xff";
    // char str[] = "IO:35:ON\n";
    char str[] = "sleep=0\xff\xff\xff";
    std::stringstream ss;
    ss << "n12.txt=\"7.55\"" << eof;
    // ss << "IO:35:ON\n";
    int res;// = write(fd,str,sizeof(str));
    std::this_thread::sleep_for(std::chrono::milliseconds(50));

    res = write(fd,ss.str().c_str(),ss.str().length());
    //usleep(750);
    std::cout << res << std::endl;
    char str1[] = "n5.val=100";
    //int res = write(fd,str1,sizeof(str1));
    //res=write(fd, eof, sizeof(eof));
    /*while (true)
    {
        // res = write(fd,ss.str().c_str(),ss.str().length());
        
        int ava = available(fd);
        if (ava > 0)
        {
            // std::cout << "AVA " << ava << std::endl;

            char buf[256];
            memset(&buf, '\0', sizeof(buf));
            int x = read(fd, &buf, sizeof(buf));
            if(x>0)
            std::cout << buf << std::endl;
        }
       //sleep(1);
    }*/
    // std::cout << res << std::endl;

    //usleep(750);
    close(fd);
    // tcsetattr(fd, TCSANOW, &newtio);
    return 0;
}