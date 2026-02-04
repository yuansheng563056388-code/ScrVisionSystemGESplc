using System;
using System.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using ZY.Common.Forms.Controls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using ZY.Common.Data;
using ScrVisionSystem.SCL.UesrMange;
using System.Windows.Forms;

namespace ScrVisionSystem.SCL
{
    public abstract class SVSystem : ISVSystem
    {
        // 单位转换比例
        public static double UnitCovRatio = 0.098067;

        public static bool NoActiveFlag = false;

        public static ReaderWriterLockSlim WriteLogLock = new ReaderWriterLockSlim();

        public static Int64 ProductCount;   // 产品生产总数

        public static Int64 ScrewCount;    // 螺丝生产总数

        public static Int64 ScrewOkCount;    // 螺丝生产ok总数

        public static Int64 ScrewUseTime;    // 批头已使用次数

        public static string LogPath = @"D:\Log";

        public static string RecipePath = @"D:\Product";

        /// <summary>
        /// 系统数据库。
        /// </summary>
        public static IOleDB systemDB = new OleSqlite("EsSystem.db", "051577");

        public static User User = new User(systemDB);

        /// <summary>
        /// 软件空闲计时器
        /// </summary>
        public static IdleTimer IdleTime = new IdleTimer();

        /// <summary>
        ///  日志输出
        /// </summary>
        public static event Action<DateTime, string> WriteLoged;

        /// <summary>
        /// 序列化工具，提供系统配置的读取和保存。
        /// </summary>
        public static IConfigTool Config = new ConfigTool();

        public abstract bool Colse();

        public abstract bool Initialize();

        public static void WriteLog(string info, bool show = false)
        {
            DateTime dt = DateTime.Now;
            FileInfo fi = new FileInfo(string.Format(LogPath + @"\{0}\{1}\{2}.txt", dt.Year, dt.Month, dt.Day));
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }

            try
            {
                WriteLogLock.EnterWriteLock();

                using (StreamWriter sw = new StreamWriter(fi.FullName, true))
                {
                    sw.WriteLine(string.Format("{0} {1}", dt.ToString("yyyy-MM-dd HH:mm:ss.fff"), info));
                    sw.Flush();
                }
            }
            catch
            {
            }
            finally
            {
                WriteLogLock.ExitWriteLock();

                if (WriteLoged != null && show)
                {
                    WriteLoged.Invoke(dt, info);
                }
            }
        }

        /// <summary>
        /// 写异常捕抓信息
        /// </summary>
        /// <param name="ex"></param>
        public static void WriteExLog(Exception ex)
        {
            WriteExLog(ex.StackTrace.ToString());
            WriteExLog(ex.Message);
        }

        public static void WriteExLog(string info, bool isAlarm = false)
        {
            DateTime dt = DateTime.Now;
            FileInfo fi = new FileInfo(string.Format(LogPath + @"\{0}\{1}\{2}.txt", dt.Year, dt.Month, dt.Day));
            if (!fi.Directory.Exists)
            {
                fi.Directory.Create();
            }

            try
            {
                WriteLogLock.EnterWriteLock();

                using (StreamWriter sw = new StreamWriter(fi.FullName, true))
                {
                    sw.WriteLine(string.Format("{0} {1}", dt.ToString("yyyy-MM-dd HH:mm:ss.fff"), info));
                    sw.Flush();
                }
            }
            catch
            {
            }
        }

        public static bool UpdateRecipeData(string recipeName = "")
        {
            if (recipeName.Length == 0) recipeName = "ALL";

            string sql = "SELECT * FROM ProductData WHERE Recipe='" + recipeName + "'";

            using (DataTable dtUser = systemDB.SelectDataTable(sql))
            {
                if (dtUser == null)
                {
                    sql = "INSERT INTO ProductData (Recipe,Productcount,ScrewCount,ScrewOkCount) VALUES('" + recipeName + "'," + ProductCount + "," + ScrewCount + "," + ScrewOkCount + ")";
                    return systemDB.OperateRecords(sql) > 0;
                }
                else
                {
                    sql = "UPDATE ProductData SET Productcount=" + ProductCount + ",ScrewCount = " + ScrewCount + ",ScrewOkCount = " + ScrewOkCount + " WHERE Recipe='" + recipeName + "'";
                    return systemDB.OperateRecords(sql) > 0;
                }
            }
        }


        public static bool GetRecipeData(string recipeName = "")
        {
            if (recipeName.Length == 0) recipeName = "ALL";

            string sql = "SELECT Productcount,ScrewCount,ScrewOkCount FROM ProductData WHERE Recipe='" + recipeName + "'";

            using (DataTable dtUser = systemDB.SelectDataTable(sql))
            {
                if (dtUser.Rows.Count > 0)
                {
                    ProductCount = Convert.ToInt64(dtUser.Rows[0][0].ToString());
                    ScrewCount = Convert.ToInt64(dtUser.Rows[0][1].ToString());
                    ScrewOkCount = Convert.ToInt64(dtUser.Rows[0][2].ToString());
                }
                else
                {
                    ProductCount = 0;
                    ScrewCount = 0;
                    ScrewOkCount = 0;
                }
            }

            return true;
        }

        public static bool UpdateBatchUseTime()
        {
            string sql = "UPDATE Screwd SET UseTime =" + ScrewUseTime  + " WHERE ID= '0 '";

            return systemDB.OperateRecords(sql) > 0;
        }


        public static bool GetBatchUseTime()
        {
            string sql = "Select * from Screwd";

            using (DataTable dtUser = systemDB.SelectDataTable(sql))
            {
                if (dtUser.Rows.Count > 0)
                {
                    ScrewUseTime = Convert.ToInt64(dtUser.Rows[0][1].ToString());
                }
            }

            return true;
        }
    }
}
