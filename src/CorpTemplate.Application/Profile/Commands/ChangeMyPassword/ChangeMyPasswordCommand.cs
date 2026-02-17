using CorpTemplate.Application.Common.Messaging;

namespace CorpTemplate.Application.Profile.Commands.ChangeMyPassword;

public sealed record ChangeMyPasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword) : ICommand<bool>;
