using Finance.Domain.Depenses;

namespace Finance.Application.Abstractions;

public interface IDepenseRepository
{
    void Add(Depense depense);
}
