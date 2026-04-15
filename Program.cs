using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Program
    {

        public abstract class Bebida{
            public abstract string GetDesc();
            public abstract double GetPrice();
        }
        public class Espresso : Bebida
        {
            public override string GetDesc() => "Espresso";
            public override double GetPrice() => 2.00;
        }
        public class Capuccino : Bebida
        {
            public override string GetDesc() => "Capuccino";
            public override double GetPrice() => 5.00;
        }
        public class Cha : Bebida
        {
            public override string GetDesc() => "Cha";
            public override double GetPrice() => 3.00;
        }
        public abstract class BebidaDeco : Bebida
        {
            protected Bebida _bebida;
            public BebidaDeco(Bebida bebida) => _bebida = bebida;
        }
        public class Leite : BebidaDeco
        {
            public Leite(Bebida bebida) : base(bebida) { }
            public override string GetDesc() => _bebida.GetDesc() + " + Leite";
            public override double GetPrice() => _bebida.GetPrice() + 1f;
        }
        public class Chantilly : BebidaDeco
        {
            public Chantilly(Bebida bebida) : base(bebida) { }
            public override string GetDesc() => _bebida.GetDesc() + " + Chantilly";
            public override double GetPrice() => _bebida.GetPrice() + 2f;
        }
        public class Canela : BebidaDeco
        {
            public Canela(Bebida bebida) : base(bebida) { }
            public override string GetDesc() => _bebida.GetDesc() + " + Canela";
            public override double GetPrice() => _bebida.GetPrice() + 0.5f;
        }
        public class Chocolate : BebidaDeco
        {
            public Chocolate(Bebida bebida) : base(bebida) { }
            public override string GetDesc() => _bebida.GetDesc() + " + Chocolate";
            public override double GetPrice() => _bebida.GetPrice() + 4f;
        }
        static void Main(string[] args)
        {
            var espressoTeste = new Canela(new Leite(new Chocolate(new Espresso())));
            Console.WriteLine($"{espressoTeste.GetDesc()} - {espressoTeste.GetPrice()}");

            var chaTeste = new Canela(new Leite(new Chocolate(new Cha())));
            Console.WriteLine($"{chaTeste.GetDesc()} - {chaTeste.GetPrice()}");
        }
    }
}
