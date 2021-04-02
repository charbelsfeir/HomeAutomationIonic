#include <unistd.h>
#include <stdio.h>
#include <sys/socket.h>
#include <stdlib.h>
#include <netinet/in.h>
#include <string.h>
#include <thread>
#include <arpa/inet.h> 
#include <iostream>
#include <functional>
#include <pthread.h>
#include <vector>
#include <appliance.hpp>

namespace HomeAutomation
{
    class Server
    {
    public:
        Server(const char *ip, int port, std::vector<Appliance> *appliances);
        static void openAndListen();
        // void openAndListen(void (*callback)(char*));
        static void listenToSocket(void (*callback)(char *, int, std::vector<Appliance>*));
        static void sendMessage(const char *msg);
    private:
        static int new_socket;
        static int server_fd, valread;
        static struct sockaddr_in address;
        static int opt;
        static int addrlen;
        static char buffer[1024];
        static std::vector<Appliance> *_appliances;
    };
} // namespace HomeAutomation