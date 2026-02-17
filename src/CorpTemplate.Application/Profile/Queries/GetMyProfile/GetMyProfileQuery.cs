using CorpTemplate.Application.Common.Messaging;
using CorpTemplate.Application.Profile.DTOs;

namespace CorpTemplate.Application.Profile.Queries.GetMyProfile;

public sealed record GetMyProfileQuery : IQuery<MyProfileDto>;
