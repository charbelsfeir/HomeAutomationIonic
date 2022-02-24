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
        private delegate void ProcessMessage(string message);
        public ArduinoCommunication(Mainform mainform)
        {
            this.mainform = mainform;
            string[] ports = SerialPort.GetPortNames();
            serialPort = new SerialPort(ports[0], 115200, Parity.None, 8);
            foreach (string port in ports)
            {
                Debug.WriteLine(port);
            }
            serialPort.DataReceived += SerialPort_DataReceived;
            serialPort.ReadTimeout = 500;
            serialPort.WriteTimeout = 500;
            serialPort.Open();
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //ProcessMessage callback = Mainform.ProcessArduinoMessage; //new ProcessMessage(Mainform.ProcessArduinoMessage);
            //Mainform.ProcessArduinoMessage(serialPort.ReadLine());
            this.mainform.ProcessArduinoMessage(serialPort.ReadLine());
        }

        public void sendMessage(string message)
        {
            serialPort.WriteLine("!" + message + "@");
        }
    }
}
