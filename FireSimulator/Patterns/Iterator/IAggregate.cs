namespace FireSimulator.Patterns.Iterator
{
    public interface IAggregate<T>
    {
        IIterator<T> CreateIterator();
    }
}