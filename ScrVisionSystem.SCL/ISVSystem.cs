using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL
{
    public interface ISVSystem
    {
        /// <summary>
        /// 反初始化
        /// </summary>
        bool Colse();

        /// <summary>
        /// 初始化
        /// </summary>
        bool Initialize();
    }
}
