using FireSimulator.Models;

namespace FireSimulator.Patterns.Observer
{
    public interface IObserver
    {
        void Update(Incident incident);
    }
}