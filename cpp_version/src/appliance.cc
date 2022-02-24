#include "appliance.hpp"
#include <sstream>
#include <vector>
#include <chrono>
#include <thread>
#include <boost/algorithm/string.hpp>

namespace HomeAutomation
{
    Appliance::Appliance()
    {

    }
    
    // Appliance::Appliance(std::string name, int outPin, int inPin, std::string screenOutput, std::string screenBtn, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor)
    Appliance::Appliance(std::string name, int outPin, int inPin, std::string screenOutput, std::string screenBtn, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor, Arduino arduino, Screen screen, ApplianceTimer applianceTimer)
    {
        this->name = name;
        this->outPin = outPin;
        this->inPin = inPin;
        this->screenOutput = screenOutput;
        this->screenBtn = screenBtn;
        this->waveFile = waveFile;
        this->arduino = arduino;
        this->screen = screen;
        this->onResetEdl = onResetEdl;
        this->onResetMotor = onResetMotor;
        this->isDisabledOnMotor = disabledOnMotor;
        this->applianceTimer = applianceTimer;
    }

    /*void Appliance::updateAmp()
    {
        std::stringstream ss;
        ss << "getamp:" << this->inPin << "\n";
        this->arduino.sendMessage(ss.str());
    }*/

    float Appliance::getAmp()
    {
        if (this->status)
            return this->amps;
        else
        {
            return 0.0f;
        }
    }

    int Appliance::getOutPin()
    {
        return this->outPin;
    }

    void Appliance::setAmpVal(std::string ampVal)
    {
        try
        {
            this->amps = std::stof(ampVal);
        }
        catch (...)
        {
            this->amps = 0.0f;
        }
    }

    bool Appliance::getStatus()
    {
        return this->status;
    }

    std::string Appliance::getName()
    {
        return this->name;
    }

    void Appliance::turnOff()
    {
        this->status = false;
        std::stringstream ss;
        this->amps = 0.0f;
        std::cout << "Pin " << this->name << " OFF " << &this->status << std::endl;
        std::cout << "Status ref " << this->name << " OFF " << &this->status << std::endl;
        ss << "IO:" << this->outPin << ":OFF\n";
        arduino.sendMessage(ss.str());
    }

    void Appliance::turnOn()
    {
        this->status = true;
        std::stringstream ss;
        ss << "IO:" << this->outPin << ":ON\n";
        std::cout << "Pin " << this->name << " ON " << this->status << std::endl;
        std::cout << "Status ref " << this->name << " ON" << &this->status << std::endl;
        // std::cout << "Turning on " << ss.str() << std::endl;
        arduino.sendMessage(ss.str());
    }

    void Appliance::updateScreenData()
    {
        // std::cout << "Updating screen" << std::endl;
        screen.sendMessage(this->screenOutput, "txt", this->status == true?this->amps:0.0f);
        screen.sendMessage(this->screenBtn, "val", this->status == true ? 1 : 0);
    }

    void Appliance::changeState()
    {
        if (this->status){
            this->turnOff();
        }
        else
            this->turnOn();
    }

    void Appliance::limitReached()
    {
        if(!this->isLimitReached)
        {
            std::string sound = "./play 44100 2 3 < NewWaveFiles/" + this->waveFile + " &";
            system(sound.c_str());
        }
        screen.sendMessage("vis over,1");
        screen.sendMessage("vis p0,1");
        this->isLimitReached = true;
        this->turnOff();
    }

    void Appliance::disableBtn()
    {
        std::stringstream ss;
        ss << "tsw " << screenBtn << ",0";
        screen.sendMessage(ss.str());
        this->isDisabled = true;
    }

    void Appliance::enableBtn()
    {
        std::stringstream ss;
        ss << "tsw " << screenBtn << ",1";
        screen.sendMessage(ss.str());
        this->isDisabled = false;
    }

    void Appliance::reset(uint8_t powerSource)
    {
        if (powerSource == MOTOR)
        {
            if (this->onResetMotor)
            {
                this->turnOn();
            }
            if (!this->isDisabledOnMotor)
            {
                this->enableBtn();
            }
        }
        else if (powerSource == EDL)
        {
            if (this->onResetEdl)
            {
                this->turnOn();
            }
            this->enableBtn();
        }
        screen.sendMessage("vis over,0");
        screen.sendMessage("vis p0,0");
        this->isLimitReached = false;
        /*else if(powerSource == NOPOWER)
        {
            this->turnOff();
            this->
        }*/
    }
} // namespace HomeAutomation