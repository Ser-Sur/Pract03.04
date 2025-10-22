using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Effects;

// Создать класс Pair (пара чисел). Создать необходимые методы и свойства. Определить методы метод сложения полей и 
// операцию сложения пар (а, b) + (с, d) = (а + c, b + d). Создать перегруженные методы для увеличения полей на 1,
// сложения трех пар чисел.

namespace Pract03._04
{
    class Pair
    {
        int _a;
        int _b;

        public int A { get; set; }
        public int B { get; set; }

        public Pair()
        {
            A = 1;
            B = 1;
        }
        public Pair(int a,int b)
        {
            A= a;
            B = b;
        }

        static public Pair Sum(Pair pair1, Pair pair2)
        {
            Pair pair3 = new Pair();
            pair3.A = pair1.A + pair2.A;
            pair3.B = pair1.B + pair2.B;
            return pair3;
        }
        static public Pair Sum(Pair pair1, Pair pair2, Pair pair3)
        {
            Pair pair4 = new Pair();
            pair4.A = pair1.A + pair2.A + pair3.A;
            pair4.B = pair1.B + pair2.B + pair3.B;
            return pair4;
        }

        public void AddOne()
        {
            _a++;
            _b++;
        }
        static public void AddOne(ref Pair pair1)
        {
            pair1.A++;
            pair1.B++;
        }
    }
}
