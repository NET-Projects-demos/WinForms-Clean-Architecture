namespace ApplicationBusines.Interfaces
{
    public interface IMapper<TIn, TOut>
    {
        public TOut Map(TIn input);
    }
}
