using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScrVisionSystem.HAL
{
    [Serializable]
    public class Recipe : IRecipe
    {
        private int m_CurLockIndex;

        [field: NonSerialized]
        public event EventHandler CurLockIndexChanged;

        public string Name { get; set; }
        public string HeadingCode { get; set; }
        public Image Image { get; set; }
        public List<Screw> Screws { get; set; }
        public string RecipePath { get; set; }
        public string LastDate { get; set; }
        public string Author { get; set; }
        public int ProgarmIndex { get; set; }
        public string Order { get; set; }
        public int CurLockIndex
        {
            get
            {
                return m_CurLockIndex;
            }
            set
            {
                if (m_CurLockIndex != value)
                {
                    m_CurLockIndex = value;
                    if (CurLockIndexChanged !=null)
                    {
                        CurLockIndexChanged.Invoke(null,new EventArgs());
                    }
                }
            }
        }
        public Screw CurScrew
        {
            get
            {
                return Screws[CurLockIndex];
            }
            set
            {
                Screws[CurLockIndex] = value;
            }
        }

        public Recipe()
        {
            Screws = new List<Screw>();
            Name = "Product1";
            ProgarmIndex = 1;
        }

        public void Initial()
        {
            foreach (Screw screw in Screws)
            {
                screw.Result = Result.None;
            }

            CurLockIndex = 0;
        }
    }
}
