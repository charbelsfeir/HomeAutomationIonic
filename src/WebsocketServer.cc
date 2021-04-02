#include <WebsocketServer.hpp>

namespace HomeAutomation
{
    int WebsocketServer::port;
    server WebsocketServer::echo_server;
    std::vector<Appliance> *WebsocketServer::_appliances;

    WebsocketServer::WebsocketServer(int port, void (*callbackFunction)(std::string, server *, std::vector<Appliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value), std::vector<Appliance> *appliances)
    {
        this->port = port;
        callback = callbackFunction;
        _appliances = appliances;
        std::thread(&WebsocketServer::init_websocket).detach();
    }

    void WebsocketServer::init_websocket()
    {
        try
        {
            // Set logging settings
            echo_server.set_access_channels(websocketpp::log::alevel::all);
            echo_server.clear_access_channels(websocketpp::log::alevel::frame_payload);

            // Initialize Asio
            echo_server.init_asio();

            // Register our message handler
            echo_server.set_message_handler(bind(&WebsocketServer::on_message, &echo_server, ::_1, ::_2));

            // Listen on port 9002
            echo_server.listen(port);

            // Start the server accept loop
            echo_server.start_accept();

            // Start the ASIO io_service run loop
            echo_server.run();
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

    void WebsocketServer::on_message(server *s, websocketpp::connection_hdl hdl, message_ptr msg)
    {
        callback(msg->get_payload(), s, _appliances, hdl, msg->get_opcode());
    }

    void WebsocketServer::close_websocket(){
        echo_server.stop_listening();
    }
} // namespace HomeAutomation