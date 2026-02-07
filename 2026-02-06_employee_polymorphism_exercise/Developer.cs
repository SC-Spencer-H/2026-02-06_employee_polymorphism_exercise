using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Developer : Employee
    {
        public Developer()
        {
            Name = "Developer";
        }

        public override int CalculateBonus()
        {
            return 500;
        }
    }
}
