using ScrVisionSystem.HAL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL
{
    public static class App
    {
        /// <summary>
        /// 机器控制系统
        /// </summary>
        public static IMachineSystem MachineSystem { get; set; }

        /// <summary>
        /// 配方实例
        /// </summary>
        public static IRecipe Recipe
        {
            get
            {
                return MachineSystem.Recipe;
            }
            set
            {
                MachineSystem.Recipe = value;
            }
        }
    }
}
