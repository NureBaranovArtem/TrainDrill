using Microsoft.EntityFrameworkCore;
using Npgsql;
using TrainDrill.Application.Abstractions;
using TrainDrill.Domain.Common;
using TrainDrill.Infrastructure.Persistence.Configurations;

namespace TrainDrill.Infrastructure.Persistence;

internal sealed class UnitOfWork(TrainDrillDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException e)
        {
            throw new ConflictException("The record was changed by someone else. Try again.", e);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            ConstraintName: AlertCommandConfiguration.ActiveNotifierIndex
        })
        {
            throw new ConflictException("A selected notifier is already in another running drill.", e);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation
        })
        {
            throw new ConflictException("A record with the same unique value already exists.", e);
        }
        catch (DbUpdateException e) when (e.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation
        })
        {
            throw new ConflictException(
                "The record is still in use, or it refers to a record that doesn't exist.",
                e);
        }
    }
}
