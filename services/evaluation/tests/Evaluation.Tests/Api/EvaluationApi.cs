using BuildingBlocks.Testing;
using Evaluation.Tests.Application.Fakes;

namespace Evaluation.Tests.Api;

public sealed class EvaluationApi() : ApiDeTest<AssemblyMarker>(EvaluationDeTest.Ports, EvaluationDeTest.Maintenant);
