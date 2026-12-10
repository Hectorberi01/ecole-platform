using BuildingBlocks.Testing;
using Evaluation.Application.Abstractions;
using Evaluation.Domain.Notes;

namespace Evaluation.Tests.Application.Fakes;

public sealed class DemandesModificationNoteEnMemoire(UniteDeTravailEnMemoire u)
    : DepotEnMemoire<DemandeModificationNote, DemandeModificationNoteId>(u), IDemandeModificationNoteRepository;
