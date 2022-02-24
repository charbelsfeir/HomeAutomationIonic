using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Home.Repositories
{
    class ApplianceRepo
    {
        public static string ip;
        public static int port;
        private static string totalAppliancesCurrent = "";
        private static string houseTemperature = "";
        private static string heaterTemperature = "";
        public static void GetAppliances(List<Device> devices, Mode mode)
        {
            //List<Appliance> appliances = new List<Appliance>();
            string command = "#reqStats#";
            string response = sendMessage(command);
            //MessageBox.Show("Response: " + response);
            //Console.WriteLine(response);

            if (response != "")
            {
                //if (response.Length > 0)
                //{
                string[] app = response.Trim('@').Trim('!').Trim('#').Replace("##", "#").Split('#');
                //Debug.WriteLine(app);
                for (int i = 1; i < app.Length - 2; i++)
                {
                    string[] apps = app.ElementAt(i).Split('.');
                    int appIdx = Convert.ToInt32(apps.ElementAt(0)), appStatus = Convert.ToInt32(apps.ElementAt(1));
                    if(appIdx<devices.Count)
                    {
                        devices.ElementAt(appIdx).status = appStatus == 1 ? true : false;
                    }
                }
                totalAppliancesCurrent = app[app.Length - 2];
                string[] temperatures = app[app.Length - 1].Split('.');
                heaterTemperature = temperatures[1];
                houseTemperature = temperatures[3];
                // }
                //string[] app1 = response.Split('@');
                //string[] apps1 = app1.ElementAt(1).Split('.');
              
                if (app[0] == "E")
                {
                 
                    mode.Dawle = true;
                    
                    //picture.Image = Properties.Resources.edl;
                }
                else if (app[0] == "M")
                {
                   mode.Moteur = true;
                   // picture.Image = Properties.Resources.motor;
                }
                //else
                //{
                  //  mode.Solar = true;
                    //picture.Image = Properties.Resources.solar31;
                //}
            }


            //return appliances;
        }
         public static bool changeState(Device device)
         {
             string command = "#ONOFF." + Convert.ToString(device.deviceid+1);
             if (device.status)
             {
                 command += ".off";
                 device.status = false;
             }
             else
             {
                 command += ".on";
                device.status = true;
             }
             command += "#";
             sendMessage(command);
             //sendMessageWithoutResponse(command);
             return device.status;
         }

        private static void sendMessageWithoutResponse(string message)
        {
            TcpClient tcpClient = new TcpClient(ip, port);
            Debug.WriteLine(message);
            if (tcpClient != null)
            {
                byte[] bytes = Encoding.ASCII.GetBytes(message);
                NetworkStream stream = tcpClient.GetStream();
                stream.Write(bytes, 0, bytes.Length);
                stream.Close();
                tcpClient.Close();
            }
        }

        private static string sendMessage(string command)
        {
            string response = "";
            //MessageBox.Show("Sending: " + command);
            try
            {
                TcpClient tcpClient = new TcpClient(ip, port);
                Debug.WriteLine("IP: " + ip);
                Debug.WriteLine("Port: " + port);
                Debug.WriteLine("Sending command1 " + command);
                if (tcpClient != null)
                {
                    byte[] bytes = Encoding.ASCII.GetBytes(command);
                    Debug.WriteLine("Sending command2 " + command);
                    NetworkStream stream = tcpClient.GetStream();
                    Debug.WriteLine("Sending command3 " + command);
                    stream.Write(bytes, 0, bytes.Length);
                    if (stream.CanRead)
                    {
                        Debug.WriteLine("Stream is open");
                    }
                    StreamReader reader = new StreamReader(stream, Encoding.UTF8);
                    Debug.WriteLine("Sending command4 " + command);
                    try
                    {
                        while (!reader.EndOfStream)
                        {
                            response += (char)reader.Read();
                            if (response.EndsWith("!"))
                                break;
                        }
                        /*Debug.WriteLine(reader.Read() );
                        Debug.WriteLine(reader.Read() );
                        Debug.WriteLine(reader.Read() );
                        Debug.WriteLine(reader.Read() );*/
                        //response = reader.ReadLine();
                        Debug.WriteLine("Sending command5 " + response);
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("Error command3 " + ex.Message);
                    }
                    finally
                    {
                        reader.Close();
                    }
                    tcpClient.Close();
                }
            }
            catch (Exception ex) { }

            return response;
        }

        public static string getTotalAmps()
        {
            //string totApms = sendMessage("amps");
            //totApms += " A";
            return totalAppliancesCurrent;
        }

        public static string getVoltage()
        {
            string voltage = sendMessage("volt");
           // voltage += " V";
            return voltage;
        }

        public static string getWaterLvl()
        {
            string waterLvl = sendMessage("water");
           // waterLvl += " %";
            return waterLvl;
        }

        public static bool setTimer(int idx, string time, char unit, bool toTurnOn)
        {
            string request = "T." + idx.ToString() + "." + (toTurnOn == true ? "on" : "off") + "." + time + ":" + unit + "#";
            //MessageBox.Show(request);
            return sendMessage(request) == "OK";
        }
        public static bool setEdlLimit(string limit)
        {
            string request = string.Format("E{0}!", limit);
            // MessageBox.Show(request);
            return sendMessage(request) == "OK";
        }
        public static bool setMotorLimit(string limit)
        {
            string request = string.Format("M{0}!", limit);
            //MessageBox.Show(request);
            return sendMessage(request) == "OK";
        }
        public static bool setHeaterLimit(string limit)
        {
            string request = string.Format("C{0}.", limit);
            //MessageBox.Show(request);
            return sendMessage(request) == "OK";
        }

        public static string[] getTemps()
        {
            return new string[] { houseTemperature, heaterTemperature };
        }

    }
}
