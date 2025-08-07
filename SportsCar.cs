using System;

namespace Inheritance_
{
    internal class SportsCar
    {
        public new string Brand { get; set; }
        public new string Model { get; set; }
        public new int Speed { get; set; }
        public int HorsePower { get; set; }

        internal new void Honk()
        {
            throw new NotImplementedException();
        }

        internal new void start()
        {
            throw new NotImplementedException();
        }

        internal new void stop()
        {
            throw new NotImplementedException();
        }
    }
}