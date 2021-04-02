#pragma once
#include <arduino.hpp>
#include <screen.hpp>
#include <appliancetimer.hpp>

#define MOTOR 0
#define EDL 1
#define NOPOWER 2
namespace HomeAutomation
{
    
    class Appliance
    {
    public:
        Appliance();
        // Appliance(std::string name, int outPin, int inPin, std::string screenOutput, std::string screenBtn, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor);
        Appliance(std::string name, int outPin, int inPin, std::string screenOutput, std::string screenBtn, std::string waveFile, bool onResetMotor, bool onResetEdl, bool disabledOnMotor, Arduino arduino, Screen screen, ApplianceTimer applianceTimer);
        int getOutPin();
        float getAmp();
        bool getStatus();
        void updateAmp();
        void setAmpVal(std::string);
        void limitReached();
        void turnOff();
        void turnOn();
        void updateScreenData();
        void changeState();
        void disableBtn();
        void enableBtn();
        void reset(uint8_t powerSource);
        static int voltage;
        std::string getName();
        
    private:
        float amps = 0.0f;
        bool status=false;
        int outPin;
        int inPin;
        // static uint8_t voltage = 0;
        bool isDisabled = false;
        bool isLimitReached = false;
        bool isDisabledOnMotor;
        bool onResetEdl;
        bool onResetMotor;
        Arduino arduino;
        Screen screen;
        std::string name;
        std::string screenBtn;
        std::string screenOutput;
        std::string waveFile;
        ApplianceTimer applianceTimer;
    };
} // namespace HomeAutomation