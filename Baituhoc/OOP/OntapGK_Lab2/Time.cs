using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace OntapGK_Lab2
{
   internal class Time
    {
        int hour;
        int minute;
        int second;
        public Time()
        {
            hour = 0;
            minute = 0;
            second = 0;
        }
        public Time (int h, int m, int s)
        {
            this.hour = h;
            this.minute = m;
            this.second = s;
        }
        public int GetHour()
        {
            return hour;
        }
        public void SetHour (int i)
        {
            hour = i;
        }
        public void Show()
        {
            Console.WriteLine("{0}:{1}:{2}", hour, minute, second);
        }
    }
}
