using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Robot
{
    class robot
    {
        public int kollife;

        public int getlife()
        {
            return kollife;
        }

        public void min(int a)
        {
            kollife = a;
            kollife = kollife / 2;
        }

        public void Kol(int startLife, int endLife)
        {
            if (startLife == 0) return;

            double percentLoss = ((double)(startLife - endLife) / startLife) * 100;

            if (percentLoss >= 50)
            {
                kollife = kollife + 30;
            }
            else if (percentLoss >= 30)
            {
                kollife = kollife + 20;
            }
        }
    }
}
