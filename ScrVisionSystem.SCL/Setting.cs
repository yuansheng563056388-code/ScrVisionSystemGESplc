using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScrVisionSystem.SCL.Setting;

namespace ScrVisionSystem.SCL
{

    [Serializable]
    public class Setting : ISetting
    {
        public string ScrewIP { get; set; }
        public int Port { get; set; }
        public int ReadTimeOut { get; set; }

        public string MesUrl { get; set; }
        public int LockDelay { get; set; }
        public string MesName { get; set; }
        public bool EnableMes { get; set; }
        public string FACTORYNAME { get; set; }
        public string EQPID { get; set; }
        public string UNITID { get; set; }
        public string ScrewID { get; set; }
        public int TryMaxTime { get; set; }
        public bool PowerAfterScanCode { get; set; }

        public Setting()
        {
            ScrewIP = "192.168.1.12";
            Port = 6112;
            ReadTimeOut = 5000;
            MesUrl = "tcp://192.168.1.160:6062";
            LockDelay = 10;
            MesName = "EQPID";
            EnableMes = true;
            TryMaxTime = 3;
            PowerAfterScanCode = true;
        }
    }
}

