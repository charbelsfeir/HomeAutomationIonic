#pragma once
// #include <boost/beast/core.hpp>
// #include <boost/beast/websocket.hpp>
// #include <boost/asio/dispatch.hpp>
// #include <boost/asio/strand.hpp>
#include <iomanip>
#include <iostream>
#include <screen.hpp>
#include <appliancetimer.hpp>
// #include <websocketpp/config/asio_no_tls.hpp>
// #include <websocketpp/server.hpp>
// #include <WebsocketServer.hpp>
// #include <appliance.hpp>

// namespace beast = boost::beast;         // from <boost/beast.hpp>
// namespace websocket = beast::websocket; // from <boost/beast/websocket.hpp>
namespace HomeAutomation
{
    // typedef websocketpp::server<websocketpp::config::asio> server;
    class WifiAppliance
    {
    public:
        WifiAppliance();
        // WifiAppliance(int id, server *ws_, websocketpp::connection_hdl hdl);
        WifiAppliance(int id, std::string name);
        WifiAppliance(int id, std::string name, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor, Screen screen, ApplianceTimer applianceTimer);
        bool isConnected();
        float getAmp();
        bool getStatus();
        void updateAmp();
        void turnOff();
        void turnOn();
        void reset(uint8_t powerSource);
        void setAmpVal(float ampVal);
        std::string getName();
        void limitReached();
        int getId();
        void saveConfiguration();

    private:
        int id;
        bool connected = false;
        float amps = 0.0f;
        bool status = false;
        bool isDisabled = false;
        bool isLimitReached = false;
        bool isDisabledOnMotor;
        bool onResetEdl;
        bool onResetMotor;
        Screen screen;
        std::string name;
        std::string screenBtn;
        std::string screenOutput;
        std::string waveFile;
        ApplianceTimer applianceTimer;
        // server *ws_;
        // websocketpp::connection_hdl hdl;
    };
} // namespace HomeAutomation