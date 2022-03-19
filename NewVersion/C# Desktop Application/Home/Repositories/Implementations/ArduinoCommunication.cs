using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Home.Repositories.Implementations
{
    public class ArduinoCommunication
    {
        private SerialPort serialPort;
        private Mainform mainform;
        private DateTime timeLastMessageReceived;

        private const string VID = "2341";
        private const string PID = "003D";
        private const string DID = "55838323935351503240";

        private delegate void ProcessMessage(string message);
        public ArduinoCommunication(Mainform mainform)
        {
            this.mainform = mainform;
            timeLastMessageReceived = DateTime.Now;
            openConnection();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //ProcessMessage callback = Mainform.ProcessArduinoMessage; //new ProcessMessage(Mainform.ProcessArduinoMessage);
            //Mainform.ProcessArduinoMessage(serialPort.ReadLine());
            if (isConnected())
            {
                string message = serialPort.ReadLine();
                Task.Run(new Action(() =>
                {
                    this.mainform.ProcessArduinoMessage(message);
                }));
            }
            timeLastMessageReceived = DateTime.Now;
        }

        public void sendMessage(string message)
        {
            if (isConnected())
                serialPort.Write("!" + message + "@");
            //else
            //{

            //}
        }

        private static List<string> getPortByVPid(String VID, String PID, string DID)
        {
            List<string> comports = new List<string>();
            try
            {
                String pattern = String.Format("SYSTEM\\CurrentControlSet\\Enum\\USB\\VID_{0}&PID_{1}\\{2}\\Device Parameters", VID, PID, DID);
                /*Regex _rx = new Regex(pattern, RegexOptions.IgnoreCase);*/

                RegistryKey rk1 = Registry.LocalMachine;
                RegistryKey rk2 = rk1.OpenSubKey(pattern);
                comports.Add((string)rk2.GetValue("PortName"));
            }
            catch(Exception ex) { }
            return comports;
        }

        public void openConnection()
        {
            List<string> ports = getPortByVPid(VID, PID, DID);
            foreach (string port in ports)
            {

                Debug.WriteLine(port);
            }
            if (ports.Count > 0)
            {
                serialPort = new SerialPort(ports[0], 115200, Parity.Even, 8);
                try
                {
                   
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.ReadTimeout = 500;
                    serialPort.WriteTimeout = 500;
                    serialPort.Open();
                }
                catch (Exception ex)
                {

                }
            }

        }

        public bool isConnected()
        {
            if (serialPort == null)
                return false;
            if ((DateTime.Now - timeLastMessageReceived).Seconds > 5)
            {
                serialPort.Close();
                openConnection();
            }
            return serialPort.IsOpen;
        }
    }
}
