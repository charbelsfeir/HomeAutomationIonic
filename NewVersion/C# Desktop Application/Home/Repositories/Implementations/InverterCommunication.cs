using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
//using System.Threading.Tasks;
using System.Windows;
//using System.Windows.Forms;


namespace Home.Repositories.Implementations
{
    public class InverterCommunication
    {
        private ReceivedInverterMessage callback;
        public SerialPort serialPort;
        private DateTime timeLastMessageReceived;
        public string transferMessage = "";
        public string GetString;
        //public List<string> SaveBytes = new List<string>();
        int newCrc;
        public bool gotresponse;
        private string pipInputBuf;
        private int pipInputPointer = 0;
        public bool ReceivedWarning = false;
        public InverterCommunication(ReceivedInverterMessage callback)
        {
            this.callback = callback;
            timeLastMessageReceived = DateTime.Now;
            openConnection();
        }
        public void openConnection()
        {
            //if(serialPort != null)
            //serialPort = new SerialPort("COM1", 2400, Parity.None, 8);
            string deviceSelected = "COM1";
            try
            {
                transferMessage = "";
                //transfererrormessage = null;
                serialPort = new SerialPort(deviceSelected, 2400, Parity.None, 8);
                serialPort.DataReceived += SerialPort_DataReceived;
                
                serialPort.Open();
            }
            catch (Exception ex)
            {
                transferMessage = "here 3 " + ex.Message;
                ReceivedWarning = true;


            }
        }
        public void sendMessage()
        {

            if (isConnected())
            {
                try
                {
                    transferMessage = "";
                    byte[] commandBytes = GetMessageBytes("QPIGS");
                    serialPort.Write(commandBytes, 0, commandBytes.Length);
                }
                catch (Exception ex)
                {
                    transferMessage = "1 " + ex.Message;
                    ReceivedWarning = true;
                }
            }
        }
        public void SendMessage(string message)
        {
            if (isConnected())
            {
                try
                {
                    byte[] commandBytes = GetMessageBytes(message);
                    serialPort.Write(commandBytes, 0, commandBytes.Length);
                    transferMessage = "";
                }
                catch (Exception ex)
                {
                    transferMessage = "1 " + ex.Message;
                    ReceivedWarning = true;
                }
            }
        }
        private static byte[] GetMessageBytes(string text)
        {
            //Get bytes for command
            byte[] command = Encoding.ASCII.GetBytes(text);

            //Get CRC for command bytes
            ushort crc = CalculateCrc(command);

            //Append CRC and CR to command
            byte[] result = new byte[command.Length + 3];
            command.CopyTo(result, 0);
            result[result.Length - 3] = (byte)((crc >> 8) & 0xFF);
            result[result.Length - 2] = (byte)((crc >> 0) & 0xFF);
            result[result.Length - 1] = 0x0d;
            //Debug.WriteLine(result);
            return result;
        }
        private static ushort CalculateCrc(byte[] pin)
        {
            ushort crc;
            byte da;
            byte ptr;
            byte bCRCHign;
            byte bCRCLow;

            int len = pin.Length;

            ushort[] crc_ta = new ushort[]
                {
                    0x0000,0x1021,0x2042,0x3063,0x4084,0x50a5,0x60c6,0x70e7,
                    0x8108,0x9129,0xa14a,0xb16b,0xc18c,0xd1ad,0xe1ce,0xf1ef
                };

            crc = 0;
            for (int index = 0; index < len; index++)
            {
                ptr = pin[index];

                da = (byte)(((byte)(crc >> 8)) >> 4);
                crc <<= 4;
                crc ^= crc_ta[da ^ (ptr >> 4)];
                da = (byte)(((byte)(crc >> 8)) >> 4);
                crc <<= 4;
                crc ^= crc_ta[da ^ (ptr & 0x0f)];
            }

            //Escape CR,LF,'H' characters
            bCRCLow = (byte)(crc & 0x00FF);
            bCRCHign = (byte)(crc >> 8);
            if (bCRCLow == 0x28 || bCRCLow == 0x0d || bCRCLow == 0x0a)
            {
                bCRCLow++;
            }
            if (bCRCHign == 0x28 || bCRCHign == 0x0d || bCRCHign == 0x0a)
            {
                bCRCHign++;
            }
            crc = (ushort)(((ushort)bCRCHign) << 8);
            crc |= bCRCLow;
            return crc;
        }
        string test3 = "";
        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            //try
            //{
            try
            {
                if (isConnected() && gotresponse == false)
                    //Task.Run(new Action(() =>
                    //{
                    //if (serialPort != null)
                    //{
                    while (serialPort.BytesToRead > 0 && gotresponse == false)
                    {
                        //transferMessage = "reached here ";
                        //MessageBox.Show("hi " + testint);
                        byte readbyte = (byte)serialPort.ReadByte();
                        if (readbyte != 0x0d && gotresponse == false)
                        {
                            try
                            {

                                GetString += (char)readbyte + "";
                                pipInputBuf += (char)readbyte;
                                pipInputPointer++;
                                transferMessage = "";
                                //SaveBytes.Add((char)readbyte + "");

                                //SaveBytes[pipInputPointer] = Convert.ToString((char)readbyte);
                                //transferMessage = " " + GetString;
                            }
                            catch (Exception ex)
                            {
                                transferMessage = "here 2 " + ex.Message;
                                ReceivedWarning = true;
                            }

                            //label.Content = testString;
                        }
                        else
                        {
                            try
                            {
                                transferMessage = "";
                                byte[] Receivedcommand = Encoding.ASCII.GetBytes(pipInputBuf);
                                newCrc = cal_crc_half(Receivedcommand, (byte)(pipInputPointer - 2));
                            }
                            catch (Exception ex)
                            {
                                ReceivedWarning = true;
                                transferMessage = "here 4 " + ex.Message;
                            }
                            //label.Content = "checking ...";
                            //gotresponse = true;
                            if (newCrc == ((((pipInputBuf[pipInputPointer - 2]) << 8) & 0xff00) | (pipInputBuf[pipInputPointer - 1] & 0xff))) // Good crc
                            {
                                try
                                {
                                    int i = pipInputPointer - 2;
                                    pipInputBuf = pipInputBuf.Substring(0, i);
                                    //serialPort.ReadExisting();
                                    pipInputBuf = "";
                                    Task.Run(new Action(() =>
                                    {
                                        this.callback(GetString);
                                    }));
                                    //this.callback(GetString);
                                    gotresponse = true;
                                    //pipInputBuf[i] = 0; // Terminate the string in the input buffer, overwriting the crc - so it can  easily be printed out
                                    pipInputPointer = 0;
                                    transferMessage = "";
                                }
                                catch (Exception ex)
                                {
                                    ReceivedWarning = true;
                                    transferMessage = "here 5 " + ex.Message;
                                }
                            }
                            else
                            {
                                try
                                {
                                    pipInputBuf = pipInputBuf.Substring(0, pipInputPointer);
                                    //pipInputBuf[pipInputPointer + 1] = 0; // Terminate the string for display...keep the crc in place for checking
                                    gotresponse = true;
                                    //transferMessage = GetString;
                                    //serialPort.ReadExisting();
                                    //transferMessage = "bad crc ";
                                    pipInputBuf = "";
                                    pipInputPointer = 0;
                                    transferMessage = "";
                                }
                                catch (Exception ex)
                                {
                                    ReceivedWarning = true;
                                    transferMessage = "here 6 " + ex.Message;
                                }
                                //GetString = "";
                                //x = 0;
                                //label_Copy.Content = "bad crc";
                                //testString = "";

                                //return (-1); // Indicate bad crc
                            }
                        }
                    }
                transferMessage = "";
            }
            catch(Exception ex)
            {
                ReceivedWarning = true;
                transferMessage = "here 11 " + ex.Message;
            }
            //}
            //}));

            //}
            //catch (Exception ex)
            //{
            //    transferMessage = "here 4 " + ex.Message ;
            //}
        }
        private static ushort cal_crc_half(byte[] pin, byte len)
        {

            ushort crc;

            byte da;
            byte ptr;
            byte bCRCHign;
            byte bCRCLow;

            ushort[] crc_ta = new ushort[]
            {
                0x0000, 0x1021, 0x2042, 0x3063, 0x4084, 0x50a5, 0x60c6, 0x70e7,
                0x8108, 0x9129, 0xa14a, 0xb16b, 0xc18c, 0xd1ad, 0xe1ce, 0xf1ef
            };
            //ptr = pin;
            crc = 0;

            for (int index = 0; index < len; index++)
            {
                ptr = pin[index];

                da = (byte)(((byte)(crc >> 8)) >> 4);
                crc <<= 4;
                crc ^= crc_ta[da ^ (ptr >> 4)];
                da = (byte)(((byte)(crc >> 8)) >> 4);
                crc <<= 4;
                crc ^= crc_ta[da ^ (ptr & 0x0f)];
            }
            //bCRCLow = crc;

            //bCRCHign = (uint8_t)(crc >> 8);

            bCRCLow = (byte)(crc & 0x00FF);
            bCRCHign = (byte)(crc >> 8);
            if (bCRCLow == 0x28 || bCRCLow == 0x0d || bCRCLow == 0x0a)

            {
                bCRCLow++;
            }
            if (bCRCHign == 0x28 || bCRCHign == 0x0d || bCRCHign == 0x0a)

            {
                bCRCHign++;
            }
            crc = (ushort)(((ushort)bCRCHign) << 8);
            crc |= bCRCLow;
            return (crc);
        }
        public bool isConnected()
        {
            if (serialPort == null)
            {
                //transfererrormessage = "Error #005, please check connection";
                return false;
            }
            //if()
            if ((DateTime.Now - timeLastMessageReceived).Seconds > 10)
            {

                //serialPort.Close();
                //openConnection();
                //transfererrormessage = null;

            }
            return serialPort.IsOpen;
        }
    }
}
