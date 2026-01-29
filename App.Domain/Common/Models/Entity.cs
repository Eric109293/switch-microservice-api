using System.Diagnostics.CodeAnalysis;

namespace App.Domain.Common.Models;

[ExcludeFromCodeCoverage]
public abstract class BaseEntity
{
    public int Id { get; set; }

    public ulong RowVersion { get; set; }
}
