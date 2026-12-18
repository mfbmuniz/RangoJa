namespace RangoJa.Core.Interfaces.Repositories;

public interface IUnitOfWork
{
    Task<T> ExecuteAsync<T>(Func<Task<T>> operation);
    Task SaveAsync();
}
