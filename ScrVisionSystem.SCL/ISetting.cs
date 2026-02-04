using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL
{
    public interface ISetting
    {
        bool EnableMes { get; set; }
        string ScrewIP { get; set; }
        int Port { get; set; }

        int ReadTimeOut { get; set; }

        int LockDelay { get; set; }

        string MesUrl { get; set; }

        string MesName { get; set; }

        /// <summary>
        /// 工厂名称
        /// </summary>
        string FACTORYNAME { get; set; }

        /// <summary>
        /// 设备ID
        /// </summary>
        string EQPID { get; set; }

        /// <summary>
        /// 设备单元名称
        /// </summary>
        string UNITID { get; set; }

        /// <summary>
        /// 电批编号
        /// </summary>
        string ScrewID { get; set; }

        /// <summary>
        /// 锁螺丝最多尝试次数
        /// </summary>
        int TryMaxTime { get; set; }

        /// <summary>
        /// 扫码后才可以使能
        /// </summary>
        bool PowerAfterScanCode { get; set; }
    }
}
