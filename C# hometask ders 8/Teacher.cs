using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders_8
{
    internal class Teacher :Person
    {
        public int Age { get; set; }
        public int Experience { get; set; } = 0;
        public double Salary { get; set; }

        public override string GetInfo()
        {
            return $"Müəllim: {FullName}, Yaş: {Age}, Təcrübə: {Experience} il, İxtisas: {Speciality}, Maaş: {Salary}";
        }
    }
}
