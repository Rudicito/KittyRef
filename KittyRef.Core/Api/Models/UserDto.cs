using osu.NET.Models.Users;

namespace KittyRef.Core.Api.Models
{
    public class UserDto
    {
        public required int Id { get; init; }
        public required string Username { get; init; }
        public required string AvatarUrl { get; init; }
        public required string Url { get; init; }
    }

    public static class UserApiUtils
    {
        public static UserDto FromOsuNet(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                AvatarUrl = user.AvatarUrl,
                Url = $"https://osu.ppy.sh/users/{user.Id}",
            };
        }
    }
}
