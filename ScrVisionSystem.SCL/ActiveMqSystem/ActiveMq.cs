using Apache.NMS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ScrVisionSystem.SCL.ActiveMqSystem
{
    public enum CorrelationIDReply
    {
        AreYouThereReply,
        ProductProcessStartReply,
        ProductProcessDataReply,
        ProductProcessEndReply,
        UserLoginReply
    }

    public enum CorrelationIDSend
    {
        AreYouThere,
        ProductProcessStart,
        ProductProcessData,
        ProductProcessEnd,
        UserLoginRequest,
        UserLogout
    }

    public class ActiveMq : SVSystem
    {
        private Setting setting;
        private IConnectionFactory factory;
        private IConnection connection;
        private ISession session;
        private IDestination destination;
        private IDestination destination1;

        private IMessageProducer producer;
        private List<IMessageConsumer> lstConsumer;
        private ITextMessage m_Message;

        public EventHandler AreYouThere_Replyed;
        public EventHandler ProductProcessStart_Reply;
        public EventHandler ProductProcessData_Reply;
        public EventHandler ProductProcessEnd_Reply;
        public EventHandler UserLogin_Reply;
        public EventHandler UserLogout_Reply;


        public Action RecAction;        // 接收信息委托


        public ITextMessage Message
        {
            get
            {
                return m_Message;
            }
        }

        public ActiveMq(Setting setting)
        {
            this.setting = setting;
        }

        public override bool Colse()
        {
            return true;
        }

        public override bool Initialize()
        {
            try
            {
                //factory = new ConnectionFactory(url);
                factory = new Apache.NMS.ActiveMQ.ConnectionFactory(setting.MesUrl);
                //connection = factory.CreateConnection();
                connection = factory.CreateConnection("admin", "admin");
                connection.Start();
                session = connection.CreateSession();
                //IDestination destination = Apache.NMS.Util.SessionUtil.GetDestination(session, "BC.TEST");
                destination = Apache.NMS.Util.SessionUtil.GetDestination(session, setting.EQPID);

                //destination = Apache.NMS.Util.SessionUtil.GetDestination(session, "S110.6.3");
                destination1 = Apache.NMS.Util.SessionUtil.GetDestination(session, "MES");

                producer = session.CreateProducer(destination1);

                foreach (CorrelationIDReply id in Enum.GetValues(typeof(CorrelationIDReply)))
                {
                    IMessageConsumer consumer = session.CreateConsumer(destination, string.Format("{0} = '{1}'", "JMSCorrelationID", id.ToString()));
                    //IMessageConsumer consumer = session.CreateConsumer(destination);

                    consumer.Listener += new MessageListener(ReviveMessage);
                }

                foreach (CorrelationIDSend id in Enum.GetValues(typeof(CorrelationIDSend)))
                {
                    IMessageConsumer consumer = session.CreateConsumer(destination, string.Format("{0} = '{1}'", "JMSCorrelationID", id.ToString()));
                    //IMessageConsumer consumer = session.CreateConsumer(destination);

                    consumer.Listener += new MessageListener(ReviveMessage);
                }

                return true;
            }
            catch (Apache.NMS.NMSConnectionException ex)
            {
                SVSystem.WriteLog("ActiveMq Initialize:" + ex.Message);
                return false;
            }
        }

        private void ReviveMessage(IMessage message)
        {
            try
            {
                if (RecAction != null)
                {
                    RecAction.Invoke();
                }

                this.m_Message = (ITextMessage)message;

                if (this.m_Message.NMSCorrelationID == CorrelationIDReply.AreYouThereReply.ToString())
                {
                    if (AreYouThere_Replyed != null)
                    {
                        AreYouThere_Replyed.Invoke(this.Message.Text, new EventArgs());
                    }
                }
                else
                {
                    SVSystem.WriteLog("Recive form MES：" + this.m_Message.Text);
                }

                if (this.m_Message.NMSCorrelationID == CorrelationIDReply.ProductProcessStartReply.ToString())
                {
                    if (ProductProcessStart_Reply != null)
                    {
                        ProductProcessStart_Reply.Invoke(this.Message.Text, new EventArgs());
                    }
                }

                if (this.m_Message.NMSCorrelationID == CorrelationIDReply.ProductProcessDataReply.ToString())
                {
                    if (ProductProcessData_Reply != null)
                    {
                        ProductProcessData_Reply.Invoke(this.Message.Text, new EventArgs());
                    }
                }

                if (this.m_Message.NMSCorrelationID == CorrelationIDReply.ProductProcessEndReply.ToString())
                {
                    if (ProductProcessEnd_Reply != null)
                    {
                        ProductProcessEnd_Reply.Invoke(this.Message.Text, new EventArgs());
                    }
                }

                if (this.m_Message.NMSCorrelationID == CorrelationIDReply.UserLoginReply.ToString())
                {
                    if (UserLogin_Reply != null)
                    {
                        UserLogin_Reply.Invoke(this.Message.Text, new EventArgs());
                    }
                }
            }
            catch (Exception ex)
            { 
                SVSystem.WriteLog("ActiveMq ReviveMessage:" + ex.Message);
            }
        }

        public bool Send(CorrelationIDSend id, string content, bool setId = false)
        {
            try
            {
                if (connection == null) return false;

                if (!connection.IsStarted)
                {
                    Initialize();
                }

                ITextMessage message = producer.CreateTextMessage();
                message.NMSCorrelationID = id.ToString();
                message.Text = content;
                message.NMSReplyTo = Apache.NMS.Util.SessionUtil.GetDestination(session, setting.EQPID);//告诉MES这条消息如果MES需要回复的话，回复的目的地是那里

                if (setId)
                {
                    message.Properties.SetString("JMSCorrelationID", id.ToString());
                }

                producer.Send(message);

                return true;
            }
            catch (Exception ex)
            {
                SVSystem.WriteLog("ActiveMqSystem Send Fun：" + ex.Message);
                return false;
            }
        }
    }
}
