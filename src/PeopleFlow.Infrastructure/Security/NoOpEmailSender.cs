using Microsoft.AspNetCore.Identity;

namespace PeopleFlow.Infrastructure.Security;

public sealed class NoOpEmailSender : IEmailSender<IdentityUser<Guid>>
{
    public Task SendConfirmationLinkAsync(IdentityUser<Guid> user, string email, string confirmationLink) => Task.CompletedTask;
    public Task SendPasswordResetLinkAsync(IdentityUser<Guid> user, string email, string resetLink) => Task.CompletedTask;
    public Task SendPasswordResetCodeAsync(IdentityUser<Guid> user, string email, string resetCode) => Task.CompletedTask;
}