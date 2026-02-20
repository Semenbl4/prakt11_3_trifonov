using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt11_3_trifonov
{
    class robot
    {
        public int kollife;
        public int getlife()
        {
            return kollife;
        }
        public int Min(int a)
        {
            this.kollife = a / 2;
            return kollife;
        }
    }
}
