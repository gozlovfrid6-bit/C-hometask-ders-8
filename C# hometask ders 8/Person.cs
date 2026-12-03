using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders_8
{
    internal abstract class Person
    {
        public string? Id { get; set; }
        public string? Name{ get; set; }
        public string? Surname { get; set; }
        public string? Speciality{ get; set; }
        public string? GroupId{ get; set; }
        public string FullName
        {
            get { return Name + " " + Surname; }
        }
        public abstract string GetInfo();
    }
}
