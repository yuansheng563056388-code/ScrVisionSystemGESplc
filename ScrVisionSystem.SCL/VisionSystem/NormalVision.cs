using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.SCL.VisionSystem
{
    public class NormalVision : SVSystem ,IVisionSystem
    {
        private Setting setting;

        public NormalVision(Setting setting)
        {
            this.setting = setting;
        }

        public override bool Colse()
        {
            return true;
        }

        public override bool Initialize()
        {
            return true;
        }
    }
}
