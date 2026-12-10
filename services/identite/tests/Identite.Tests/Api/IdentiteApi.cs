using BuildingBlocks.Testing;
using Identite.Tests.Application.Fakes;

namespace Identite.Tests.Api;

/// <summary>Api Identité sans Docker : routes, statuts, en-têtes, autorisations.</summary>
public sealed class IdentiteApi() : ApiDeTest<AssemblyMarker>(IdentiteDeTest.Ports, IdentiteDeTest.Maintenant);
