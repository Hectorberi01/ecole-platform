using BuildingBlocks.Testing;
using Identite.Application.Abstractions;
using Identite.Domain.Sessions;

namespace Identite.Tests.Application.Fakes;

public sealed class SessionsEnMemoire(UniteDeTravailEnMemoire uniteDeTravail) : DepotEnMemoire<Session, SessionId>(uniteDeTravail), ISessionRepository;
