using System.Collections.Generic;
using FireSimulator.Models;

namespace FireSimulator.Patterns.Observer
{
    public abstract class ObservedSubject
    {
        protected List<IObserver> observers = new List<IObserver>();

        public void AddObserver(IObserver observer)
        {
            if (!observers.Contains(observer))
                observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            observers.Remove(observer);
        }

        public void NotifyObserver(IObserver observer, Incident incident)
        {
            observer.Update(incident);
        }

        public void NotifyAll(Incident incident)
        {
            foreach (var observer in observers)
            {
                observer.Update(incident);
            }
        }
    }
}