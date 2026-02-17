using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Profile.DTOs;

namespace CorpTemplate.Application.Profile.Commands.UpdateMyProfile;

public sealed record UpdateMyProfileCommand(string DisplayName) : ICommand<MyProfileDto>;
