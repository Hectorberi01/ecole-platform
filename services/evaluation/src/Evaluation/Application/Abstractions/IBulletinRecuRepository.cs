using Evaluation.Domain.BulletinsExternes;

namespace Evaluation.Application.Abstractions;

/// <summary>Bulletins reçus de l'école d'origine d'un élève transféré.</summary>
public interface IBulletinRecuRepository
{
    void Add(BulletinRecu bulletin);
}
