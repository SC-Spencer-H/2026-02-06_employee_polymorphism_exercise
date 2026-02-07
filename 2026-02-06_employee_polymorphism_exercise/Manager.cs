using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Manager : Employee
    {
        public Manager()
        {
            Name = "Manager";
        }

        public override int CalculateBonus()
        {
            return 1000;
        }
    }
}
