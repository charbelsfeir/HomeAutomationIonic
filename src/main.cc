// #pragma once
#include <nlohmann/json.hpp>
#include <fstream>
#include <thread>
#include <screen.hpp>
#include <arduino.hpp>
#include <appliance.hpp>
#include <appliancetimer.hpp>
#include <iostream>
#include <string>
#include <vector>
#include <sstream>
#include <unistd.h>
#include <string.h>
#include <chrono>
#include <timer.hpp>
#include <server.hpp>
#include <stdlib.h>
#include <signal.h>
#include <time.h>
#include <iomanip>
#include <boost/beast/core.hpp>
#include <boost/beast/websocket.hpp>
#include <boost/asio/dispatch.hpp>
#include <boost/asio/strand.hpp>
#include <WebsocketServer.hpp>
#include <websocketpp/server.hpp>
#include <wifiappliance.hpp>
#include <sys/socket.h> //socket
#include <netinet/in.h> //sockaddr_in
#include <arpa/inet.h>
#include <netdb.h>
#include <bits/stdc++.h>

#define MOTOR 0
#define EDL 1
#define NOPOWER 2
#define APPLIANCES_CONFIG "assets/appliances.json"
#define SCREEN_CONFIG "assets/screen.json"
#define ERROR 0
#define WARNING 2
#define INFO 3

using nlohmann::json;
using namespace HomeAutomation;
namespace beast = boost::beast;         // from <boost/beast.hpp>
namespace websocket = beast::websocket; // from <boost/beast/websocket.hpp>

std::vector<std::string> Arduino::queue = std::vector<std::string>();
std::vector<std::string> Screen::queue = std::vector<std::string>();
std::vector<WifiAppliance> wifiAppliances;
std::vector<int> appliancesLimitReached;
int Appliance::voltage = 0;
Screen screen;
Arduino arduino;
float motorLimit = 100.0f;
float edlLimit = 60.0f;
bool isChecked = false;
std::vector<Appliance> appliances;
std::string powerSrcStr = "nopower";
uint8_t powerSrc = NOPOWER;
uint8_t lastPowerSource = powerSrc;
json appliancesConfig, screenConfig;
const int tankHeight = 112, lowestWaterLevel = 25;
uint8_t timesMotorLimitSkipped = 0;
uint8_t timesEdlLimitSkipped = 0;
int heaterLimit = 40;
int heaterTemp = 0, houseTemp = 0, waterPercentage = 0;

void writeLog(std::string logRecord, int recordLvl)
{
    time_t rawtime;
    struct tm *timeinfo;
    time(&rawtime);
    timeinfo = localtime(&rawtime);
    std::stringstream ss;
    ss << "[" << std::setw(2) << std::setfill('0') << timeinfo->tm_mday << "/" << std::setw(2) << std::setfill('0') << timeinfo->tm_mon << "/" << 1900 + timeinfo->tm_year << " " << timeinfo->tm_hour << ":" << std::setw(2) << std::setfill('0') << timeinfo->tm_min << ":" << std::setw(2) << std::setfill('0') << timeinfo->tm_sec << "] ";
    std::ofstream logFile;
    std::string filename = "logs.txt";
    logFile.open(filename.c_str(), std::ios::app | std::ios::out);
    switch (recordLvl)
    {
    case ERROR:
    {
        logFile << "  ERROR  " << ss.str() << logRecord;
        break;
    }
    case WARNING:
    {
        logFile << " WARNING " << ss.str() << logRecord;
        break;
    }
    case INFO:
    {
        logFile << "   INFO  " << ss.str() << logRecord;
        break;
    }
    }
    logFile.close();
}

void loadConfigFiles()
{
    arduino = Arduino("/dev/ttyACM0", 115200);
    screen = Screen("/dev/ttyACM1", 115200);
    std::ifstream appliancesConfigFile(APPLIANCES_CONFIG);
    appliancesConfigFile >> appliancesConfig;
    std::ifstream screenConfigFile(SCREEN_CONFIG);
    screenConfigFile >> screenConfig;
    json appliances_json;
    appliances_json = appliancesConfig["appliances"];
    for (json::iterator it = appliances_json.begin(); it != appliances_json.end(); ++it)
    {
        json j(*it);
        timer_on timerOn;
        timerOn.status = j["timer"]["on"]["status"].get<bool>();
        std::string unit = j["timer"]["on"]["unit"].get<std::string>();
        timerOn.unit = unit[0];
        timerOn.time = j["timer"]["on"]["time"].get<int>();
        timer_off timerOff;
        timerOff.status = j["timer"]["off"]["status"].get<bool>();
        unit = j["timer"]["off"]["unit"].get<std::string>();
        timerOff.unit = unit[0];
        timerOff.time = j["timer"]["off"]["time"].get<int>();
        ApplianceTimer applianceTimer(timerOn, timerOff);
        Appliance appliance(j["name"], j["out_pin"].get<int>(), j["in_pin"].get<int>(), j["out_screen"], j["page"], j["wave_file"], j["reset_motor"], j["reset_edl"], j["disabledOnMotor"], arduino, screen, applianceTimer);
        appliances.push_back(appliance);
    }
    screenConfigFile.close();
    appliancesConfigFile.close();
}

int timeInSecs(char unit, int times)
{
    switch (unit)
    {
    case 'S':
        return times;
    case 'M':
        return times * 60;
    case 'H':
        return times * 360;
    default:
        return 0;
    }
}
void turnOnTimer(Appliance *appliance)
{
    appliance->turnOn();
    writeLog("Timer or Alarm Turned On " + appliance->getName() + "\n", WARNING);
}

void turnOffTimer(Appliance *appliance)
{
    appliance->turnOff();
    writeLog("Timer or Alarm Turned Off " + appliance->getName() + "\n", WARNING);
}

void setTimer(int idx, int sec, bool toBeTurnedOn)
{
    if (toBeTurnedOn)
    {
        Timer timer(sec, true, &turnOnTimer, &appliances.at(idx));
        writeLog("Timer To Turn On " + appliances.at(idx).getName() + " Was Set For " + std::to_string(sec) + " Secs\n", WARNING);
        std::cout << "Time on after " << sec << " index " << idx << std::endl;
    }
    else
    {
        Timer timer(sec, true, &turnOffTimer, &appliances.at(idx));
        writeLog("Timer To Turn Off " + appliances.at(idx).getName() + " Was Set For " + std::to_string(sec) + " Secs\n", WARNING);
    }
}

void activateAlarm(Appliance *_appliance, tm *_time, bool toBeTurnedOn)
{
    while (true)
    {
        time_t now;
        struct tm *nowtime;
        time(&now);
        nowtime = localtime(&now);
        std::cout << "Now " << nowtime->tm_hour << ":" << nowtime->tm_min << std::endl;
        std::cout << "Alarm " << _time->tm_hour << ":" << _time->tm_min << std::endl;
        if (nowtime->tm_hour == _time->tm_hour && nowtime->tm_min == _time->tm_min)
        {
            if (toBeTurnedOn)
                turnOnTimer(_appliance);
            else
                turnOffTimer(_appliance);
            break;
        }
        std::this_thread::sleep_for(std::chrono::milliseconds(500));
    }
}

void setAlarm(int idx, int hours, int minutes, bool toBeTurnedOn)
{
    //time_t alarmTime = time(NULL) + minutes + hours ;
    struct tm *alarmTime;
    alarmTime->tm_hour = hours;
    alarmTime->tm_min = minutes;
    std::thread alarm(activateAlarm, &appliances.at(idx), alarmTime, toBeTurnedOn);
    alarm.detach();
    writeLog("Alarm To Turn " + (toBeTurnedOn == true) ? "On" : "Off" + appliances.at(idx).getName() + " Was Set At " + std::to_string(hours) + ':' + std::to_string(minutes) + "\n", WARNING);
}

// Alarm command = A.2.on.12:00#
void createAlarm(std::string request)
{
    std::stringstream check1(request);
    std::vector<std::string> tokens;
    std::string intermediate;
    while (getline(check1, intermediate, '.'))
    {
        tokens.push_back(intermediate);
    }
    if (tokens[2] == "on")
    {
        std::stringstream check2(tokens[3]);
        std::vector<std::string> tokens2;
        std::string intermediate2;
        while (getline(check2, intermediate2, ':'))
        {
            tokens2.push_back(intermediate2);
        }
        setAlarm(stoi(tokens[1]) - 1, stoi(tokens2[0]), stoi(tokens2[1]), true);
    }
    else if (tokens[2] == "off")
    {
        std::stringstream check2(tokens[3]);
        std::vector<std::string> tokens2;
        std::string intermediate2;
        while (getline(check2, intermediate2, ':'))
        {
            tokens2.push_back(intermediate2);
        }
        setAlarm(stoi(tokens[1]) - 1, stoi(tokens2[0]), stoi(tokens2[1]), false);
    }
}

// Timer command = T.3.on.20:S#
void createTimer(std::string request)
{
    std::stringstream check1(request);
    std::vector<std::string> tokens;
    std::string intermediate;
    while (getline(check1, intermediate, '.'))
    {
        tokens.push_back(intermediate);
    }
    if (tokens[2] == "on")
    {
        std::stringstream check2(tokens[3]);
        std::vector<std::string> tokens2;
        std::string intermediate2;
        while (getline(check2, intermediate2, ':'))
        {
            tokens2.push_back(intermediate2);
        }
        setTimer(stoi(tokens[1]) - 1, timeInSecs(tokens2[1][0], stoi(tokens2[0])), true);
    }
    else if (tokens[2] == "off")
    {
        std::stringstream check2(tokens[3]);
        std::vector<std::string> tokens2;
        std::string intermediate2;
        while (getline(check2, intermediate2, ':'))
        {
            tokens2.push_back(intermediate2);
        }
        setTimer(stoi(tokens[1]) - 1, timeInSecs(tokens2[1][0], stoi(tokens2[0])), false);
    }
}

// Heater Limit command = c55.
void setHeaterLimit(std::string msg)
{
    std::string limit = msg.substr(1, msg.length() - 2);
    std::cout << "Heater limit = " << limit << std::endl;
    heaterLimit = stoi(limit);
    writeLog("Updating Heater Limit To " + std::string(limit) + "\n", INFO);
}

// EDL Limit command = E16.0!
void setEdlLimit(std::string msg)
{
    std::string limit = msg.substr(1, msg.length() - 2);
    std::cout << "EDL limit " << limit << std::endl;
    edlLimit = stof(limit);
    writeLog("Updating EDL Limit To " + std::string(limit) + "\n", INFO);
}

//Motor Limit command = M10.1!
void setMotorLimit(std::string msg)
{
    std::string limit = msg.substr(1, msg.length() - 2);
    std::cout << "Motor limit " << limit << std::endl;
    motorLimit = stof(limit);
    writeLog("Updating Motor Limit To " + std::string(limit) + "\n", INFO);
}

void getScreenData(std::vector<Appliance> *_appliances)
{
    std::string msg = screen.readMessage();
    if (msg.length() == 1)
    {

        if (msg[0] >= '1' && msg[0] <= '9')
        {
            _appliances->at(std::stoi(msg) - 1).changeState();
        }
        else if (msg[0] == 'o')
        {
            for (int i = 0; i < appliancesLimitReached.size(); i++)
            {
                appliances.at(appliancesLimitReached[i]).reset(powerSrc);
            }
            appliancesLimitReached.clear();
        }
    }
    else if (msg.length() > 1)
    {

        switch (msg[0])
        {
        case 'T':
        {
            createTimer(msg);
            break;
        }
        case 'A':
        {
            createAlarm(msg);
            break;
        }
        case 'c':
        {
            setHeaterLimit(msg);
            break;
        }
        case 'E':
        {
            setEdlLimit(msg);
            break;
        }
        case 'M':
        {
            setMotorLimit(msg);
            break;
        }
        }
    }
}

void defaultOn()
{
    if (powerSrc == EDL)
    {
        for (int i = 4; i < appliances.size(); i++)
        {
            appliances.at(i).turnOn();
        }
    }
    else if (powerSrc == MOTOR)
    {

        for (int i = 4; i < appliances.size() - 2; i++)
        {
            appliances.at(i).turnOn();
        }
    }
}

void allOff()
{
    for (auto appliance : appliances)
    {
        appliance.turnOff();
    }
}

void speak(std::string str)
{
    system(str.c_str());
}

float getTotalAmps()
{
    float totAmps = 0.0f;
    for (auto appliance : appliances)
    {
        totAmps += appliance.getAmp();
    }
    for (auto wifiAppliance : wifiAppliances)
    {
        totAmps += wifiAppliance.getAmp();
    }
    return totAmps;
}

void motorPower(json config)
{
    if (lastPowerSource != MOTOR)
    {
        writeLog("Power Electricity Now Is Motor\n", WARNING);
        defaultOn();
        if (lastPowerSource == NOPOWER)
        {
            setTimer(8, 30, true);
        }
        speak("./play 44100 2 2 < NewWaveFiles/EjaLM.wav &");
        lastPowerSource = MOTOR;
    }
    for (int i = 0; i < 3; i++)
    {
        appliances.at(i).disableBtn();
    }
    for (int i = 3; i < appliances.size(); i++)
    {
        appliances.at(i).enableBtn();
    }
    float totAmps = getTotalAmps();
    if (totAmps > motorLimit)
    {
        float max = 0.0f;
        std::cout << "Wakeup" << std::endl;
        screen.wakeup();
        int idx = 0, applianceIdx, wifiApplianceIdx = -1;
        for (auto appliance : appliances)
        {
            float amp = appliance.getAmp();
            if (timesMotorLimitSkipped > 1)
            {
                if (amp > max)
                {
                    applianceIdx = idx;
                    max = amp;
                }
            }
            else
            {
                if (idx < 8)
                {
                    if (amp > max)
                    {
                        applianceIdx = idx;
                        max = amp;
                    }
                }
                else
                {
                    ++timesMotorLimitSkipped;
                    ++idx;
                    continue;
                }
            }
            ++idx;
        }
        for (auto wifiAppliance : wifiAppliances)
        {
            if (wifiAppliance.getAmp() > max)
            {
                wifiApplianceIdx = wifiAppliance.getId();
                max = wifiAppliance.getAmp();
            }
        }
        if (wifiApplianceIdx != -1)
        {
            wifiAppliances.at(wifiApplianceIdx).turnOff();
            writeLog("Limit Reached POWER_STATUS[MOTOR], " + std::to_string(wifiAppliances.at(wifiApplianceIdx).getId()) + " Was Turned Off\n", WARNING);
        }
        else
        {
            appliances.at(applianceIdx).limitReached();
            appliancesLimitReached.push_back(applianceIdx);
            writeLog("Limit Reached POWER_STATUS[MOTOR], " + appliances.at(applianceIdx).getName() + " Was Turned Off\n", WARNING);
        }
    }
    else
    {
        timesMotorLimitSkipped = 0;
    }

    screen.sendMessage(config["page"].get<std::string>(), config["type"].get<std::string>(), config["val"].get<int>());
    screen.sendMessage(screenConfig["elts"]["voltamper"]["amper"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["amper"]["type"].get<std::string>(), totAmps);
    screen.sendMessage(screenConfig["elts"]["voltamper"]["watt"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["watt"]["type"].get<std::string>(), Appliance::voltage * (int)totAmps);
    screen.sendMessage(screenConfig["elts"]["voltamper"]["voltage"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["voltage"]["type"].get<std::string>(), Appliance::voltage);
}

void edlPower(json config)
{
    if (lastPowerSource != EDL)
    {
        writeLog("Power Electricity Now Is EDL\n", WARNING);
        for (auto appliance : appliances)
        {
            appliance.enableBtn();
        }
        speak("./play 44100 2 2 < NewWaveFiles/EjitLD.wav &");
        defaultOn();
        lastPowerSource = EDL;
    }
    float totAmps = getTotalAmps();
    if (totAmps > edlLimit)
    {
        screen.wakeup();
        float max = 0.0f;
        int idx = 0, applianceIdx, wifiApplianceIdx = -1;
        for (auto appliance : appliances)
        {
            float amp = appliance.getAmp();
            if (timesEdlLimitSkipped > 1)
            {
                if (amp > max)
                {
                    applianceIdx = idx;
                    max = amp;
                }
            }
            else
            {
                if (idx < 7)
                {
                    if (amp > max)
                    {
                        applianceIdx = idx;
                        max = amp;
                    }
                }
                else
                {
                    ++timesEdlLimitSkipped;
                    ++idx;
                    continue;
                }
            }
            idx++;
        }
        for (auto wifiAppliance : wifiAppliances)
        {
            if (wifiAppliance.getAmp() > max)
            {
                wifiApplianceIdx = wifiAppliance.getId();
                max = wifiAppliance.getAmp();
            }
        }
        if (wifiApplianceIdx != -1)
        {
            wifiAppliances.at(wifiApplianceIdx).turnOff();
            writeLog("Limit Reached POWER_STATUS[MOTOR], " + std::to_string(wifiAppliances.at(wifiApplianceIdx).getId()) + " Was Turned Off\n", WARNING);
        }
        else
        {
            appliances.at(applianceIdx).limitReached();
            appliancesLimitReached.push_back(applianceIdx);
            writeLog("Limit Reached POWER_STATUS[MOTOR], " + appliances.at(applianceIdx).getName() + " Was Turned Off\n", WARNING);
        }
        // appliances.at(applianceIdx).limitReached();
        // appliancesLimitReached.push_back(applianceIdx);
        // writeLog("Limit Reached POWER_STATUS[EDL], " + appliances.at(applianceIdx).getName() + " Was Turned Off\n", WARNING);
    }
    else
    {
        timesEdlLimitSkipped = 0;
    }

    screen.sendMessage(config["page"].get<std::string>(), config["type"].get<std::string>(), config["val"].get<int>());
    screen.sendMessage(screenConfig["elts"]["voltamper"]["amper"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["amper"]["type"].get<std::string>(), totAmps);
    screen.sendMessage(screenConfig["elts"]["voltamper"]["watt"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["watt"]["type"].get<std::string>(), Appliance::voltage * (int)totAmps);
    screen.sendMessage(screenConfig["elts"]["voltamper"]["voltage"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["voltage"]["type"].get<std::string>(), Appliance::voltage);
}

void noPower(json config)
{
    if (lastPowerSource != NOPOWER)
    {
        if (lastPowerSource == MOTOR)
        {
            speak("./play 44100 2 2 < NewWaveFiles/Ra7LM.wav &");
            writeLog("Motor Power Was Cut\n", WARNING);
        }
        else
        {
            speak("./play 44100 2 2 < NewWaveFiles/Ra7itLD.wav &");
            writeLog("EDL Power Was Cut\n", WARNING);
        }
        for (int i = 0; i < appliances.size(); i++)
        {
            appliances.at(i).turnOff();
            appliances.at(i).disableBtn();
        }
        lastPowerSource = NOPOWER;
    }
    screen.sendMessage(config["page"].get<std::string>(), config["type"].get<std::string>(), config["val"].get<int>());
    screen.sendMessage(screenConfig["elts"]["voltamper"]["voltage"]["page"].get<std::string>(), screenConfig["elts"]["voltamper"]["voltage"]["type"].get<std::string>(), Appliance::voltage);
}

void checkApplianceLimits()
{
    for (int i = 0; i < appliancesLimitReached.size(); i++)
    {
        appliances.at(appliancesLimitReached[i]).limitReached();
    }
}

void controlAppliancesPower()
{
    if (powerSrcStr != "")
    {
        std::for_each(powerSrcStr.begin(), powerSrcStr.end(), [](char &c) {
            c = ::tolower(c);
        });
        json pwrConfig;
        if (powerSrcStr == "motor" || powerSrcStr == "nopower" || powerSrcStr == "edl")
            pwrConfig = screenConfig["power"][powerSrcStr.c_str()];
        else
        {
            switch (lastPowerSource)
            {
            case MOTOR:
                pwrConfig = screenConfig["power"]["motor"];
                break;
            case EDL:
                pwrConfig = screenConfig["power"]["edl"];
                break;
            case NOPOWER:
                pwrConfig = screenConfig["power"]["nopower"];
                break;
            }

            powerSrc = lastPowerSource;
        }
        if (powerSrc == MOTOR)
        {
            motorPower(pwrConfig);
        }
        else if (powerSrc == EDL)
        {
            edlPower(pwrConfig);
        }
        else
        {
            noPower(pwrConfig);
        }
        //free(&pwrConfig);
        checkApplianceLimits();
    }
}

int calculateWaterLevel(int voidDistance)
{
    int waterLevelPercentage = ((tankHeight - voidDistance) * 100) / tankHeight;
    return waterLevelPercentage;
}

void checkHeaterTemperature(std::vector<Appliance> *_appliances, int temperature)
{
    if ((_appliances->at(2).getStatus() || _appliances->at(3).getStatus()) && temperature > heaterLimit)
    {
        _appliances->at(2).turnOff();
        _appliances->at(3).turnOff();
        writeLog("Heater Temperature Was Reached\n", WARNING);
        std::cout << "Heater temperature limit reached!" << std::endl;
    }
}

// void getArduinoData(Arduino *_arduino, Screen *_screen, std::vector<Appliance> *_appliances, int &_powerSource, std::string *_powerSourceStr)
void getArduinoData(Arduino *_arduino, Screen *_screen, std::vector<Appliance> *_appliances)
{
    while (true)
    {
        char *str = _arduino->readMessage();
        if (strlen(str) > 0)
        {
            std::string msg(str);
            if (msg == "wakeup")
            {
                std::cout << "Wakeup" << std::endl;

                _screen->wakeup();
            }
            else if (msg.rfind("amps:", 0) == 0)
            {
                std::vector<std::string> tokens;
                std::stringstream check1(msg);
                std::string intermediate;
                while (getline(check1, intermediate, ':'))
                {
                    tokens.push_back(intermediate);
                }
                if (tokens.size() == 3)
                {
                    try
                    {
                        if (tokens[1] != "" && tokens[2] != "")
                        {
                            try
                            {
                                int applianceIdx = std::stoi(tokens[1]);
                                _appliances->at(applianceIdx - 54).setAmpVal(tokens[2]);
                            }
                            catch (const std::exception &e)
                            {
                                std::cerr << e.what() << '\n';
                            }
                        }
                    }
                    catch (...)
                    {
                    }
                }
            }
            else if (msg.rfind("power:", 0) == 0)
            {
                std::string powerSource = msg.substr(6, msg.length());
                if (powerSource == "Motor")
                {
                    powerSrc = MOTOR;
                    powerSrcStr = powerSource;
                }
                else if (powerSource == "EDL")
                {
                    powerSrc = EDL;
                    powerSrcStr = powerSource;
                }
                else if (powerSource == "Nopower")
                {
                    powerSrc = NOPOWER;
                    powerSrcStr = powerSource;
                }
            }
            else if (msg.rfind("volts:", 0) == 0)
            {
                std::string voltageStr = msg.substr(6, msg.length());
                if (voltageStr != "")
                {
                    try
                    {
                        Appliance::voltage = stoi(voltageStr);
                    }
                    catch (const std::exception &e)
                    {
                        std::cerr << e.what() << '\n';
                    }
                }
            }
            else if (msg.rfind("heater:", 0) == 0)
            {
                std::string heaterTemperature = msg.substr(7, msg.length());
                _screen->sendMessage(screenConfig["elts"]["temphumid"][2]["page"].get<std::string>(), screenConfig["elts"]["temphumid"][2]["type"].get<std::string>(), heaterTemperature);
                try
                {
                    heaterTemp = stoi(heaterTemperature);
                    checkHeaterTemperature(_appliances, heaterTemp);
                }
                catch (const std::exception &e)
                {
                    std::cerr << e.what() << '\n';
                }
            }
            else if (msg.rfind("tank:", 0) == 0)
            {
                std::string str = msg.substr(5, msg.length());
                if (str != "")
                {
                    try
                    {
                        int waterVoidDistance = stoi(str);
                        int waterLevel = calculateWaterLevel(waterVoidDistance);
                        waterPercentage = waterLevel;
                        _screen->sendMessage(screenConfig["elts"]["waterlevel"]["level"]["page"].get<std::string>(), screenConfig["elts"]["waterlevel"]["level"]["type"].get<std::string>(), waterLevel);
                        _screen->sendMessage(screenConfig["elts"]["waterlevel"]["label"]["page"].get<std::string>(), screenConfig["elts"]["waterlevel"]["label"]["type"].get<std::string>(), waterLevel);
                    }
                    catch (const std::exception &e)
                    {
                        std::cerr << e.what() << '\n';
                    }
                }
            }
        }
        std::this_thread::sleep_for(std::chrono::milliseconds(25));
    }
}
void displayApplianceInfo()
{
    for (auto appliance : appliances)
    {
        appliance.updateScreenData();
    }
}

void sendAllMessagesArduino(Arduino *_arduino)
{
    std::this_thread::sleep_for(std::chrono::milliseconds(1000));
    while (true)
    {
        _arduino->sendAllMessages();
        std::this_thread::sleep_for(std::chrono::milliseconds(25));
    }
}

void sendAllMessagesScreen(Screen *_screen)
{
    std::this_thread::sleep_for(std::chrono::milliseconds(1000));
    while (true)
    {
        _screen->sendAllMessages();
        std::this_thread::sleep_for(std::chrono::milliseconds(25));
    }
}

void serverCallback(char *msg, int bytesToRead, std::vector<Appliance> *_appliances)
{
    std::string buf(msg);
    buf = buf.substr(0, bytesToRead);
    if (buf == "#reqStats#")
    {
        std::string response = "!@.";
        switch (powerSrc)
        {
        case 0:
            response += "M.#";
            break;
        case 1:
            response += "E.#";
            break;
        case 2:
            response += "N.#";
            break;
        default:
            break;
        }
        for (int i = 0; i < appliances.size(); i++)
        {
            response += "@." + std::to_string(i) + "." + (_appliances->at(i).getStatus() == true ? "1" : "0") + ".#";
        }
        response += "!\n";
        writeLog("Requesting Stats\n", INFO);
        std::cout << "Sending to client " << response << std::endl;
        Server::sendMessage(response.c_str());
    }
    else if (buf == "#reqTemp#")
    {
        std::stringstream ss;
        ss << "#h." << heaterTemp << ".H." << houseTemp << ".#\n";
        writeLog("Requesting Temperature\n", INFO);
        Server::sendMessage(ss.str().c_str());
    }
    else if (buf.rfind("#ONOFF.", 0) == 0)
    {
        std::string pin = buf.substr(7);
        pin = pin.substr(0, 1);
        std::string status = buf.substr(9);
        status = status.substr(0, status.length() - 1);
        if (status == "off")
        {
            writeLog("Request To Power Off " + _appliances->at(stoi(pin) - 1).getName(), INFO);
            _appliances->at(stoi(pin) - 1).turnOff();
        }
        else
        {
            writeLog("Request To Power On " + _appliances->at(stoi(pin) - 1).getName(), INFO);
            _appliances->at(stoi(pin) - 1).turnOn();
        }
        Server::sendMessage("OK\n");
    }
    else if (buf == "amps")
    {
        float totAmps = getTotalAmps();
        std::stringstream ss;
        ss << totAmps << "\n";
        Server::sendMessage(ss.str().c_str());
        writeLog("Requesting Total AMPs " + ss.str() + " A", INFO);
        std::cout << "Amps = " << ss.str() << std::endl;
    }
    else if (buf[0] == 'T')
    {
        createTimer(buf);
        Server::sendMessage("OK\n");
    }
    else if (buf[0] == 'A')
    {
        createAlarm(buf);
        Server::sendMessage("OK\n");
    }

    else if (buf == "volt")
    {
        std::stringstream ss;
        ss << Appliance::voltage << "\n";
        Server::sendMessage(ss.str().c_str());
        writeLog("Requesting Voltage " + ss.str() + " V", INFO);
        std::cout << "Volts = " << ss.str() << std::endl;
    }
    else if (buf == "water")
    {
        std::stringstream ss;
        ss << Appliance::voltage << "\n";
        Server::sendMessage(ss.str().c_str());
        writeLog("Requesting Water Level " + ss.str() + " %", INFO);
        std::cout << "Water = " << ss.str() << std::endl;
    }
    else if (buf[0] == 'E')
    {
        setEdlLimit(buf);
        Server::sendMessage("OK\n");
    }
    else if (buf[0] == 'M')
    {
        setMotorLimit(buf);
        Server::sendMessage("OK\n");
    }
    else if (buf[0] == 'c')
    {
        setHeaterLimit(buf);
        Server::sendMessage("OK\n");
    }
}

void loop()
{
    screen.updateScreenData();
    screen.sendAllMessages();
    getScreenData(&appliances);
    arduino.sendAllMessages();
    controlAppliancesPower();
    displayApplianceInfo();
}

void my_handler(int s)
{
    if (s == 2)
    {
        WebsocketServer::close_websocket();
        writeLog("Shutting Down!\n", WARNING);
        exit(1);
    }
    else
    {
        std::cout << "Signal " << s << std::endl;
    }
}

bool compareIds(WifiAppliance wifiAppliance0, WifiAppliance wifiAppliance1)
{
    return wifiAppliance0.getId() < wifiAppliance1.getId();
}

std::string getIPAddress()
{
    const char *google_dns_server = "8.8.8.8";
    int dns_port = 53;
    struct sockaddr_in serv;

    int sock = socket(AF_INET, SOCK_DGRAM, 0);
    std::memset(&serv, 0, sizeof(serv));
    serv.sin_family = AF_INET;
    serv.sin_addr.s_addr = inet_addr(google_dns_server);
    serv.sin_port = htons(dns_port);

    int err = connect(sock, (const struct sockaddr *)&serv, sizeof(serv));

    struct sockaddr_in name;
    socklen_t namelen = sizeof(name);
    err = getsockname(sock, (struct sockaddr *)&name, &namelen);

    char buffer[100];
    const char *p = inet_ntop(AF_INET, &name.sin_addr, buffer, 100);
    return std::string(buffer);
}

void applianceWebsocketCallback(std::string msg, server *ws_, std::vector<Appliance> *appliances_, std::vector<WifiAppliance> *wifiAppliances_, websocketpp::connection_hdl hdl, websocketpp::frame::opcode::value opcode, std::string path)
{
    // std::cout << "Appliance server " << msg << std::endl;
    if (msg.rfind("Connected:", 0) == 0)
    {
        msg = msg.substr(10);
        std::cout << "Connected " << msg << std::endl;
        int id = stoi(msg.substr(1));
        bool alreadyExists = false;
        // for (auto wfAppliance : &wifiAppliances_)
        for (int i = 0; i < wifiAppliances_->size(); i++)
        {
            if (wifiAppliances_->at(i).getId() == id)
                alreadyExists = true;
        }
        if (!alreadyExists)
        {
            WifiAppliance wifiAppliance(id, msg);
            wifiAppliances_->insert(wifiAppliances_->begin(), wifiAppliance);
            sort(wifiAppliances_->begin(), wifiAppliances_->end(), compareIds);
        }
    }
    else if (msg.rfind("{", 0) == 0)
    {
        try
        {
            json ws_msg = json::parse(msg);
            std::string str = ws_msg["wifi_number"].get<std::string>().substr(1);
            int id = std::atoi(str.c_str());
            wifiAppliances_->at(id).setAmpVal(ws_msg["amps"].get<float>());
        }
        catch (const std::exception &e)
        {
            std::cerr << e.what() << '\n';
        }
    }
}

void mobileControlwebsocketCallback(std::string msg, server *ws_, std::vector<Appliance> *appliances_, std::vector<WifiAppliance> *wifiAppliances_, websocketpp::connection_hdl hdl, websocketpp::frame::opcode::value opcode, std::string path)
{
    // std::cout << "Mobile control server " << msg << std::endl;
    try
    {
        json request = json::parse(msg);
        std::string request_name = request["name"].get<std::string>();
        if (request_name == "all")
        {

            json response; // = json::object();
            json appliancesConf = json::array();
            // for(auto appliance: &appliances_){
            for (int i = 0; i < appliances_->size(); i++)
            {
                appliancesConf.push_back(json({{"name", appliances_->at(i).getName()}, {"state", appliances_->at(i).getStatus()}, {"amps", appliances_->at(i).getAmp()}}));
            }
            // for(auto wifiappliance: &wifiAppliances_){
            for (int i = 0; i < wifiAppliances_->size(); i++)
            {
                appliancesConf.push_back(json({{"name", wifiAppliances_->at(i).getName()}, {"state", wifiAppliances_->at(i).getStatus()}, {"amps", wifiAppliances_->at(i).getAmp()}}));
            }
            response["appliances"] = appliancesConf;
            response["totalamps"] = getTotalAmps();
            response["heatertemp"] = heaterTemp;
            response["housetemp"] = houseTemp;
            response["powersource"] = powerSrcStr;
            ws_->send(hdl, response.dump(), websocketpp::frame::opcode::text);
        }
        else if (request_name == "specific")
        {
            bool foundAppliance = false;
            for (int i = 0; i < appliances_->size(); i++)
            {
                if (appliances_->at(i).getName() == request["appliance_name"])
                {
                    request["state"].get<bool>() == true ? appliances_->at(i).turnOn() : appliances_->at(i).turnOff();
                    foundAppliance = true;
                    break;
                }
            }
            if (!foundAppliance)
            {
                for (int i = 0; i < wifiAppliances_->size(); i++)
                {
                    if (wifiAppliances_->at(i).getName() == request["appliance_name"])
                    {
                        request["state"].get<bool>() == true ? wifiAppliances_->at(i).turnOn() : wifiAppliances_->at(i).turnOff();
                        // foundAppliance = true;
                        break;
                    }
                }
            }
        }
    }
    catch (const std::exception &e)
    {
    }
}

void notificationWebsocketCallback(std::string msg, server *ws_, std::vector<Appliance> *appliances_, std::vector<WifiAppliance> *wifiAppliances_, websocketpp::connection_hdl hdl, websocketpp::frame::opcode::value opcode, std::string path)
{
    // std::cout << "Notification server " << msg << std::endl;
}

void (*WebsocketServer::callbackApplianceFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
void (*WebsocketServer::callbackOnOffFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
void (*WebsocketServer::callbackNotificationFunction)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance> *, websocketpp::connection_hdl, websocketpp::frame::opcode::value, std::string);
// void (*WebsocketServer::onoff_callback)(std::string, server *, std::vector<Appliance> *, std::vector<WifiAppliance>*, websocketpp::connection_hdl, websocketpp::frame::opcode::value);
int main()
{
    std::string ipAddress = getIPAddress();
    std::cout << "IP " << ipAddress << std::endl;

    writeLog("Application Started\n", INFO);
    loadConfigFiles();
    writeLog("Configuration File Loaded!\n", INFO);
    WebsocketServer applianceWebsocketServer(8080, &applianceWebsocketCallback, &mobileControlwebsocketCallback, &notificationWebsocketCallback, &appliances, &wifiAppliances);
    std::cout << "appliance websocket running" << std::endl;
    writeLog("Websocket is running!\n", INFO);
    std::this_thread::sleep_for(std::chrono::milliseconds(950));
    std::thread arduinoData(getArduinoData, &arduino, &screen, &appliances);
    arduinoData.detach();
    writeLog("Running Arduino Getter Data Thread...\n", INFO);
    Server server(ipAddress.c_str(), 9000, &appliances);
    writeLog("Initializing Server\n", WARNING);
    Server::openAndListen();
    writeLog("Server Is Listening On Port 9000\n", INFO);
    std::thread(Server::listenToSocket, &serverCallback).detach();
    struct sigaction sigIntHandler;
    sigIntHandler.sa_handler = my_handler;
    sigemptyset(&sigIntHandler.sa_mask);
    sigIntHandler.sa_flags = 0;
    sigaction(SIGINT, &sigIntHandler, NULL);
    writeLog("Running Main Loop\n", INFO);
    while (true)
        loop();
    return 0;
}
// } // namespace HomeAutomation
