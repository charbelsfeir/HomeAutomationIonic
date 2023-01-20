using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Speech.Synthesis;
namespace Home.Repositories.Implementations
{
    public class ArduinoCommunication
    {
        private SerialPort serialPort;
        private DateTime timeLastMessageReceived;

        private const string VID = "2341";
        private const string PID = "003D";
        private const string DID = "55736313337351110112"; // using to test
                                                           //private const string DID = "55838323935351503240";// main one 


        private ReceivedArduinoMessage callback;
        private delegate void ProcessMessage(string message);
        public string transfererrormessage;
        private SpeechSynthesizer synthesizer = new SpeechSynthesizer();

        public ArduinoCommunication(ReceivedArduinoMessage callback)
        {
            this.callback = callback;
            timeLastMessageReceived = DateTime.Now;
            openConnection();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //ProcessMessage callback = Mainform.ProcessArduinoMessage; //new ProcessMessage(Mainform.ProcessArduinoMessage);
            //Mainform.ProcessArduinoMessage(serialPort.ReadLine());
            if (isConnected())
            {

                try
                {
                    string message = serialPort.ReadLine();
                    //Debug.WriteLine("Received message " + message);
                    transfererrormessage = null;
                    synthesizer.Dispose();
                    Task.Run(new Action(() =>
                    {
                        this.callback(message);
                    }));
                    timeLastMessageReceived = DateTime.Now;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error when receiving a message " + ex.Message);
                    transfererrormessage = "Error #004, " + ex.Message;
                }


            }
        }

        public void sendDate(string date)
        {
            Console.WriteLine(date);
            if (isConnected())
                serialPort.Write("(" + date + ")");
        }

        public void sendTime(string time)
        {
            Console.WriteLine(time);
            if (isConnected())
            {
                serialPort.Write("$" + time + "#");
            }
        }

        public void sendMessage(string message)
        {
            if (isConnected())
                serialPort.Write("!" + message + "@");
            //else
            //{

            //}
        }

        public void sendMessage(int message)
        {
            //this.dispatcher.invoke

            if (isConnected())
            {
                //serialPort.Write("!");
                try
                {

                    serialPort.Write(new char[] { '!', (char)message, '@' }, 0, 3);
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
            catch (Exception ex) { }
            return comports;
        }

        public void openConnection()
        {
            List<string> ports = getPortByVPid(VID, PID, DID);
            foreach (string port in ports)
            {

                //Debug.WriteLine(port);
            }
            if (ports.Count > 0)
            {
                serialPort = new SerialPort(ports[0], 115200, Parity.Odd, 8);
                try
                {
                    transfererrormessage = null;
                    serialPort.DataReceived += SerialPort_DataReceived;
                    serialPort.ReadTimeout = 600;
                    serialPort.WriteTimeout = 600;
                    serialPort.Open();
                }
                catch (Exception ex)
                {
                    string errormsg = ex.Message;
                    if (errormsg.Contains("does not exist"))
                    {
                        transfererrormessage = "Error #001, please check connection";
                        //transfererrormessage = errormsg;
                        //ErrorForm form = new ErrorForm();
                        // form.ShowDialog();
                    }
                    if (errormsg.Contains("access denied"))
                    {
                        transfererrormessage = "Error #002, please check connection";
                    }
                    else
                    {
                        transfererrormessage = "Error #006," + errormsg;
                    }
                }
            }

        }

        public bool isConnected()
        {
            if (serialPort == null)
            {
                transfererrormessage = "Error #005, please check connection";
                return false;
            }
            if ((DateTime.Now - timeLastMessageReceived).Seconds > 5)
            {


                //transfererrormessage = null;
                synthesizer.Dispose();
                if ((DateTime.Now - timeLastMessageReceived).Seconds > 20)
                {
                    transfererrormessage = "Arduino disconnected";
                    try
                    {
                        synthesizer.SelectVoiceByHints(VoiceGender.Male, VoiceAge.Adult);
                        synthesizer.SpeakAsync("Arduino disconnected");

                    }
                    catch (Exception ex)
                    {

                    }

                }
                serialPort.Close();
                openConnection();
            }
            return serialPort.IsOpen;
        }
    }
}
