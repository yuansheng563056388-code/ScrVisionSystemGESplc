using ScrVisionSystem.HAL;
using ScrVisionSystem.SCL.ActiveMqSystem;
using ScrVisionSystem.SCL.ScrewSystem;
using ScrVisionSystem.SCL.VisionSystem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

namespace ScrVisionSystem.SCL
{
    public enum MachineStatus
    {
        WaitScan,           // 等待条码扫描
        UploadStart,        // 上传开始信息
        Locking,            // 加工作业中
        Complete,           // 完成全部锁附
    }

    // 接收到登录结构体
    public class AcqReply
    {
        public bool Recived;        // 接收到标志位
        public int Code;         // 错误代码，0为成功
        public string Message;      // 接收到的信息
    }


    /// <summary>
    /// 锁附螺丝结果
    /// </summary>
    public class ScrewResult
    {
        public int Index;

        public Result203 Result;
    }

    public interface IMachineSystem : ISVSystem
    {
        /// <summary>
        /// 图元大小
        /// </summary>
         int GeSize { get; }
        /// <summary>
        /// 上次登录的MES名称
        /// </summary>
        string LastMesMame { get; set; }

        /// <summary>
        /// 上次登录的MES密码
        /// </summary>
        string LastPassword { get; set; }   

        /// <summary>
        /// 登录MES的员工名称
        /// </summary>
        string MesUser { get; set; }

        /// <summary>
        /// 工单名称
        /// </summary>
        string OrderName { get; set; }

        /// <summary>
        /// 来料批次号
        /// </summary>
        string PRODUCTLOT { get; set; }

        /// <summary>
        /// 产品等级
        /// </summary>
        string PRODUCTJUDGE { get; set; }

        /// <summary>
        /// 产品类型
        /// </summary>
        string PRODUCTCODE { get; set; }

        /// <summary>
        /// 条码
        /// </summary>
        string Barcode { get; set; }

        /// <summary>
        /// 已经扫完条码
        /// </summary>
        bool Scaned { get; set; }

        /// <summary>
        /// MES用户已登录标志位
        /// </summary>
        bool MesUserLogined { get; set; }

        /// <summary>
        /// MES在线标志位
        /// </summary>
        bool MesOnLine { get; set; }

        /// <summary>
        /// 配方程序编号字典
        /// </summary>
        Dictionary<int, string> ProgramScrewDic { get; set; }

        /// <summary>
        /// // 接收到LoginReply结果
        /// </summary>
        AcqReply AcqLoginReply { get; set; }

        /// <summary>
        /// 接收登出结果
        /// </summary>
        AcqReply AcqLogOutReply { get; set; }

        /// <summary>
        /// // 接收到AcqAreYouthere结果
        /// </summary>
        AcqReply AcqAreYouthereReply { get; set; }

        /// <summary>
        /// // 接收到ProductProcessStart结果
        /// </summary>
        AcqReply AcqProductProcessStartReply { get; set; }

        /// <summary>
        /// // 接收到ProductProcessData结果
        /// </summary>
        AcqReply AcqProductProcessDataReply { get; set; }

        /// <summary>
        /// // 接收到ProductProcessEnd结果
        /// </summary>
        AcqReply AcqProductProcessEndReply { get; set; }

        // 主页显示图片的控件
        Panel picBox { get; set; }

        MachineStatus MachineStatus { get; set; }

        ActiveMq ActiveMq { get; }

        IVisionSystem VisionSystem { get; }

        IScrewSystem ScrewSystem { get; }

        IRecipe Recipe { get; set; }

        Setting Setting { get; set; }

        void RunRecipe();

        void SetPicBox(Panel box);

        /// <summary>
        /// 显示配方导航图
        /// </summary>
        void ShowRecipe();

        /// <summary>
        /// 打开配方
        /// </summary>
        /// <returns></returns>
        bool OpenRecipe();

        bool SaveRecipe();

        /// <summary>
        /// 登录MES
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        bool UserLoginRequest(string user, string password);

        /// <summary>
        /// 登出MES
        /// </summary>
        /// <param name="user"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        bool UserLogOut(string user);

        /// <summary>
        /// 保存设置
        /// </summary>
        /// <returns></returns>
        bool SaveSetting();

        void ResetBlinkStatus();

        /// <summary>
        /// 语音输出
        /// </summary>
        /// <param name="str"></param>
        void Speech(string str);
    }
}
