using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace SignalRMVC
{
    public class BasicChatHub : Hub
    {
        private readonly UserManager<IdentityUser> _userManager;
        public BasicChatHub(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }
        public override async Task OnConnectedAsync()
        {
            var httpContext = Context.GetHttpContext();
            var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roles = await GetUserRoles(userId);
            // Now you can use the userId as needed
            await base.OnConnectedAsync();
        }

        public string GetUserId()
        {
            var httpContext = Context.GetHttpContext();
            var userId = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return userId;
        }

        public async Task<IList<string>> GetUserRoles(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return new List<string>();
                
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return new List<string>();
                
            var roles = await _userManager.GetRolesAsync(user);
            return roles;
        }

        public static List<string> GroupsJoined { get; set; } = new List<string>();

        [Authorize]
        public async Task JoinGroup(string sender)
        {
            var user = GetUserId();
            var roles = await GetUserRoles(user);
            var role = roles?.FirstOrDefault();
            
            // If user has no role, assign them to a default group
            if (string.IsNullOrEmpty(role))
            {
                role = "DefaultUser";
            }
            
            var groupKey = Context.ConnectionId + ":" + role;
            if (!GroupsJoined.Contains(groupKey))
            {
                GroupsJoined.Add(groupKey);
                await Groups.AddToGroupAsync(Context.ConnectionId, role);
            }
        }
    }
}
