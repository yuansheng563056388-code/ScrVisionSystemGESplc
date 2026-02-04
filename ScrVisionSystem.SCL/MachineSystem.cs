using Apache.NMS;
using ScrVisionSystem.Extend;
using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL.ActiveMqSystem;
using ScrVisionSystem.SCL.ScrewSystem;
using ScrVisionSystem.SCL.VisionSystem;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Speech.Synthesis;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.UI;
using System.Windows.Forms;
using ZY.Common.Data;
using static ScrVisionSystem.HAL.InfoMes;

namespace ScrVisionSystem.SCL
{
    public class MachineSystem : SVSystem, IMachineSystem
    {
        private MachineStatus m_MachineStatus;
        private ActiveMq m_ActiveMq;
        private IVisionSystem m_VisionSystem;
        private IScrewSystem m_ScrewSystem;
        private int curLockIndex;               // 当前锁附第几颗
        private int tryTime;                    // 同一颗螺丝尝试次数
        private object lockObj;
        private bool recLockResultFalg;         // 接收到锁附结果标志位
        private System.Windows.Forms.Timer mesBreatheTime;
        private System.Windows.Forms.Timer scwConnectTime;
        private IRecipe m_Recipe;
        private List<ScrewResult> lstScrewResult;   // 锁螺丝结果集合

        public AcqReply AcqLoginReply { get; set; }

        public AcqReply AcqLogOutReply { get; set; }

        public AcqReply AcqAreYouthereReply { get; set; }
        public AcqReply AcqProductProcessStartReply { get; set; }
        public AcqReply AcqProductProcessDataReply { get; set; }
        public AcqReply AcqProductProcessEndReply { get; set; }



        public bool MesOnLine { get; set; }
        public Panel picBox { get; set; }
        public Setting Setting { get; set; }

        public int GeSize
        {
            get
            {
                return Screen.PrimaryScreen.WorkingArea.Width / 25;
            }
        }
        public IRecipe Recipe
        {
            get
            {
                return m_Recipe;
            }
            set
            {
                m_Recipe = value;
            }
        }
        public string Barcode { get; set; }
        public string OrderName { get; set; }

        public string PRODUCTLOT { get; set; }

        public string PRODUCTJUDGE { get; set; }
        public string MesUser { get; set; }
        public bool Scaned { get; set; }
        public bool MesUserLogined { get; set; }
        public string PRODUCTCODE { get; set; }

        public string LastMesMame { get; set; }
        public string LastPassword { get; set; }

        public Dictionary<int, string> ProgramScrewDic { get; set; }


        public MachineStatus MachineStatus
        {
            get
            {
                return m_MachineStatus;
            }
            set
            {
                m_MachineStatus = value;
            }
        }

        public ActiveMq ActiveMq
        {
            get
            {
                return m_ActiveMq;
            }
        }

        public IVisionSystem VisionSystem
        {
            get
            {
                return m_VisionSystem;
            }
        }

        public IScrewSystem ScrewSystem
        {
            get
            {
                return m_ScrewSystem;
            }
        }

        public MachineSystem()
        {
            lockObj = new object();
            lstScrewResult = new List<ScrewResult>();
            MesUser = "";
        }

        public void RunRecipe()
        {
            try
            {
                while (true)
                {
                    if (Recipe == null) continue;

                    switch (MachineStatus)
                    {
                        case MachineStatus.WaitScan:
                            // 扫码完成
                            if (Scaned)
                            {
                                lstScrewResult.Clear();
                                MachineStatus = MachineStatus.UploadStart;
                                WriteLog("扫描到条码:" + Barcode, true);

                                tryTime = 0;
                                Scaned = false;
                                ResetBlinkStatus();

                                if (!ScrewSystem.SetLockoutModeProductId(1, Recipe.CurScrew.ProgramIndex))
                                {
                                    Thread.Sleep(100);
                                    if (!ScrewSystem.SetLockoutModeProductId(1, Recipe.CurScrew.ProgramIndex))
                                    {
                                        WriteLog("切换程序失败:" + Recipe.CurScrew.ProgramIndex, true);
                                        MachineStatus = MachineStatus.WaitScan;
                                        continue;
                                    }
                                }


                                // Mes系统上传开始信息
                                // 发送给视觉开始信号
                                if (!UploadProductStart())
                                {
                                    if (AcqProductProcessDataReply.Recived)
                                    {
                                        WriteLog("上传开始信息失败!" + AcqProductProcessStartReply.Message, true);
                                        MessageBox.Show("上传UploadProductStart信息失败,MES提示：" + AcqProductProcessStartReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        MachineStatus = MachineStatus.WaitScan;
                                        continue;
                                    }
                                    else
                                    {
                                        Thread.Sleep(4000);
                                        if (!UploadProductStart())
                                        {
                                            WriteLog("上传开始信息失败!" + AcqProductProcessStartReply.Message, true);
                                            MessageBox.Show("上传UploadProductStart信息失败,MES提示：" + AcqProductProcessStartReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            tryTime = 0;
                                            Scaned = false;
                                            MachineStatus = MachineStatus.WaitScan;
                                            continue;
                                        }
                                    }
                                }
                                WriteLog("上传开始信息成功" + Barcode, true);

                                SetBlinkStatus(0, Recipe.CurScrew.Result);

                                // 电批上电
                                if (!ScrewSystem.PowerCotrol(1, 1))
                                {
                                    Thread.Sleep(200);
                                    if (!ScrewSystem.PowerCotrol(1, 1))
                                    {
                                        WriteLog("电批上电失败!", true);
                                        tryTime = 0;
                                        Scaned = false;
                                        MachineStatus = MachineStatus.WaitScan;
                                        continue;
                                    }
                                }

                                m_MachineStatus = MachineStatus.Locking;
                            }
                            break;
                        case MachineStatus.Locking:
                            // 判断视觉系统是否命中靶心进行上电、下电

                            // 上传MES结果
                            if (recLockResultFalg)
                            {
                                recLockResultFalg = false;

                                if (ScrewSystem.Result203.result == 0)
                                {
                                    tryTime = 0;

                                    //// 上传螺丝数据
                                    //if (!UploadProductData())
                                    //{
                                    //    if (AcqProductProcessDataReply.Recived)
                                    //    {
                                    //        MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    //        m_MachineStatus = MachineStatus.Complete;
                                    //        continue;
                                    //    }
                                    //    else
                                    //    {
                                    //        Thread.Sleep(4000);
                                    //        if (!UploadProductData())
                                    //        {
                                    //            WriteLog(string.Format("上传{0}螺丝数据ok失败，MES提示信息：" + AcqProductProcessDataReply.Message, Recipe.CurLockIndex + 1), true);
                                    //            MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    //            m_MachineStatus = MachineStatus.Complete;
                                    //            continue;
                                    //        }
                                    //    }
                                    //}

                                    SVSystem.ScrewCount += 1;
                                    SVSystem.ScrewOkCount += 1;
                                    Recipe.CurScrew.Result = Result.OK;
                                    //WriteLog(string.Format("上传{0}螺丝ok数据成功", Recipe.CurLockIndex + 1), true);

                                    SetBlinkStatus(Recipe.CurLockIndex, Recipe.CurScrew.Result);
                                    if (Recipe.CurLockIndex < Recipe.Screws.Count - 1)
                                    {
                                        Recipe.CurLockIndex++;
                                    }
                                    SetBlinkStatus(Recipe.CurLockIndex, Recipe.CurScrew.Result);
                                }
                                else
                                {
                                    //if (!UploadProductData())
                                    //{
                                    //    if (AcqProductProcessDataReply.Recived)
                                    //    {
                                    //        MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    //        m_MachineStatus = MachineStatus.Complete;
                                    //        continue;
                                    //    }
                                    //    else
                                    //    {
                                    //        Thread.Sleep(4000);
                                    //        if (!UploadProductData())
                                    //        {
                                    //            WriteLog(string.Format("上传{0}螺丝数据ng失败，MES提示信息：" + AcqProductProcessDataReply.Message, Recipe.CurLockIndex + 1), true);
                                    //            MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    //            m_MachineStatus = MachineStatus.Complete;
                                    //            continue;
                                    //        }
                                    //    }
                                    //}

                                    tryTime += 1;
                                    if (tryTime >= Setting.TryMaxTime)
                                    {
                                        Recipe.CurScrew.Result = Result.NG;
                                        SetBlinkStatus(Recipe.CurLockIndex, Recipe.CurScrew.Result);

                                        SVSystem.ScrewCount += 1;
                                        m_MachineStatus = MachineStatus.Complete;
                                    }
                                }
                            }

                            // 锁完最后一颗
                            if (Recipe.CurLockIndex >= Recipe.Screws.Count - 1)
                            {
                                if (Recipe.CurScrew.Result != Result.None)
                                {
                                    SVSystem.ProductCount += 1;
                                    SVSystem.UpdateRecipeData();

                                    Recipe.CurLockIndex = 0;
                                    m_MachineStatus = MachineStatus.Complete;
                                }

                            }
                            break;
                        case MachineStatus.Complete:

                            // 重置电批序号
                            ScrewSystem.LockInfoCtr(1, 1);  // 当前产品清零
                            Thread.Sleep(50);
                            ScrewSystem.PowerCotrol(1, 0);  // 电批下电

                            // 上传螺丝数据
                            if (!UploadProductData())
                            {
                                if (AcqProductProcessDataReply.Recived)
                                {
                                    WriteLog("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message);
                                    MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    Thread.Sleep(1000);
                                    if (!UploadProductData())
                                    {
                                        if (AcqProductProcessDataReply.Recived)
                                        {
                                            WriteLog("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message);
                                            MessageBox.Show("上传UploadProductData信息失败,MES提示信息：" + AcqProductProcessDataReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                        {
                                            WriteLog("上传UploadProductData信息失败,网络异常!");
                                            MessageBox.Show("上传UploadProductData信息失败,网络异常!", "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                }
                            }

                            // 产品NG不上传结束信息，不过站
                            if (!UploadProductEnd())
                            {

                                if (AcqProductProcessEndReply.Recived)
                                {
                                    MessageBox.Show("上传UploadProductEnd信息失败!MES提示信息:" + AcqProductProcessEndReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                                else
                                {
                                    Thread.Sleep(4000);
                                    if (!UploadProductEnd())
                                    {
                                        if (AcqProductProcessEndReply.Recived)
                                        {
                                            MessageBox.Show("上传UploadProductEnd信息失败!MES提示信息:" + AcqProductProcessEndReply.Message, "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                        else
                                        {
                                            WriteLog(string.Format("上传结束生产数据失败" + Barcode + "|" + "网络异常!"), true);
                                            MessageBox.Show(string.Format("上传结束生产数据失败" + Barcode + "|" + "网络异常!"), "报警", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        }
                                    }
                                    else
                                    {
                                        WriteLog(string.Format("上传结束生产数据成功" + Barcode), true);
                                    }
                                }
                            }
                            else
                            {
                                WriteLog(string.Format("上传结束生产数据成功" + Barcode), true);
                            }


                            Scaned = false;
                            App.Recipe.Initial();
                            lstScrewResult.Clear();
                            SVSystem.UpdateBatchUseTime();
                            m_MachineStatus = MachineStatus.WaitScan;
                            break;
                        default:
                            break;


                    }
                    Thread.Sleep(50);
                }
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        public void SetPicBox(Panel box)
        {
            this.picBox = box;
        }

        public override bool Colse()
        {
            ConfigTool.AppConfig.WriteNode("UserName", LastMesMame);
            ConfigTool.AppConfig.WriteNode("Password", LastPassword);

            return true;
        }

        public override bool Initialize()
        {
            AcqLoginReply = new AcqReply();
            AcqProductProcessStartReply = new AcqReply();
            AcqProductProcessDataReply = new AcqReply();
            AcqProductProcessEndReply = new AcqReply();

            LastMesMame = ConfigTool.AppConfig.ReadNode<string>("UserName", "");
            LastPassword = ConfigTool.AppConfig.ReadNode<string>("Password", "");

            // 反序列化系统设置参数。
            try
            {
                Setting = Config.LoadFromXmlFile<Setting>("Setting");

                m_ActiveMq = new ActiveMq(Setting);
                m_VisionSystem = new NormalVision(Setting);
                m_ScrewSystem = new NormalScrewSystem(Setting);
                m_ScrewSystem.Open();

                if (Setting.EnableMes)
                {
                    m_ActiveMq.Initialize();
                    mesBreatheTime = new System.Windows.Forms.Timer();
                    mesBreatheTime.Interval = 5000;
                    mesBreatheTime.Enabled = true;
                    mesBreatheTime.Tick += new EventHandler(mesBreatheTime_Tick);

                    m_ActiveMq.RecAction += new Action(() =>
                    {
                        mesBreatheTime.Stop();
                        mesBreatheTime.Start();
                    });
                }


                m_VisionSystem.Initialize();
                m_ScrewSystem.Initialize();

                m_ScrewSystem.RecivedLockResultEven += new EventHandler<EventArgs>(ReciveLockResult);

                m_ActiveMq.UserLogin_Reply += new EventHandler(UserLogin_Reply);
                m_ActiveMq.AreYouThere_Replyed += new EventHandler(AreYouThere_Replyed);
                m_ActiveMq.ProductProcessStart_Reply += new EventHandler(ProductProcessStart_Reply);
                m_ActiveMq.ProductProcessData_Reply += new EventHandler(ProductProcessData_Reply);
                m_ActiveMq.ProductProcessEnd_Reply += new EventHandler(ProductProcessEnd_Reply);

                IdleTime.Enabled = true;
                IdleTime.MaxIdle = Setting.LockDelay;
                IdleTime.Idled += new EventHandler(IdleTimeTick);

                scwConnectTime = new System.Windows.Forms.Timer();
                scwConnectTime.Interval = 2000;
                scwConnectTime.Enabled = true;
                scwConnectTime.Tick += new EventHandler(RetryConnect);


                ScrewSystem.PowerCotrol(1, 0);

                if (Setting.EnableMes)
                {
                    mesBreatheTime_Tick(new object(), new EventArgs());
                }

                SVSystem.GetRecipeData();
                SVSystem.GetBatchUseTime();


                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        private void RetryConnect(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    if (!ScrewSystem.IsOpen)
                    {
                        ScrewSystem.Open();
                        if (ScrewSystem.IsOpen)
                        {
                            Thread.Sleep(100);
                            ScrewSystem.Initialize();
                            WriteLog("重新连接电批控制器成功!", true);
                        }
                        else
                        {
                            WriteLog("重新连接电批控失败!", true);
                        }
                    }

                    if (Setting.EnableMes)
                    {
                        if (!MesOnLine)
                        {
                            m_ActiveMq.Initialize();
                        }
                    }
                }
                catch { }
            });
        }

        private void mesBreatheTime_Tick(object sender, EventArgs e)
        {
            AreYouThere areYouThere = new AreYouThere();
            areYouThere.Header = new Header();
            areYouThere.Header.MESSAGENAME = CorrelationIDSend.AreYouThere.ToString();
            areYouThere.Header.FACTORYNAME = Setting.FACTORYNAME;
            areYouThere.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
            areYouThere.Header.REPLYDESTINATIONNAME = "MES";

            areYouThere.Body = new Body();
            areYouThere.Body.EQPID = Setting.EQPID;

            areYouThere.Return = new Return();
            areYouThere.Return.RETURNMESSAGE = "";

            string sendStr = Serializer.ToXmlString(areYouThere);
            SVSystem.WriteLog("上位机发送呼吸包数据");

            if (!ActiveMq.Send(CorrelationIDSend.AreYouThere, sendStr))
            {
                SVSystem.WriteLog("发送Mes呼吸包失败!", true);
                MesOnLine = false;
            }
            else
            {
                SVSystem.WriteLog("发送Mes呼吸包成功!");
            }
        }

        private void ProductProcessEnd_Reply(object sender, EventArgs e)
        {
            try
            {
                ProductProcessEnd productProcessEnd = Serializer.FromXmlString<ProductProcessEnd>(sender as string);
                AcqProductProcessEndReply.Code = productProcessEnd.Return.RETURNCODE;
                if (AcqProductProcessStartReply.Code != 0)
                {
                    AcqProductProcessEndReply.Message = productProcessEnd.Return.RETURNMESSAGE;
                }

                AcqProductProcessEndReply.Recived = true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        private void ProductProcessData_Reply(object sender, EventArgs e)
        {
            try
            {
                ProductProcessData productProcessEnd = Serializer.FromXmlString<ProductProcessData>(sender as string);
                AcqProductProcessDataReply.Code = productProcessEnd.Return.RETURNCODE;

                if (AcqProductProcessStartReply.Code != 0)
                {
                    AcqProductProcessDataReply.Message = productProcessEnd.Return.RETURNMESSAGE;
                }

                AcqProductProcessDataReply.Recived = true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        private void ProductProcessStart_Reply(object sender, EventArgs e)
        {
            try
            {
                ProductProcessStart productProcessEnd = Serializer.FromXmlString<ProductProcessStart>(sender as string);

                AcqProductProcessStartReply.Code = productProcessEnd.Return.RETURNCODE;
                if (AcqProductProcessStartReply.Code != 0)
                {
                    AcqProductProcessStartReply.Message = productProcessEnd.Return.RETURNMESSAGE;
                }

                AcqProductProcessStartReply.Recived = true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        private void AreYouThere_Replyed(object sender, EventArgs e)
        {
            MesOnLine = true;
            WriteLog("接收到MES呼吸包信息!");
        }

        private void UserLogin_Reply(object sender, EventArgs e)
        {
            try
            {
                UserLoginRequest request = Serializer.FromXmlString<UserLoginRequest>(sender as string);

                if (request == null)
                {
                    SVSystem.WriteLog("request2：");
                }

                if (AcqLoginReply == null)
                {
                    SVSystem.WriteLog("UserLogin_ReplyA1：");
                }

                AcqLoginReply.Recived = true;
                AcqLoginReply.Code = request.Return.RETURNCODE;

                if (AcqLoginReply.Code != 0)
                {
                    AcqLoginReply.Message = request.Return.RETURNMESSAGE;
                }
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        private void IdleTimeTick(object sender, EventArgs e)
        {
            User.LogOut();
            MesUserLogined = false;
        }

        private void ReciveLockResult(object sender, EventArgs e)
        {
            lock (lockObj)
            {
                try
                {
                    WriteLog("3-A");

                    SVSystem.ScrewUseTime++;
                    if (App.Recipe == null || MachineStatus != MachineStatus.Locking) return;

                    // 把结果添加到集合
                    lstScrewResult.Add(new ScrewResult() { Index = Recipe.CurLockIndex, Result = ScrewSystem.Result203 });

                    WriteLog("4-A");
                    WriteLog(string.Format("接收到{0}螺丝数据", Recipe.CurLockIndex + 1));

                    if (ScrewSystem.Result203.result == 0)
                    {
                        if (Recipe.CurLockIndex == Recipe.Screws.Count - 1)
                        {
                            Task.Run(() => Speech("PASS"));
                        }
                        else
                        {
                            Task.Run(() => Speech("OK"));
                        }
                    }
                    else
                    {
                        Task.Run(() => Speech("NG"));
                    }

                    recLockResultFalg = true;
                }
                catch (Exception ex)
                {
                    WriteExLog(ex);
                }
            }
        }

        public void ShowRecipe()
        {
            try
            {
                this.picBox.BeginInvoke(new Action(() =>
                {
                    foreach (var item in Recipe.Screws)
                    {
                        // 图像显示
                        BlinkingLedControl bLink = new BlinkingLedControl();
                        bLink.Size = new Size(50, 50);
                        bLink.LightColor = Color.Lime;
                        bLink.Tag = item.ProgramIndex;
                        bLink.Location = item.Point;
                        bLink.LabText = (picBox.Controls.Count + 1).ToString();
                        picBox.Controls.Add(bLink);
                    }
                }));
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        public bool OpenRecipe()
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.InitialDirectory = RecipePath;
                ofd.RestoreDirectory = true;
                ofd.Filter = "Scw file|*.scw";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    if (OpenRecipe(ofd.FileName))
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        public bool OpenRecipe(string filePath)
        {
            try
            {
                FileInfo fi = new FileInfo(filePath);
                // 读取配方,后续需改进，需要知道配方类型
                Recipe = Serializer.FromBinaryFile<Recipe>(filePath);
                Recipe.RecipePath = fi.DirectoryName;
                Recipe.CurLockIndex = 0;
                Recipe.CurLockIndexChanged += new EventHandler(RecipeCurLockIndexChangedEven);

                // 切换控制器程序
                // if (!ScrewSystem.SetLockoutModeProductId(1, Recipe.ProgarmIndex)) return false;
                UpdateProgramScrewDic();

                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        private void RecipeCurLockIndexChangedEven(object sender, EventArgs e)
        {
            Thread.Sleep(300);
            Task.Run(() =>
            {
                ScrewSystem.SetLockoutModeProductId(1, Recipe.CurScrew.ProgramIndex);
            });
        }

        public bool SaveRecipe()
        {
            try
            {
                // 创建文件夹。
                DirectoryInfo di = new DirectoryInfo(RecipePath + @"\" + Recipe.Name);
                if (!di.Exists)
                {
                    di.Create();
                }
                Recipe.RecipePath = di.FullName;

                // 修改文件编辑日期。
                Recipe.LastDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                Recipe.Author = User.Name;

                UpdateProgramScrewDic();

                // 保存配方和工单。
                return Serializer.ToBinaryFile(Recipe, string.Format(@"{0}\{1}.scw", Recipe.RecipePath, Recipe.Name));
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        private void UpdateProgramScrewDic()
        {
            try
            {
                if (Recipe != null)
                {
                    ProgramScrewDic = new Dictionary<int, string>();
                    ProgramScrewDic.Add(0, "");
                    ProgramScrewDic.Add(1, "");
                    ProgramScrewDic.Add(2, "");
                    ProgramScrewDic.Add(3, "");
                    ProgramScrewDic.Add(4, "");
                    ProgramScrewDic.Add(5, "");
                    ProgramScrewDic.Add(6, "");
                    ProgramScrewDic.Add(7, "");
                    ProgramScrewDic.Add(8, "");
                    ProgramScrewDic.Add(9, "");
                    ProgramScrewDic.Add(10, "");
                    ProgramScrewDic.Add(11, "");
                    ProgramScrewDic.Add(12, "");
                    ProgramScrewDic.Add(13, "");
                    ProgramScrewDic.Add(14, "");
                    ProgramScrewDic.Add(15, "");
                    ProgramScrewDic.Add(16, "");
                }

                foreach (var item in m_Recipe.Screws)
                {
                    ProgramScrewDic[item.ProgramIndex] += item.Index + ",";
                }
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        private void SetBlinkStatus(int index, Result result)
        {
            try
            {
                this.picBox.Invoke(new Action(() =>
                {
                    if (result == Result.None)
                    {
                        (picBox.Controls[index] as BlinkingLedControl).EnableFlicker = true;
                        (picBox.Controls[index] as BlinkingLedControl).LightColor = Color.MediumVioletRed;
                    }
                    else if (result == Result.OK)
                    {
                        (picBox.Controls[index] as BlinkingLedControl).EnableFlicker = false;
                        (picBox.Controls[index] as BlinkingLedControl).LightColor = Color.Lime;
                    }
                    else if (result == Result.NG)
                    {
                        (picBox.Controls[index] as BlinkingLedControl).EnableFlicker = false;
                        (picBox.Controls[index] as BlinkingLedControl).LightColor = Color.Red;
                    }
                }));
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        public void ResetBlinkStatus()
        {
            try
            {
                this.picBox.Invoke(new Action(() =>
                {
                    for (int i = 0; i < picBox.Controls.Count; i++)
                    {
                        (picBox.Controls[i] as BlinkingLedControl).EnableFlicker = false;
                        (picBox.Controls[i] as BlinkingLedControl).LightColor = Color.Orange;
                    }
                }));
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
            }
        }

        public bool UploadProductData()
        {
            try
            {
                if (!Setting.EnableMes) return true;

                ProductProcessData productProcessData = new ProductProcessData();
                productProcessData.Header = new Header();
                productProcessData.Header.MESSAGENAME = CorrelationIDSend.ProductProcessData.ToString();
                productProcessData.Header.FACTORYNAME = Setting.FACTORYNAME;
                productProcessData.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                productProcessData.Header.REPLYDESTINATIONNAME = "MES";

                productProcessData.Body = new ProductProcessDataBody();
                productProcessData.Body.EQPID = Setting.EQPID;
                productProcessData.Body.UNITID = Setting.UNITID;
                productProcessData.Body.OPERATORID = MesUser;
                productProcessData.Body.PRODUCTID = Barcode;
                productProcessData.Body.PRODUCTCODE = PRODUCTCODE;
                productProcessData.Body.WORKORDER = OrderName;
                productProcessData.Body.PRODUCTLOT = PRODUCTLOT;
                productProcessData.Body.PRODUCTJUDGE = ScrewSystem.Result203.result == 0 ? "OK" : "NG";
                productProcessData.Body.ITEMLIST = new List<ITEM>();


                for (int i = 0; i < lstScrewResult.Count; i++)
                {
                    WriteLog("8-A");

                    ITEM iTEM = new ITEM();
                    iTEM.ITEMNAME = "ScrewTighten" + (i + 1).ToString();

                    // 螺丝步骤
                    SITE ScrewNumber = new SITE();
                    ScrewNumber.SITENAME = "ScrewNumber";
                    ScrewNumber.SITEVALUE = (lstScrewResult[i].Index + 1).ToString();

                    // 总步骤的锁附扭力
                    SITE ScrewTestTorque = new SITE();
                    ScrewTestTorque.SITENAME = "ScrewTestTorque";
                    ScrewTestTorque.SITEVALUE = (lstScrewResult[i].Result.peaktorque / SVSystem.UnitCovRatio).ToString("F3");

                    // 扭力上下限
                    SITE ScrewSetTorqueRange = new SITE();
                    ScrewSetTorqueRange.SITENAME = "ScrewSetTorqueRange";
                    ScrewSetTorqueRange.SITEVALUE = string.Format("{0}~{1}",
                        (lstScrewResult[i].Result.torquemin / SVSystem.UnitCovRatio).ToString("F3"), (lstScrewResult[i].Result.torquemax / SVSystem.UnitCovRatio).ToString("F3"));

                    // 锁付步骤OK结果
                    SITE ScrewResult = new SITE();
                    ScrewResult.SITENAME = "ScrewResult";
                    ScrewResult.SITEVALUE = lstScrewResult[i].Result.result == 0 ? "ok" : "ng";

                    // 锁付步骤角度范围(°)
                    SITE ScrewSetAngleRange = new SITE();
                    ScrewSetAngleRange.SITENAME = "ScrewSetAngleRange";
                    ScrewSetAngleRange.SITEVALUE = string.Format("{0}~{1}", lstScrewResult[i].Result.anglemin.ToString(), lstScrewResult[i].Result.anglemax.ToString());

                    // 锁付步骤角度(°)
                    SITE ScrewAngle = new SITE();
                    ScrewAngle.SITENAME = "ScrewAngle";
                    ScrewAngle.SITEVALUE = lstScrewResult[i].Result.totalangle.ToString();

                    // 总步骤的锁附扭力
                    SITE ScrewSetTorque = new SITE();
                    ScrewSetTorque.SITENAME = "ScrewSetTorque";
                    ScrewSetTorque.SITEVALUE = (lstScrewResult[i].Result.torquetarget / SVSystem.UnitCovRatio).ToString("F3");


                    iTEM.SITELIST = new List<SITE>();
                    iTEM.SITELIST.AddRange(new SITE[] { ScrewNumber, ScrewTestTorque, ScrewSetTorqueRange, ScrewResult, ScrewAngle, ScrewSetAngleRange, ScrewSetTorque });

                    productProcessData.Body.ITEMLIST.Add(iTEM);
                }


                // 电批ID
                ITEM iTEMScrewDriver = new ITEM();
                iTEMScrewDriver.ITEMNAME = "ScrewDriverName";
                SITE siteScrewDriver = new SITE();
                siteScrewDriver.SITENAME = "ScrewDriver";
                siteScrewDriver.SITEVALUE = Setting.ScrewID;
                iTEMScrewDriver.SITELIST = new List<SITE>();
                iTEMScrewDriver.SITELIST.Add(siteScrewDriver);

                productProcessData.Return = new Return();
                productProcessData.Return.RETURNMESSAGE = "";

                WriteLog("10-A");

                string sendStr = Serializer.ToXmlString(productProcessData);
                WriteLog("发送ProductProcessData:" + sendStr);

                if (!Setting.EnableMes) return true;


                AcqProductProcessDataReply.Recived = false;
                AcqProductProcessDataReply.Code = -1;
                AcqProductProcessDataReply.Message = string.Empty;

                DateTime start = DateTime.Now;

                WriteLog("11-A");


                if (ActiveMq.Send(CorrelationIDSend.ProductProcessData, sendStr))
                {
                    do
                    {
                        if (DateTime.Now.Subtract(start).TotalMilliseconds > 5000)
                        {
                            return false;
                        }

                        Thread.Sleep(100);
                        Application.DoEvents();
                    } while (!AcqProductProcessDataReply.Recived);
                }

                if (AcqProductProcessDataReply.Code != 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }
        private bool UploadProductEnd()
        {
            try
            {
                if (!Setting.EnableMes) return true;

                //// NG产品不上传信息不过站
                //if (ScrewSystem.Result203.result != 0) return true;

                ProductProcessEnd productProcessDataEnd = new ProductProcessEnd();
                productProcessDataEnd.Header = new Header();
                productProcessDataEnd.Header.MESSAGENAME = CorrelationIDSend.ProductProcessEnd.ToString();
                productProcessDataEnd.Header.FACTORYNAME = Setting.FACTORYNAME;
                productProcessDataEnd.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                productProcessDataEnd.Header.REPLYDESTINATIONNAME = "MES";

                productProcessDataEnd.Body = new ProductProcessEndBody();
                productProcessDataEnd.Body.EQPID = Setting.EQPID;
                productProcessDataEnd.Body.UNITID = Setting.UNITID;
                productProcessDataEnd.Body.OPERATORID = MesUser;
                productProcessDataEnd.Body.PRODUCTID = Barcode;
                productProcessDataEnd.Body.PRODUCTCODE = PRODUCTCODE;
                productProcessDataEnd.Body.WORKORDER = OrderName;
                productProcessDataEnd.Body.PRODUCTLOT = PRODUCTLOT;
                productProcessDataEnd.Body.PRODUCTJUDGE = ScrewSystem.Result203.result == 0 ? "OK" : "NG";

                //DEFECT dEFECT = new DEFECT();
                //dEFECT.DEFECTCODE = "Erro1";
                //productProcessDataEnd.Body.DEFECTLIST = new List<DEFECT> { dEFECT };

                //MATERIAL mATERIAL = new MATERIAL();
                //mATERIAL.MATERIALTYPE = "ACF";
                //mATERIAL.MATERIALLOT = "1";
                //mATERIAL.MATERIALID = "BL";
                //mATERIAL.MATERIALQTY = "2";

                //productProcessDataEnd.Body.MATERIALLIST = new List<MATERIAL> { mATERIAL };

                productProcessDataEnd.Return = new Return();
                productProcessDataEnd.Return.RETURNMESSAGE = "";

                string sendStr = Serializer.ToXmlString(productProcessDataEnd);

                if (productProcessDataEnd.Body.PRODUCTJUDGE == "OK")
                {
                    WriteLog("发送 OK-ProductProcessEnd:" + sendStr);
                }
                else if (productProcessDataEnd.Body.PRODUCTJUDGE == "NG")
                {
                    WriteLog("发送 NG-ProductProcessEnd:" + sendStr);
                }

                AcqProductProcessEndReply.Recived = false;
                AcqProductProcessEndReply.Code = -1;
                AcqProductProcessEndReply.Message = string.Empty;

                DateTime start = DateTime.Now;


                if (ActiveMq.Send(CorrelationIDSend.ProductProcessEnd, sendStr))
                {
                    do
                    {
                        if (DateTime.Now.Subtract(start).TotalMilliseconds > 5000)
                        {
                            return false;
                        }

                        Thread.Sleep(100);
                        Application.DoEvents();
                    } while (!AcqProductProcessEndReply.Recived);
                }

                if (AcqProductProcessEndReply.Code != 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        private bool UploadProductStart()
        {
            try
            {
                if (!Setting.EnableMes) return true;

                ProductProcessStart productProcessStart = new ProductProcessStart();
                productProcessStart.Header = new Header();
                productProcessStart.Header.MESSAGENAME = CorrelationIDSend.ProductProcessStart.ToString();
                productProcessStart.Header.FACTORYNAME = Setting.FACTORYNAME;
                productProcessStart.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                productProcessStart.Header.REPLYDESTINATIONNAME = "MES";

                productProcessStart.Body = new ProductProcessStartBody();
                productProcessStart.Body.EQPID = Setting.EQPID;
                productProcessStart.Body.UNITID = Setting.UNITID;
                productProcessStart.Body.OPERATORID = MesUser;
                productProcessStart.Body.WORKORDER = OrderName;
                productProcessStart.Body.PRODUCTLOT = PRODUCTLOT;
                productProcessStart.Body.PRODUCTID = Barcode;

                productProcessStart.Return = new Return();
                productProcessStart.Return.RETURNMESSAGE = "";

                string sendStr = Serializer.ToXmlString(productProcessStart);
                SVSystem.WriteLog("发送ProductProcessStart:" + sendStr);


                AcqProductProcessStartReply.Recived = false;
                AcqProductProcessStartReply.Code = -1;
                AcqProductProcessStartReply.Message = string.Empty;

                DateTime start = DateTime.Now;
                if (ActiveMq.Send(CorrelationIDSend.ProductProcessStart, sendStr))
                {
                    do
                    {
                        if (DateTime.Now.Subtract(start).TotalMilliseconds > 5000)
                        {
                            return false;
                        }

                        Thread.Sleep(100);
                        Application.DoEvents();
                    } while (!AcqProductProcessStartReply.Recived);
                }

                if (AcqProductProcessStartReply.Code != 0)
                {
                    return false;
                }

                WriteLog("上传开始信息成功!");

                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        public bool UserLoginRequest(string user, string password)
        {
            try
            {
                if (!Setting.EnableMes) return true;

                UserLoginRequest productProcessDataEnd = new UserLoginRequest();
                productProcessDataEnd.Header = new Header();
                productProcessDataEnd.Header.MESSAGENAME = CorrelationIDSend.UserLoginRequest.ToString();
                productProcessDataEnd.Header.FACTORYNAME = Setting.FACTORYNAME;
                productProcessDataEnd.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                productProcessDataEnd.Header.REPLYDESTINATIONNAME = "MES";

                productProcessDataEnd.Body = new UserLoginRequestBody();
                productProcessDataEnd.Body.EQPID = Setting.EQPID;
                productProcessDataEnd.Body.UNITID = Setting.UNITID;
                productProcessDataEnd.Body.USERNAME = user;
                productProcessDataEnd.Body.PASSWORD = password;

                productProcessDataEnd.Return = new Return();
                productProcessDataEnd.Return.RETURNCODE = 0;
                productProcessDataEnd.Return.RETURNMESSAGE = "";


                string sendStr = Serializer.ToXmlString(productProcessDataEnd);
                WriteLog("发送UserLoginRequest:" + sendStr);

                AcqLoginReply.Recived = false;
                AcqLoginReply.Code = -1;
                AcqLoginReply.Message = string.Empty;

                DateTime start = DateTime.Now;

                if (ActiveMq.Send(CorrelationIDSend.UserLoginRequest, sendStr))
                {
                    do
                    {
                        if (DateTime.Now.Subtract(start).TotalMilliseconds > 5000)
                        {
                            return false;
                        }

                        Thread.Sleep(100);
                        Application.DoEvents();
                    } while (!AcqLoginReply.Recived);
                }

                if (AcqLoginReply.Code != 0)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        public bool UserLogOut(string user)
        {
            try
            {
                if (!Setting.EnableMes) return true;

                UserLogOutRequest productProcessDataEnd = new UserLogOutRequest();
                productProcessDataEnd.Header = new Header();
                productProcessDataEnd.Header.MESSAGENAME = CorrelationIDSend.UserLoginRequest.ToString();
                productProcessDataEnd.Header.FACTORYNAME = Setting.FACTORYNAME;
                productProcessDataEnd.Header.TRANSACTIONID = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                productProcessDataEnd.Header.REPLYDESTINATIONNAME = "MES";

                productProcessDataEnd.Body = new UserLogOutRequestBody();
                productProcessDataEnd.Body.EQPID = Setting.EQPID;
                productProcessDataEnd.Body.USERNAME = user;

                productProcessDataEnd.Return = new Return();
                productProcessDataEnd.Return.RETURNCODE = 0;
                productProcessDataEnd.Return.RETURNMESSAGE = "";


                string sendStr = Serializer.ToXmlString(productProcessDataEnd);
                WriteLog("发送UserLogOut:" + sendStr);

                AcqLoginReply.Recived = false;
                AcqLoginReply.Code = -1;
                AcqLoginReply.Message = string.Empty;

                return ActiveMq.Send(CorrelationIDSend.UserLogout, sendStr);
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        public bool SaveSetting()
        {
            try
            {
                return Config.SaveToXmlFile(Setting, "Setting");
            }
            catch (Exception ex)
            {
                WriteExLog(ex);
                return false;
            }
        }

        public void Speech(string str)
        {
            try
            {
                // 创建一个SpeechSynthesizer对象
                using (SpeechSynthesizer synthesizer = new SpeechSynthesizer())
                {
                    // 设置语音输出语言（例如英语）
                    synthesizer.SelectVoice("Microsoft Zira Desktop"); // 可以根据系统安装的语言和声音选择

                    // 要朗读的文本
                    string textToSpeak = str;

                    // 配置朗读的属性（可选）
                    synthesizer.Volume = 100; // 音量（0-100）
                    synthesizer.Rate = 0; // 语速（-10 到 10，默认是0）

                    // 开始朗读文本
                    synthesizer.Speak(textToSpeak);
                }
            }
            catch { }
        }
    }
}
