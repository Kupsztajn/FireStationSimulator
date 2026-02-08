using System;
using System.Collections.Generic;
using FireSimulator.Core;

namespace FireSimulator.Patterns.Iterator
{
    public class FireStationIterator : IIterator<FireStation>
    {
        private readonly List<FireStation> _stations;
        private int _position = 0;

        public FireStationIterator(List<FireStation> stations)
        {
            _stations = stations;
        }

        public bool HasNext() => _position < _stations.Count;
        
        public FireStation Next()
        {
            if (!HasNext())
                throw new InvalidOperationException("Brak następnych elementów");
            return _stations[_position++];
        }

        public void Reset() => _position = 0;
    }
}