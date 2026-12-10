using BuildingBlocks.Testing;
using Communication.Application.Abstractions;
using Communication.Domain.Messagerie;

namespace Communication.Tests.Application.Fakes;

public sealed class ConversationsEnMemoire(UniteDeTravailEnMemoire u) : DepotEnMemoire<Conversation, ConversationId>(u), IConversationRepository;
