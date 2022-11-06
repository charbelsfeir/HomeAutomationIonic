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
    public class NanoArduinoCommunication
    {
        private SerialPort serialPortNano;
        private DateTime timeLastMessageReceived;

        private const string VID = "1A86";
        private const string PID = "7523";
        private const string DID = "5&2a9d76d&0&2"; //main one
        //private const string DID = "6&16c77ee2&0&2";

        /*private const string VID = "2341";
        private const string PID = "003D";
        //private const string DID = "55736313337351110112"; // using to test
        private const string DID = "55838323935351503240";*/
        private NanoReceivedArduinoMessage callback;
        private delegate void ProcessMessage(string message);
        public string transfererrormessage;
        
        public NanoArduinoCommunication(NanoReceivedArduinoMessage callback)
        {
            this.callback = callback;
            timeLastMessageReceived = DateTime.Now;
            openNanoConnection();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //ProcessMessage callback = Mainform.ProcessArduinoMessage; //new ProcessMessage(Mainform.ProcessArduinoMessage);
            //Mainform.ProcessArduinoMessage(serialPort.ReadLine

            if (isNanoConnected())
            {
                try
                {
                    string message = serialPortNano.ReadLine();
                    //Debug.WriteLine("Received message " + message);
                    Task.Run(new Action(() =>
                    {
                        this.callback(message);
                    }));
                }
                catch (Exception ex)
                {
                    //Debug.WriteLine("Error when receiving a message " + ex.Message);
                    transfererrormessage = " #004, " + ex.Message;
                    //Debug.WriteLine("error here 2");
                }
                timeLastMessageReceived = DateTime.Now;

            }
        }

        public void sendDate(string date)
        {
            Console.WriteLine(date);
            if (isNanoConnected())
                serialPortNano.Write("(" + date + ")");
        }

        public void sendTime(string time)
        {
            Console.WriteLine(time);
            if (isNanoConnected())
            {
                //serialPort.Write("$" + time + "#");
            }
        }

        public void sendMessage(string message)
        {
            if (isNanoConnected())
            {
                try
                {
                    serialPortNano.Write("!" + message + "@");
                }
                catch(Exception ex)
                {
                    Debug.WriteLine("Error in serial port write : " + ex.Message);
                }
            }
            //else
            //{

            //}
        }

        public void sendMessage(int message)
        {
            if (isNanoConnected())
            {
                //serialPort.Write("!");
                try
                {

                    serialPortNano.Write(new char[] { '!', (char)message, '@' }, 0, 3);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error in serial port write : " + ex.Message);

                }//serialPort.Write("@");
            }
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
            catch (Exception ex)
            {
                //Debug.WriteLine("error here 4");
            }
            return comports;
        }

        public void openNanoConnection()
        {
            List<string> ports = getPortByVPid(VID, PID, DID);
            foreach (string port in ports)
            {

                //Debug.WriteLine(port);
            }
            if (ports.Count > 0)
            {
                //serialPortNano = new SerialPort(ports[0], 115200, Parity.Odd, 8);
                serialPortNano = new SerialPort(ports[0], 115200, Parity.Even, 8);
                try
                {
                    transfererrormessage = null;
                    serialPortNano.DataReceived += SerialPort_DataReceived;
                    serialPortNano.ReadTimeout = 1100;
                    serialPortNano.WriteTimeout = 1100;
                    serialPortNano.Open();
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("error here : " + ex.Message);
                    string errormsg = ex.Message;
                    if (errormsg.Contains("does not exist"))
                    {
                        transfererrormessage = " #001, please check connection";
                        //transfererrormessage = errormsg;
                        //ErrorForm form = new ErrorForm();
                        // form.ShowDialog();
                    }
                    if (errormsg.Contains("access denied"))
                    {
                        transfererrormessage = " #002, please check connection";
                        //Debug.wri
                    }
                    else
                    {
                        transfererrormessage = " #006," + errormsg;
                    }
                }
            }

        }

        public bool isNanoConnected()
        {
            if (serialPortNano == null)
            {

                transfererrormessage = " #005, please check connection";
                return false;
            }
            if ((DateTime.Now - timeLastMessageReceived).Seconds > 5)
            {

                serialPortNano.Close();
                openNanoConnection();
                transfererrormessage = null;

            }
            return serialPortNano.IsOpen;
        }
    }
}
