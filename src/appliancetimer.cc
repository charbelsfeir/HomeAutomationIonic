#include <appliancetimer.hpp>

namespace HomeAutomation
{
    ApplianceTimer::ApplianceTimer(){};
    ApplianceTimer::ApplianceTimer(timer_on on, timer_off off)
    {
        this->timerOn = on;
        this->timerOff = off;
    }

    timer_on ApplianceTimer::getTimerOn(){
        return this->timerOn;
    }

    timer_off ApplianceTimer::getTimerOff(){
        return this->timerOff;
    }
}