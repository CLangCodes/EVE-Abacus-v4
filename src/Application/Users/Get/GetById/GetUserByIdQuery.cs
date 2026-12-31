using Application.Abstractions.Messaging;

namespace Application.Users.Get.GetById;

public sealed record GetUserByIdQuery(Guid UserId) : IQuery<UserResponse>;
