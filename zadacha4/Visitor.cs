using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha4
{
    public class Visitor
    {
     
        public string name;

        public static int totalVisitors = 0;

        public Visitor(string name)
        {
            this.name = name;

            totalVisitors++;
        }

        public string PrintInfo()
        {
            return($"Посетитель: {name}");
        }

        public static string ShowTotalVisitors()
        {
            return($"\nВсего посетителей создано: {totalVisitors}");
        }
    }
}
