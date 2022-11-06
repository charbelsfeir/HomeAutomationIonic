
using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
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
    
    public class MqttCommunication
    {
        private const string FirstConnectionTopic = "tele/+/INFO1";
        private const string StatTopic = "stat/+/POWER";
        private const string CmndWiredTopic = "cmnd/wired/+/POWER";
        private const string CmndTopic = "cmnd/{0}/{1}";
        private const string NotificationTopic = "stat/notification";
        private MqttClient mqttClient;
        private ReceivedMqttMessage callback;
        public bool MqqtIsConnected = false;

        public MqttCommunication(ReceivedMqttMessage callback, int port = 1883, string broker = "192.168.16.170")
        {
            string productKey = "a1X2bEn****";
            string deviceName = "homeassistant";
            string deviceSecret = "ga7XA6KdlEeiPXQPpRbAjOZXwG8y****";
            string timestamp = Convert.ToInt64((DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalMilliseconds).ToString();
            string plainPasswd = "clientId" + productKey + "." + deviceName + "deviceName" +
                                 deviceName + "productKey" + productKey + "timestamp" + timestamp;
            string password = CryptoUtil.hmacSha256(plainPasswd, deviceSecret);
            string clientid = deviceName+productKey;/* + "." + deviceName + "|" + "timestamp=" + timestamp +
                              ",_v=paho-c#-1.0.0,securemode=2,signmethod=hmacsha256|";*/
            this.callback = callback;
            //MqttSign sign = new MqttSign();
            mqttClient = new MqttClient(broker, port, false, MqttSslProtocols.SSLv3, null, null);
            try
            {
                mqttClient.Connect(clientid, "", "", true, 2, true, "stat/will", "will message", true, 60);
                MqqtIsConnected = true;
            }
            catch(Exception ex)
            {
                MqqtIsConnected = false;
                Debug.WriteLine("wiresless not connected : "+ex.Message);
            }
            mqttClient.MqttMsgPublishReceived += MqttClient_MqttMsgPublishReceived;
            //mqttClient.
            mqttClient.Subscribe(new string[] { FirstConnectionTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
            mqttClient.Subscribe(new string[] { StatTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
            mqttClient.Subscribe(new string[] { CmndWiredTopic }, new byte[] { MqttMsgBase.QOS_LEVEL_EXACTLY_ONCE });
        }
        
        
        private void MqttClient_MqttMsgPublishReceived(object sender, uPLibrary.Networking.M2Mqtt.Messages.MqttMsgPublishEventArgs e)
        {
            string topic = e.Topic;
            string message = Encoding.Default.GetString(e.Message);
            this.callback(topic, message);
        }
        
        public void publishTopic(string firstArg, string secondArg, string data)
        {
            Debug.WriteLine("Sending to topic " + string.Format(CmndTopic, firstArg, secondArg));
            Debug.WriteLine(data);
            mqttClient.Publish(string.Format(CmndTopic, firstArg, secondArg), Encoding.UTF8.GetBytes(data));
        }

        public void publishNotification(string data)
        {
            Debug.WriteLine(data);
            mqttClient.Publish(NotificationTopic, Encoding.UTF8.GetBytes(data));
        }
        
        public void publishWiredTopic(string topic, string data)
        {
            mqttClient.Publish(topic, Encoding.UTF8.GetBytes(data));
        }
    }
}