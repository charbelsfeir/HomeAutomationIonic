#include <server.hpp>

namespace HomeAutomation
{
    int Server::opt = 1;
    int Server::addrlen = sizeof(address);
    int Server::server_fd, Server::new_socket, Server::valread;
    struct sockaddr_in Server::address;
    char Server::buffer[1024] = {0};
    std::vector<Appliance> *Server::_appliances;
    Server::Server(const char *ip, int port, std::vector<Appliance> *appliances)
    {
        address.sin_family = AF_INET;
        address.sin_port = htons(port);
        if (inet_pton(AF_INET, ip, &address.sin_addr) <= 0)
        {
            std::cout << "\nInvalid address/ Address not supported \n";
            //return -1;
        }
        _appliances = appliances;
    }

    void Server::openAndListen()
    // void Server::openAndListen(void (*callbackFunc)(char *msg))
    {
        if ((server_fd = socket(AF_INET, SOCK_STREAM, 0)) == 0)
        {
            perror("socket failed");
            exit(EXIT_FAILURE);
        }

        // Forcefully attaching socket to the port 8080
        if (setsockopt(server_fd, SOL_SOCKET, SO_REUSEADDR | SO_REUSEPORT,
                       &opt, sizeof(opt)))
        {
            perror("setsockopt");
            exit(EXIT_FAILURE);
        }
        if (bind(server_fd, (struct sockaddr *)&address,
                 sizeof(address)) < 0)
        {
            perror("bind failed");
            exit(EXIT_FAILURE);
        }
        if (listen(server_fd, 50) < 0)
        {
            perror("listen");
            exit(EXIT_FAILURE);
        }
        //pthread_t ptid;
        //pthread_create(&ptid, this->listenToSocket, &callbackFunc);
        //std::thread th(Server::listenToSocket, std::ref(callback));
        //th.detach();
    }
    void Server::listenToSocket(void (*callbackFunc)(char *msg, int bytesToRead, std::vector<Appliance> *appliances))
    {
        while (true)
        {
            if ((new_socket = accept(server_fd, (struct sockaddr *)&address, (socklen_t *)&addrlen)) < 0)
            {
                perror("accept");
                exit(EXIT_FAILURE);
            }
            valread = read(new_socket, buffer, 1024);
            //strcpy(msg, this->buffer);
            callbackFunc(buffer, valread, _appliances);
            //strcpy(buffer, "");
            std::this_thread::sleep_for(std::chrono::milliseconds(50));

        }
    }

    void Server::sendMessage(const char *msg)
    {
        send(new_socket , msg , strlen(msg) , 0 );
    }
} // namespace HomeAutomation