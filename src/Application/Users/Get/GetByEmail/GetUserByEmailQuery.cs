using Application.Abstractions.Messaging;

namespace Application.Users.Get.GetByEmail;

public sealed record GetUserByEmailQuery(string Email) : IQuery<UserResponse>;
