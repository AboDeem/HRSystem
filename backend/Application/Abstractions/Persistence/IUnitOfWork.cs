namespace SMIT.HR.Application.Abstractions.Persistence;

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Runs <paramref name="operation"/> inside a serializable database transaction so that a
    /// read-then-write check (such as an overlap check) cannot race with a concurrent caller
    /// performing the same check. Callers must issue all reads and writes for the operation
    /// through this same unit of work so they share the transaction's connection.
    /// </summary>
    Task<TResult> ExecuteInTransactionAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken);
}
