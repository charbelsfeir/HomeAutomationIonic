#pragma once
#include <wifiappliance.hpp>
#include <websocketpp/config/asio_no_tls.hpp>
#include <websocketpp/server.hpp>
#include <iostream>
#include <appliance.hpp>
#include <vector>
#include <thread>

using websocketpp::lib::bind;
using websocketpp::lib::placeholders::_1;
using websocketpp::lib::placeholders::_2;
namespace asio = websocketpp::lib::asio;
namespace HomeAutomation
{

    typedef websocketpp::server<websocketpp::config::asio> server;
    typedef server::message_ptr message_ptr;
    class WebsocketServer
    {
    public:
        WebsocketServer(int port,
                        void (*callbackApplianceFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                        void (*callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                        void (*callbackNotificationFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                        // void (*callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance>*, websocketpp::connection_hdl, websocketpp::frame::opcode::value),
                        std::vector<Appliance> *,
                        std::vector<WifiAppliance> *wifiAppliances);
        static void init_websocket();
        static void on_appliance_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg);
        static void on_off_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg);
        static void notification_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg);
        static void close_websocket();

    private:
        static asio::io_service service;
        static int port;
        static server appliance_server;
        static server onoff_server;
        static server notification_server;
        static std::vector<Appliance> *_appliances;
        static std::vector<WifiAppliance> *_wifiAppliances;
        static void (*callbackApplianceFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
        static void (*callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
        static void (*callbackNotificationFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
        // static void (*onoff_callback)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance>*, websocketpp::connection_hdl, websocketpp::frame::opcode::value);
    };
} // namespace HomeAutomation