using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Home.Repositories.Implementations
{
    public class ArduinoCommunication
    {
        private SerialPort serialPort;
        private Mainform mainform;
        private DateTime timeLastMessageReceived;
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
            //Debug.WriteLine(message);
            if (isConnected())
                serialPort.Write("!" + message + "@");
            //else
            //{

            //}
        }

        public void openConnection()
        {
            string[] ports = SerialPort.GetPortNames();
            if (ports.Length > 0)
            {
                serialPort = new SerialPort(ports[0], 115200, Parity.None, 8);
                try
                {
                    foreach (string port in ports)
                    {
                        Debug.WriteLine(port);
                    }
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
