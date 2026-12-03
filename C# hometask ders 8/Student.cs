using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__hometask_ders_8
{
    internal class Student :Person
    {
        private int _score;

        public int Score
        {
            get { return _score; }
            set
            {
                if (value < 0 || value > 100) throw new Exception( "Bal 0-100 arası olmalıdır");
                _score = value;
            }
        }

        public override string GetInfo()
        {
            return $"Tələbə: {FullName}, Bal: {Score}, İxtisas: {Speciality}";
        }
    }
}
