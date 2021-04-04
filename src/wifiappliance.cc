#include <wifiappliance.hpp>

namespace HomeAutomation
{
    WifiAppliance::WifiAppliance(){}

    WifiAppliance::WifiAppliance(int id, std::string name){
        this->id = id;
        this->name = name;
    }

    /*WifiAppliance::WifiAppliance(int id, server *ws_, websocketpp::connection_hdl hdl)
    {
        this->ws_ = ws_;
        this->id = id;
        this->hdl = hdl;
        std::cout << "Wifi " << this->id << " is connected" << std::endl;
    }*/

    int WifiAppliance::getId() { return this->id; }

    WifiAppliance::WifiAppliance(int id, std::string name, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor, Screen screen, ApplianceTimer applianceTimer)
    {
        this->id = id;
        this->name = name;
        this->screen = screen;
        this->waveFile = waveFile;
        this->onResetEdl = onResetEdl;
        this->onResetMotor = onResetMotor;
        this->applianceTimer = applianceTimer;
        this->isDisabledOnMotor = disabledOnMotor;
    }

    bool WifiAppliance::isConnected()
    {
        return this->connected;
    }

    float WifiAppliance::getAmp()
    {
        if (this->status)
            return this->amps;
        else
        {
            return 0.0f;
        }
    }

    void WifiAppliance::setAmpVal(float ampVal)
    {
        try
        {
            this->amps = ampVal;
        }
        catch (...)
        {
            this->amps = 0.0f;
        }
    }

    bool WifiAppliance::getStatus()
    {
        return this->status;
    }

    std::string WifiAppliance::getName()
    {
        return this->name;
    }

    void WifiAppliance::turnOff()
    {
        this->status = false;
        std::stringstream ss;
        this->amps = 0.0f;
        ss << "IO:" << std::setw(2) << this->id << ":OFF";
        // this->ws_->send(this->hdl, (std::string)ss.str(), websocketpp::frame::opcode::text);
        // this->ws_->write(boost::asio::buffer(ss.str()));
    }

    void WifiAppliance::turnOn()
    {
        this->status = true;
        std::stringstream ss;
        ss << "IO:" << std::setw(2) << this->id << ":ON";
        // message_ptr msg_tr;

        // this->ws_->send(this->hdl, (std::string)ss.str(), websocketpp::frame::opcode::text);
        // this->ws_->write(boost::asio::buffer(ss.str()));
    }

    void WifiAppliance::limitReached()
    {
        if (!this->isLimitReached)
        {
            std::string sound = "./play 44100 2 3 < NewWaveFiles/" + this->waveFile + " &";
            system(sound.c_str());
        }
        screen.sendMessage("vis over,1");
        screen.sendMessage("vis p0,1");
        this->isLimitReached = true;
        this->turnOff();
    }

    void WifiAppliance::saveConfiguration() {

    }

} // namespace HomeAutomation