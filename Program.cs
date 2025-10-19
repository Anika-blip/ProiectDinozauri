using System;
using System.Linq;

namespace ProiectDinozauri
{
    class Carnivores
    {
        private int _height;
        private int _weight;

        public int Height
        {
            set
            {
                if(value > 0)
                    _height = value;
                else
                    _height = 0;
            }
            get { return _height; }
        }

        public int Weight
        {
            set
            {
                if( value > 0)
                    _weight = value;
                else
                    _weight = 0;
            }
            get { return _weight; }
        }

    }

    class Herbivores
    {
        private int _height;
        private int _weight;

        public int Height
        {
            set
            {
                if (value > 0)
                    _height = value;
                else
                    _height = 0;
            }
            get { return _height; }
        }

        public int Weight
        {
            set
            {
                if (value > 0)
                    _weight = value;
                else
                    _weight = 0;
            }
            get { return _weight; }
        }
    }

    class CarnivoreHerd
    {
        public Carnivores[] herd;
        private double _averageHeight;
        private int _weightTotal;

        public double HeightAverage()
        {
            int sum = 0;
            foreach (var h in herd)
            {  
                sum += h.Height; 
            }
            return sum / herd.Length;
        }

        public int WeightTotal()
        {
            int sum = 0;
            foreach( var h in herd)
            {
                sum += h.Weight;
            }
            return sum;
        }

        public double averageHeight
        {
            set { _averageHeight = value; }
            get { return _averageHeight; }
        }

        public int totalWeight
        {
            set { _weightTotal = value; }
            get { return _weightTotal; }
        }
    }

    class HerbivoreHerd
    {
        public Herbivores[] herd;
        private double _averageHeight;
        private int _weightTotal;

        public double HeightAverage()
        {
            int sum = 0;
            foreach( var h in herd)
            {
                sum += h.Height;
            }
            return sum / herd.Length;
        }

        public int WeightTotal()
        {
            int sum = 0;
            foreach ( var h in herd)
            {
                sum += h.Weight;
            }
            return sum;
        }

        public double averageHeight
        {
            set { _averageHeight = value; }
            get { return _averageHeight; }
        }

        public int totalWeight
        {
            set { _weightTotal = value; }
            get { return _weightTotal; }
        }
    }

    class Attack
    {
        public CarnivoreHerd herdC;

        public HerbivoreHerd herdH;
        bool attack = true;

        public void Rules()
        {
            if (herdH.averageHeight > 1.2 * herdC.averageHeight)
                attack = false;

            if (herdC.totalWeight < 1.2 * herdH.totalWeight)
                attack = false;
        }

        public void IsAttacking()
        {
            Rules();
            if (attack)
                Console.WriteLine("Carnivores attacked the herd");
            else
                Console.WriteLine("Carnivores were unable to attack the herd");
        }
    }

    class Test
    {
        public CarnivoreHerd herdC;
        public HerbivoreHerd herdH;
        public Attack attack;

        Random rnd = new Random();

        public void Testing(int numC, int numH)
        {
            herdC = new CarnivoreHerd
            {
                herd = new Carnivores[numC],
            };

            for (int i = 0; i < numC; i++)
            {
                herdC.herd[i] = new Carnivores
                {
                    Height = rnd.Next(100),
                    Weight = rnd.Next(100)
                };
                Console.WriteLine("Carnivore {0}:   height: {1}, weight: {2} \n", i.ToString(), herdC.herd[i].Height.ToString(), herdC.herd[i].Weight.ToString());
            }

            herdH = new HerbivoreHerd
            {
                herd = new Herbivores[numH],
            };

            for (int i = 0; i < numH; i++)
            {
                herdH.herd[i] = new Herbivores
                {
                    Height = rnd.Next(100),
                    Weight = rnd.Next(100)
                };
                Console.WriteLine("Herbivore {0}:   height: {1}, weight: {2} \n", i.ToString(), herdH.herd[i].Height.ToString(), herdH.herd[i].Weight.ToString());
            }
  
            herdC = new CarnivoreHerd
            {
                herd = herdC.herd,
                averageHeight = herdC.HeightAverage(),
                totalWeight = herdC.WeightTotal()
            };

            Console.WriteLine("Carnivore height average is {0} and their total weight is {1} \n ", herdC.averageHeight.ToString(), herdC.totalWeight.ToString());

            herdH = new HerbivoreHerd
            {
                herd = herdH.herd,
                averageHeight = herdH.HeightAverage(),
                totalWeight = herdH.WeightTotal()
            };
            Console.WriteLine("Herbivore height average is {0} and their total weight is {1} \n ", herdH.HeightAverage().ToString(), herdH.WeightTotal().ToString());

            attack = new Attack
            {
                herdC = herdC,
                herdH = herdH
            }; 
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Test test = new Test();
            test.Testing(5, 5);
            test.attack.IsAttacking();
        }
    }
}
