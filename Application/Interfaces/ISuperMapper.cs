namespace ApplicationBusines.Interfaces
{
    public interface ISuperMapper<TIn1, TIn2, TOut>
    {
        public TOut Map(TIn1 input1, TIn2 input2);
    }
}
