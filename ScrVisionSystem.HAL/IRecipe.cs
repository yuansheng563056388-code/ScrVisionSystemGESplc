using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace ScrVisionSystem.HAL
{
    [Serializable]
    public enum Result
    {
        None,
        OK,
        NG,
    }

    [Serializable]
    public class Screw
    {
        /// <summary>
        /// 序号
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 使用的程序编号
        /// </summary>
        public int ProgramIndex { get; set; }

        /// <summary>
        /// 锁附完成结果
        /// </summary>
        public Result Result { get; set; }

        /// <summary>
        /// 在导航图显示的点位
        /// </summary>
        public Point Point { get; set; }
    }

    public interface IRecipe
    {
    
        event EventHandler CurLockIndexChanged;
        /// <summary>
        /// 配方名称
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// 配方工单
        /// </summary>
        string Order { get; set; }

        Screw CurScrew { get; set; }

        /// <summary>
        /// 使用控制器螺丝的配方序号
        /// </summary>
        int ProgarmIndex { get; set; }

        /// <summary>
        /// 当前锁付序号
        /// </summary>
        int CurLockIndex { get; set; }

        /// <summary>
        /// 配方完整路径
        /// </summary>
        string RecipePath { get; set; }

        /// <summary>
        /// 识别码
        /// </summary>
        string HeadingCode { get; set; }

        /// <summary>
        /// 最后修改日期
        /// </summary>
        string LastDate { get; set; }

        /// <summary>
        /// 创建人员
        /// </summary>
        string Author { get; set; }

        /// <summary>
        /// 产品图片
        /// </summary>
        System.Drawing.Image Image { get; set; }

        /// <summary>
        /// 螺丝集合
        /// </summary>
        List<Screw> Screws { get; set; }

        void Initial();
    }
}

