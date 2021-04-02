char c;
int in_pin = A0, out_pin = 3;
String wifi_number="w0";

void setup()
{
    Serial.begin(115200);
    Serial.setTimeout(500);
    pinMode(in_pin, INPUT);
    pinMode(out_pin, OUTPUT);
}

void turnOnOff(bool state)
{
  if (state)
  {
    digitalWrite(out_pin, HIGH);
  }
  else
  {
    digitalWrite(out_pin, LOW);
  }
}

String sendPowerValue()
{
  // Serial.println("amps:" + wifi_number + ":" + String((analogRead(in_pin) * 24.1) / 1024));
  return "\"amps\":"+ String((analogRead(in_pin) * 24.1) / 1024);
}

void loop()
{

    if (Serial.available())
    {
        String data = "";
        while ((c = (char)Serial.read()) != '\n')
        {
            if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == ':')
            {
                data += c;
            }
        }
        if (data.startsWith("IO:"))
        {
            bool state;
            if (data.substring(6) == "ON")
            {
                turnOnOff(true);
            }
            else if (data.substring(6) == "OFF")
                turnOnOff(false);
        }
    }
    String msg = "{\"wifi_number\":\""+wifi_number+"\","+sendPowerValue()+"}";
    Serial.print(msg);
    delay(250);
}
