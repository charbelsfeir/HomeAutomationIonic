#include <WebsocketServer.hpp>

namespace HomeAutomation
{
    int WebsocketServer::port;
    server WebsocketServer::appliance_server;
    server WebsocketServer::onoff_server;
    server WebsocketServer::notification_server;
    std::vector<Appliance> *WebsocketServer::_appliances;
    std::vector<WifiAppliance> *WebsocketServer::_wifiAppliances;
    asio::io_service WebsocketServer::service;
    WebsocketServer::WebsocketServer(int port,
                                     void (*callbackApplianceFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                                     void (*callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                                     void (*callbackNotificationFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string),
                                     // void (*callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance>*, websocketpp::connection_hdl, websocketpp::frame::opcode::value),
                                     std::vector<Appliance> *appliances,
                                     std::vector<WifiAppliance> *wifiAppliances)
    {
        this->port = port;
        WebsocketServer::callbackApplianceFunction = callbackApplianceFunction;
        WebsocketServer::callbackOnOffFunction = callbackOnOffFunction;
        WebsocketServer::callbackNotificationFunction = callbackNotificationFunction;
        _appliances = appliances;
        _wifiAppliances = wifiAppliances;
        init_websocket();
        // std::thread(WebsocketServer::init_websocket).detach();
    }

    void WebsocketServer::init_websocket()
    {
        try
        {
            appliance_server.set_access_channels(websocketpp::log::alevel::all);
            appliance_server.clear_access_channels(websocketpp::log::alevel::frame_payload);
            appliance_server.init_asio(&service);
            appliance_server.set_message_handler(bind(&WebsocketServer::on_appliance_message, &appliance_server, ::_1, ::_2));
            appliance_server.listen(port);
            appliance_server.start_accept();

            onoff_server.set_access_channels(websocketpp::log::alevel::all);
            onoff_server.clear_access_channels(websocketpp::log::alevel::frame_payload);
            onoff_server.init_asio(&service);
            onoff_server.set_message_handler(bind(&WebsocketServer::on_off_message, &onoff_server, ::_1, ::_2));
            onoff_server.listen(port + 1);
            onoff_server.start_accept();

            notification_server.set_access_channels(websocketpp::log::alevel::all);
            notification_server.clear_access_channels(websocketpp::log::alevel::frame_payload);
            notification_server.init_asio(&service);
            notification_server.set_message_handler(bind(&WebsocketServer::notification_message, &onoff_server, ::_1, ::_2));
            notification_server.listen(port + 2);
            notification_server.start_accept();

            service.run();
        }
        catch (websocketpp::exception const &e)
        {
            std::cout << e.what() << std::endl;
        }
        catch (std::exception const &e)
        {
            std::cout << "other exception " << e.what() << std::endl;
        }
    }

    void WebsocketServer::on_appliance_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg)
    {
        callbackApplianceFunction(msg->get_payload(), s, _appliances, _wifiAppliances, hdl, msg->get_opcode(), "");
    }

    void WebsocketServer::on_off_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg)
    {
        callbackOnOffFunction(msg->get_payload(), s, _appliances, _wifiAppliances, hdl, msg->get_opcode(), "");
    }

    void WebsocketServer::notification_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg)
    {
        callbackNotificationFunction(msg->get_payload(), s, _appliances, _wifiAppliances, hdl, msg->get_opcode(), "");
    }

    void WebsocketServer::close_websocket()
    {
        appliance_server.stop_listening();
        onoff_server.stop_listening();
        notification_server.stop_listening();
        // echo_server[idx].stop_listening();
    }
} // namespace HomeAutomation