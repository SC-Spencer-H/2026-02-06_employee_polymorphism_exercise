using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Employee
    {
        public string Name { get; set; }
        
        public virtual int CalculateBonus()
        {
            return 100;
        }
    }
}
