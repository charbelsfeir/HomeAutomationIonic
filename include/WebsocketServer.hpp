#pragma once
#include <websocketpp/config/asio_no_tls.hpp>
#include <websocketpp/server.hpp>
#include <iostream>
#include <appliance.hpp>
#include <vector>
#include <thread>

using websocketpp::lib::bind;
using websocketpp::lib::placeholders::_1;
using websocketpp::lib::placeholders::_2;

namespace HomeAutomation
{
    typedef websocketpp::server<websocketpp::config::asio> server;
    typedef server::message_ptr message_ptr;
    class WebsocketServer
    {
    public:
        WebsocketServer(int port, void (*callbackFunction)(std::string, server *, std::vector<Appliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value), std::vector<Appliance> *);
        static void init_websocket();
        static void on_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg);
        static void close_websocket();
    private:
        static int port;
        static server echo_server;
        static std::vector<Appliance> *_appliances;
        static void (*callback)(std::string, server *, std::vector<Appliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value);
    };
} // namespace HomeAutomation