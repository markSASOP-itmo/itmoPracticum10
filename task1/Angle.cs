using System;

namespace task1
{
    class Angle
    {
        private int gradus;  // явно пишем private
        private int min;
        private int sec;

        public Angle(int gradus, int min, int sec)
        {
            Gradus = gradus;  // используем свойства
            Min = min;
            Sec = sec;
        }

        public int Gradus
        {
            get { return gradus; }
            set
            {
                if (value >= 0)
                    gradus = value;
                else
                {
                    Console.WriteLine("градус не может быть отрицательным");
                    gradus = 0;
                }
            }
        }

        public int Min
        {
            get { return min; }
            set
            {
                if (value >= 0)
                    min = value;
                else
                {
                    Console.WriteLine("минута не может быть отрицательной");
                    min = 0;
                }
            }
        }

        public int Sec
        {
            get { return sec; }
            set
            {
                if (value >= 0)
                    sec = value;
                else
                {
                    Console.WriteLine("секунда не может быть отрицательной");
                    sec = 0;
                }
            }
        }

        public double ToRadians()
        {
            double totalDegrees = gradus + min / 60.0 + sec / 3600.0;
            return totalDegrees * Math.PI / 180;
        }
    }
}