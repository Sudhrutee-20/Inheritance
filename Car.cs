using System;

namespace Inheritance_
{
    internal class Car
    {
        public new string Brand { get; set; }
        public string Model { get; set; }
        public new int Speed { get; set; }

        internal void Honk()
        {
            throw new NotImplementedException();
        }

        internal void Start()
        {
            throw new NotImplementedException();
        }

        internal new void stop()
        {
            throw new NotImplementedException();
        }
    }
}