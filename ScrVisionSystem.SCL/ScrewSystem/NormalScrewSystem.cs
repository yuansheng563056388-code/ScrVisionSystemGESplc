using Newtonsoft.Json;
using ScrVisionSystem.HAL;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZY.Common.Data;

namespace ScrVisionSystem.SCL.ScrewSystem
{
    #region 接收
    /// <summary>
    /// 返回结果数据类
    /// </summary>
    public class Result201
    {
        public int reply { get; set; }   // 命令码
        public int sequence { get; set; } // 回复序号，和订阅序号相同
        [JsonProperty("slave id")]
        public int slaveid { get; set; } // 响应电批编号
        public int status { get; set; }
    }

    public class Result202 : Result201
    {
        [JsonProperty("product id")]
        public int productid { get; set; }

        public int screworder { get; set; }

        [JsonProperty("screw id")]
        public int screwid { get; set; }

        [JsonProperty("screw number")]
        public int screwnumber { get; set; }

        [JsonProperty("screw count")]
        public int screwcount { get; set; }


        [JsonProperty("sn of day")]
        public int snofday { get; set; }


        [JsonProperty("bar code")]
        public int barcode { get; set; }

        public int state { get; set; }

        public int offset { get; set; }

        public int count { get; set; }

        public int total { get; set; }

        public float torque { get; set; }

        public float angle { get; set; }

        public float velocity { get; set; }

        public int step { get; set; }
    }

    [Serializable]
    public class Result203
    {
        //[JsonProperty("product id")]
        //public int productid { get; set; }

        //[JsonProperty("screw order")]
        //public int screworder { get; set; }

        //[JsonProperty("screw id")]
        //public int screwid { get; set; }

        //[JsonProperty("screw number")]
        //public int screwnumber { get; set; }

        //[JsonProperty("screw count")]
        //public int screwcount { get; set; }

        //[JsonProperty("sn of day")]
        //public int snofday { get; set; }

        //[JsonProperty("bar code")]
        //public string barcode { get; set; }
        //public int state { get; set; }

        //public List<StepItem> step { get; set; }

        //[JsonProperty("peak torque")]
        //public float peaktorque { get; set; }

        //[JsonProperty("total duration")]
        //public float totalduration { get; set; }

        //[JsonProperty("total angle")]
        //public float totalangle { get; set; }

        //[JsonProperty("peak velocity")]
        //public float peakvelocity { get; set; }

        //[JsonProperty("seat point")]
        //public float seatpoint { get; set; }

        //[JsonProperty("seat point torque")]
        //public float seatpointtorque { get; set; }

        //[JsonProperty("seat point angle")]
        //public float seatpointangle { get; set; }

        //[JsonProperty("clamp torque")]
        //public float clamptorque { get; set; }
        //public float result { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int reply { get; set; }

        public int sequence { get; set; }

        [JsonProperty("slave id")]
        public int slaveid { get; set; }

        [JsonProperty("product id")]
        public int productid { get; set; }

        [JsonProperty("screw order")]
        public int screworder { get; set; }

        [JsonProperty("screw id")]

        public int screwid { get; set; }

        [JsonProperty("screw number")]

        public int screwnumber { get; set; }

        [JsonProperty("screw count")]
        public int screwcount { get; set; }

        [JsonProperty("sn of day")]
        public int snofday { get; set; }

        [JsonProperty("bar code")]
        public string barcode { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int state { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<StepItem> step { get; set; }

        [JsonProperty("time target")]
        public float timetarget { get; set; }    // 锁付目标时间(s)

        [JsonProperty("time min")]
        public float timemin { get; set; }    // 锁付最小时间(s)

        [JsonProperty("time max")]
        public float timemax { get; set; }    // 锁付最大时间(s)

        [JsonProperty("tvelocity target")]
        public float velocitytarget { get; set; }    // 锁付目标速度(rpm)

        [JsonProperty("velocity min")]
        public float velocitymin { get; set; }    // 锁付最小速度(rpm)

        [JsonProperty("velocity max")]
        public float velocitymax { get; set; }    // 锁付最大速度(rpm)

        [JsonProperty("torque target")]
        public float torquetarget { get; set; }    // 锁付目标扭力(N.m)

        [JsonProperty("torque min")]
        public float torquemin { get; set; }    // 锁付最小扭力(N.m)

        [JsonProperty("torque max")]
        public float torquemax { get; set; }    // 锁付最大扭力(N.m)

        [JsonProperty("angle target")]
        public float angletarget { get; set; }    // 锁付目标角度(°)

        [JsonProperty("angle min")]
        public float anglemin { get; set; }    // 锁付最小角度(°)

        [JsonProperty("angle max")]
        public float anglemax { get; set; }    // 锁付最大角度(°)

        [JsonProperty("clamp torque min")]
        public float clamptorquemin { get; set; }    // 锁付最小夹紧扭力(N.m)

        [JsonProperty("clamp torque max")]
        public float clamptorquemax { get; set; }    // 锁付最大夹紧扭力(N.m)

        [JsonProperty("clamp angle min")]
        public float clampanglemin { get; set; }    // 锁付最小夹紧角度(°)

        [JsonProperty("clamp angle max")]
        public float clampanglemax { get; set; }    // 锁付最大夹紧角度(°)

        [JsonProperty("peak torque")]
        public double peaktorque { get; set; }

        [JsonProperty("total duration")]
        public double totalduration { get; set; }

        [JsonProperty("total angle")]
        public double totalangle { get; set; }

        [JsonProperty("peak velocity")]
        public double peakvelocity { get; set; }

        [JsonProperty("seat point")]
        public double seatpoint { get; set; }

        [JsonProperty("seat point torque")]
        public double seatpointtorque { get; set; }

        [JsonProperty("seat point angle")]
        public double seatpointangle { get; set; }

        [JsonProperty("clamp torque")]
        public double clamptorque { get; set; }

        [JsonProperty("clamp angle")]
        public double clampangle { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int result { get; set; }

        public Result203()
        {
            step = new List<StepItem>();
        }
    }

    [Serializable]
    public class Result213
    {
    
        public int reply { get; set; }

        [JsonProperty("slave id")]
        public int slaveid { get; set; }

        [JsonProperty("screw id")]

        public int screwid { get; set; }

        [JsonProperty("torque compensation")]

        public double torquecompensation { get; set; }


        [JsonProperty("torque valid time")]

        public double torquevalidtime { get; set; }


        [JsonProperty("torque filter time")]

        public double torquefiltertime { get; set; }


        [JsonProperty("screw count")]

        public double screwcount { get; set; }

        [JsonProperty("time target")]

        public int timetarget { get; set; }

        [JsonProperty("time min")]

        public int timemin { get; set; }

        [JsonProperty("time max")]

        public int timemax { get; set; }


        [JsonProperty("velocity target")]

        public double velocitytarget{ get; set; }

        [JsonProperty("velocity min")]

        public double velocitymin { get; set; }

        [JsonProperty("velocity max")]

        public double velocitymax { get; set; }



        [JsonProperty("torque target")]

        public float torquetarget { get; set; }

        [JsonProperty("torque min")]

        public float torquemin { get; set; }

        [JsonProperty("torque max")]

        public float torquemax { get; set; }

        [JsonProperty("angle target")]

        public double angletarget { get; set; }

        [JsonProperty("angle min")]

        public double anglemin { get; set; }

        [JsonProperty("angle max")]
        public double anglemax { get; set; }

        [JsonProperty("step count")]
        public int stepcount { get; set; }

        [JsonProperty("step valid start")]
        public int stepvalidstart { get; set; }

        public List<StepItem113> step;

        public Result213()
        {
            step = new List<StepItem113>();
        }
    }

    [Serializable]
    public class StepItem113
    {
        public int index { get; set; }
        public double velocity { get; set; }
        public double torque { get; set; }
        public double angle { get; set; }
        public int time { get; set; }

        [JsonProperty("velocity from")]
        public double velocityfrom { get; set; }

        [JsonProperty("velocity to")]
        public double velocityto { get; set; }

        public int dir { get; set; }

        public int es { get; set; }

        [JsonProperty(" ok if")]

        public int[] okif { get; set; }
    }


    [Serializable]
    public class StepItem
    {
        public double torque { get; set; }
        public double time { get; set; }
        public double angle { get; set; }
        public double velocity { get; set; }
        public int ok { get; set; }
        public int ng { get; set; }
    }

    public class Result211 : Result201
    {
        public int velocity { get; set; }

        public int time { get; set; }

        public int angle { get; set; }

    }

    public class Result212 : Result201
    {
        public float torque { get; set; }

        public int velocity { get; set; }

        public int time { get; set; }

        public int angle { get; set; }
    }

    public class Result226 : Result201
    {
        [JsonProperty("bar code")]
        public string barcode { get; set; }
    }

    public class Result225 : Result201
    {
        [JsonProperty("tighten clear")]
        public int tightenclear { get; set; }
    }

    public class Result224 : Result201
    {
        [JsonProperty("power enable")]
        public int powerenable { get; set; }
    }

    public class Result223 : Result201
    {
        [JsonProperty("product id")]
        public int productid { get; set; }

        [JsonProperty("screw id")]
        public int screwid { get; set; }
    }

    public class Result216 : Result201
    {
        [JsonProperty("screw id")]
        public int screwid { get; set; }
    }

    #endregion

    #region 发送

    public class SendBase
    {
        public int request { get; set; }


        [JsonProperty("slave id")]
        public int slaveid { get; set; }
    }

    public class Send125 : SendBase
    {
        [JsonProperty("tighten clear")]
        public int tightenclear { get; set; }

        public Send125()
        {
            request = 125;
        }
    }

    public class Send124 : SendBase
    {
        [JsonProperty("power enable")]
        public int powerenable { get; set; }

        public Send124()
        {
            request = 124;
        }
    }

    public class Send123A : SendBase
    {
        [JsonProperty("product id")]
        public int productid { get; set; }


        public Send123A()
        {
            request = 123;
        }
    }

    public class Send123B : SendBase
    {
        [JsonProperty("screw id")]
        public int screwid { get; set; }

        public Send123B()
        {
            request = 123;
        }
    }

    public class Send113 : SendBase
    {
        [JsonProperty("screw id")]
        public int screwid { get; set; }

        public Send113()
        {
            request = 113;
        }
    }


    public class Send116 : SendBase
    {
        [JsonProperty("screw id")]
        public int screwid { get; set; }

        public Send116()
        {
            request = 116;
        }
    }

    public class Send126 : SendBase
    {
        [JsonProperty("bar code")]
        public string barcode { get; set; }

        public Send126()
        {
            request = 126;
        }
    }

    public class Send101 : SendBase
    {
        public int sequence { get; set; }

        [JsonProperty("torque data")]
        public int torquedata { get; set; }

        [JsonProperty("angle data")]
        public int angledata { get; set; }

        [JsonProperty("velocity data")]
        public int velocitydata { get; set; }

        [JsonProperty("sample time")]
        public int sampletime { get; set; }

        [JsonProperty("keep alive")]
        public int keepalive { get; set; }

        [JsonProperty("cache clear")]
        public int cacheclear { get; set; }
    }

    #endregion

    /// <summary>
    /// 已经接收到待处理的结果
    /// </summary>
    public enum PendingResult
    {

        /// <summary>
        /// 写入条码响应
        /// </summary>
        reply226 = 1 << 0,
        reply201 = 1 << 1,  // 订阅响应
        reply225 = 1 << 2,  // 锁付信息控制响应
        reply224 = 1 << 3,  // 上电下电响应
        reply216 = 1 << 4, // 锁螺丝响应
        reply223 = 1 << 5, // 锁付模式响应
        reply213 = 1 << 6, // 获取螺丝参数响应
    }

    public class NormalScrewSystem : SVSystem, IScrewSystem
    {
        private TcpClient _tcpClient;
        private Setting setting;
        private object lockObjOfRec;
        private object lockObjOfSed;



        private Result203 m_Result203;

        public PendingResult PendingResult { get; set; }

        public event EventHandler<EventArgs> RecivedLockResultEven;

        public Result226 Result226 { get; set; }
        public Result201 Result201 { get; set; }
        public Result213 Result213 { get; set; }

        public Result203 Result203
        {
            get
            {
                return m_Result203;
            }
            set
            {
                m_Result203 = value;
                if (RecivedLockResultEven != null)
                {
                    SVSystem.WriteLog("1-A");
                    RecivedLockResultEven.Invoke(this, EventArgs.Empty);
                }
            }
        }


        public bool IsOpen
        {
            get
            {
                return _tcpClient.Connected;
            }
        }

        public bool IsLastScrw
        {
            get
            {
                if (Result203 != null)
                {
                    if (Result203.screwid == Result203.screworder && Result203.screwnumber == Result203.screwcount)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }

                return false;
            }
        }

        public NormalScrewSystem(Setting setting)
        {
            lockObjOfRec = new object();
            lockObjOfSed = new object();
            this.setting = setting;
            _tcpClient = new TcpClient(setting.ScrewIP, setting.Port);
            //_tcpClient.Recived += new EventHandler(ClientRecive);
            _tcpClient.Recived += new TcpClient.AsyncEventHandler(ClientRecive);

        }


        public override bool Colse()
        {
            throw new NotImplementedException();
        }

        public override bool Initialize()
        {
            if (!IsOpen)
            {
                Open();
            }


            if (IsOpen)
            {
                SubscriptionData(100, 1, false, false, false, 5, 1, true);
            }

            return true;
        }

        private async Task ClientRecive(object sender, EventArgs e)
        {
            lock (lockObjOfRec)
            {
                try
                {
                    if (!_tcpClient.Connected || _tcpClient.ReciveStr.Length <= 0) return;

                    string tempSrt = _tcpClient.ReciveStr;
                    //_tcpClient.ReciveStr = string.Empty;

                    // 查询参数的日志太多不打印
                    if (!PendingResult.HasFlag(PendingResult.reply213) || !tempSrt.Contains("213"))
                    {
                        WriteLog("Rec form EC: " + tempSrt);
                    }
 

                    if (PendingResult.HasFlag(PendingResult.reply226) && tempSrt.Contains("226"))
                    {
                        Result226 = Serializer.FromJson<Result226>(tempSrt);
                        PendingResult &= ~PendingResult.reply226;
                        return;
                    }

                    if (PendingResult.HasFlag(PendingResult.reply201) && tempSrt.Contains("201"))
                    {
                        Result201 = Serializer.FromJson<Result201>(tempSrt);
                        PendingResult &= ~PendingResult.reply201;
                        return;
                    }

                    if (PendingResult.HasFlag(PendingResult.reply225) && tempSrt.Contains("225"))
                    {
                        Result201 = Serializer.FromJson<Result225>(tempSrt);
                        PendingResult &= ~PendingResult.reply225;
                        return;
                    }

                    if (PendingResult.HasFlag(PendingResult.reply224) && tempSrt.Contains("224"))
                    {
                        Result201 = Serializer.FromJson<Result224>(tempSrt);
                        PendingResult &= ~PendingResult.reply224;
                        return;
                    }

                    if (PendingResult.HasFlag(PendingResult.reply223) && tempSrt.Contains("223"))
                    {
                        Result201 = Serializer.FromJson<Result223>(tempSrt);
                        PendingResult &= ~PendingResult.reply223;
                        return;
                    }


                    if (PendingResult.HasFlag(PendingResult.reply216) && tempSrt.Contains("216"))
                    {
                        Result201 = Serializer.FromJson<Result216>(tempSrt);
                        PendingResult &= ~PendingResult.reply216;
                        return;
                    }

                    // 获取螺丝参数响应
                    if (PendingResult.HasFlag(PendingResult.reply213) && tempSrt.Contains("213"))
                    {
                        Result213 = Serializer.FromJson<Result213>(tempSrt);
                        PendingResult &= ~PendingResult.reply213;
                        return;
                    }

                    if (tempSrt.Contains("203"))
                    {
                        SVSystem.WriteLog("2-A");
                        Result203 = Serializer.FromJson<Result203>(tempSrt);
                        //SetLockoutModeProductId(1, 2);

                        return;
                    }
                }
                catch (Exception ex)
                {
                    SVSystem.WriteLog("ClientRecive fun ex:" + ex.Message);
                }
            }
        }

        public bool SubscriptionData(int sequence, int slaveId, bool torqueDataEnable, bool angleDataEnable, bool velocityDataEnable, int sampleTime, int keepAlive, bool clear)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send101 send101 = new Send101()
                {
                    request = 101,
                    sequence = sequence,
                    slaveid = slaveId,
                    torquedata = torqueDataEnable ? 1 : 0,
                    angledata = angleDataEnable ? 1 : 0,
                    velocitydata = velocityDataEnable ? 1 : 0,
                    sampletime = sampleTime,
                    keepalive = keepAlive,
                    cacheclear = clear ? 1 : 0
                };

                string sendSrt = Serializer.ToJson(send101);
                PendingResult |= PendingResult.reply201;
                _tcpClient.Send(sendSrt);
                WriteLog("Send to EC: " + sendSrt);
                DateTime start = DateTime.Now;

                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply201;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply201));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }
        public bool TransferLockData(int request, int sequence, int slaveId, int screw)
        {
            throw new NotImplementedException();
        }

        public bool SetLockParameters(int slaveId, int velocity, int time, int angle)
        {
            throw new NotImplementedException();
        }

        public bool SetRemovalParameter(int slaveId, float torque, int velocity, int time, int angle)
        {
            throw new NotImplementedException();
        }

        public bool SetProductParameter(int slaveId, int productId, string productName, int screw)
        {
            throw new NotImplementedException();
        }

        public bool IdleRunning(int slaveId, int velocity, int time, int angle)
        {
            throw new NotImplementedException();
        }

        public bool Unscrew(int slaveId, float torque, int velocity, int time, int angle)
        {
            throw new NotImplementedException();
        }

        public bool Screw(int slaveId, int screwId)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send116 send = new Send116()
                {
                    slaveid = slaveId,
                    screwid = screwId
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply216;
                _tcpClient.Send(senStr);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;

                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply216;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply216));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool GetLockParameters(int slaveId, int screwid)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send113 send = new Send113()
                {
                    slaveid = slaveId,
                    screwid = screwid
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply213;
                _tcpClient.Send(senStr);
                //WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;

                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply213;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply213));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool TorsionTest(int slaveId, int currentPercent, int torqueValidTime, int velocity)
        {
            throw new NotImplementedException();
        }

        public bool Stop(int slaveId)
        {
            throw new NotImplementedException();
        }

        public bool CheckStatus(int slaveId)
        {
            throw new NotImplementedException();
        }

        public bool GetProductInfo(int slaveId)
        {
            throw new NotImplementedException();
        }

        public bool TorqueCalibration(int slaveId, int index, int count, int currentPercent, int torque)
        {
            throw new NotImplementedException();
        }

        public bool MotorSelfTtest(int slaveId, int ctrl)
        {
            throw new NotImplementedException();
        }

        public bool SetLockoutModeScrewId(int slaveId, int screwId)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send123B send = new Send123B()
                {
                    slaveid = slaveId,
                    screwid = screwId,
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply223;
                _tcpClient.Send(senStr);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;

                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply223;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply223));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool SetLockoutModeProductId(int slaveId, int productid)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send123A send = new Send123A()
                {
                    slaveid = slaveId,
                    productid = productid,
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply223;
                _tcpClient.Send(senStr);
                //Thread.Sleep(3000);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;

                do
                {
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply223;
                        return false;
                    }

                    Application.DoEvents();
                    Thread.Sleep(100);
                } while (PendingResult.HasFlag(PendingResult.reply223));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool PowerCotrol(int slaveId, int enable)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send124 send = new Send124()
                {
                    slaveid = slaveId,
                    powerenable = enable,
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply224;
                _tcpClient.Send(senStr);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;

                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply224;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply224));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool LockInfoCtr(int slaveId, int tightenClear)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send125 send = new Send125()
                {
                    slaveid = slaveId,
                    tightenclear = tightenClear
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply225;
                _tcpClient.Send(senStr);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;


                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply225;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply225));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool WriteBarCode(int slaveId, string barcode)
        {
            try
            {
                Monitor.Enter(lockObjOfSed);

                Send126 send = new Send126()
                {
                    slaveid = slaveId,
                    barcode = barcode
                };

                string senStr = Serializer.ToJson(send);
                PendingResult |= PendingResult.reply226;
                _tcpClient.Send(senStr);
                WriteLog("Send to EC: " + senStr);
                DateTime start = DateTime.Now;


                do
                {
                    Thread.Sleep(50);
                    if (DateTime.Now.Subtract(start).TotalMilliseconds > setting.ReadTimeOut)
                    {
                        PendingResult &= ~PendingResult.reply226;
                        return false;
                    }

                    Application.DoEvents();
                } while (PendingResult.HasFlag(PendingResult.reply226));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                Monitor.Exit(lockObjOfSed);
            }
        }

        public bool Open()
        {
            try
            {
                _tcpClient.Open();
                return _tcpClient.Connected;
            }
            catch
            {
                return false;
            }
        }
    }
}
