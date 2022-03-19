using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using uPLibrary.Networking.M2Mqtt;
using uPLibrary.Networking.M2Mqtt.Messages;

namespace Home.Repositories.Implementations
{
    class CryptoUtil
    {
        public static string hmacSha256(String plainText, String key)
        {
            var encoding = new System.Text.UTF8Encoding();
            byte[] plainTextBytes = encoding.GetBytes(plainText);
            byte[] keyBytes = encoding.GetBytes(key);

            HMACSHA256 hmac = new HMACSHA256(keyBytes);
            byte[] sign = hmac.ComputeHash(plainTextBytes);
            return BitConverter.ToString(sign).Replace("-", string.Empty);
        }
    }
    
    public class WirelessCommunication
    {
        private const string FirstConnectionTopic = "tele/+/INFO1";
        private const string StatTopic = "stat/+/POWER";
        private const string CmndTopic = "cmnd/{0}/{1}";
        //private string topicReceived, messgeReceived;
        private MqttClient mqttClient;
        private ReceivedWirelessMessage callback;
       

        public WirelessCommunication(ReceivedWirelessMessage callback, int port = 1883, string broker = "192.168.16.106")
        {
            string productKey = "a1X2bEn****";
            string deviceName = "homeassistant";
            string deviceSecret = "ga7XA6KdlEeiPXQPpRbAjOZXwG8y****";
            string timestamp = Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds).ToString();
            string plainPasswd = "clientId" + productKey + "." + deviceName + "deviceName" +
                    deviceName + "productKey" + productKey + "timestamp" + timestamp;
            string password = CryptoUtil.hmacSha256(plainPasswd, deviceSecret);
            string clientid = productKey + "." + deviceName + "|" + "timestamp=" + timestamp +
                    ",_v=paho-c#-1.0.0,securemode=2,signmethod=hmacsha256|";
            this.callback = callback;
            //MqttSign sign = new MqttSign();
            mqttClient = new MqttClient(broker, port, false, MqttSslProtocols.SSLv3, null, null);
            mqttClient.Connect(clientid);
            mqttClient.MqttMsgPublishReceived += MqttClient_MqttMsgPublishReceived;
            mqttClient.Subscribe(new string[] { FirstConnectionTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE });
            mqttClient.Subscribe(new string[] { StatTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_AT_MOST_ONCE });
        }

        private void MqttClient_MqttMsgPublishReceived(object sender, uPLibrary.Networking.M2Mqtt.Messages.MqttMsgPublishEventArgs e)
        {
            string topic = e.Topic;
            string message = Encoding.Default.GetString(e.Message);
            //if (e.Topic.StartsWith("tele"))
            //    publishTopic("esp1", "POWER", "on");
            this.callback(topic, message);
            //ReceivedWirelessMessage receivedWirelessMessage = MessageCallback;
        }

        /*public void MessageCallback(ReceivedWirelessMessage receivedWirelessMessage)
        {
            receivedWirelessMessage(topicReceived, messgeReceived);
        }*/

        public void publishTopic(string firstArg, string secondArg, string data)
        {
            Debug.WriteLine("Sending to topic " + string.Format(CmndTopic, firstArg, secondArg));
            Debug.WriteLine(data);
            mqttClient.Publish(string.Format(CmndTopic, firstArg, secondArg), Encoding.UTF8.GetBytes(data));
        }
    }
}
