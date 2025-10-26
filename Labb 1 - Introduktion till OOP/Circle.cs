using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Labb_1___Introduktion_till_OOP
{
    class Circle
    {
        // Fält för pi och radie
        private float pi = 3.141f;
        private int Radius;

        // Konstruktor som tar emot radien
        public Circle(int radius)
        {
            Radius = radius;
        }

        // Metod som beräknar och returnerar arean
        public float GetArea()
        {
            return Radius * Radius * pi;
        }
    }
}
