#pragma once
namespace HomeAutomation
{
    struct timer_on
    {
        bool status;
        char unit;
        int time;
    };
    struct timer_off
    {
        bool status;
        char unit;
        int time;
    };
    class ApplianceTimer
    {
    public:
        ApplianceTimer();
        ApplianceTimer(timer_on on, timer_off off);
        timer_on getTimerOn();
        timer_off getTimerOff();

    private:
        timer_on timerOn;
        timer_off timerOff;
    };
} // namespace HomeAutomation