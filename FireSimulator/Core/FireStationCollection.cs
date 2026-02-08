using System.Collections.Generic;
using FireSimulator.Patterns.Iterator;

namespace FireSimulator.Core
{
    public class FireStationCollection : IAggregate<FireStation>
    {
        private List<FireStation> _stations = new List<FireStation>();

        public void Add(FireStation station)
        {
            _stations.Add(station);
        }

        public IIterator<FireStation> CreateIterator()
        {
            return new FireStationIterator(_stations);
        }

        public List<FireStation> GetAll() => _stations;
    }
}