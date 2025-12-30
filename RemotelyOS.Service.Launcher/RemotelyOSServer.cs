using RemotelyOS.Basic.Enums;
using RemotelyOS.Service.Launcher.Authorization;
using RemotelyOS.Service.Launcher.Controller;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;
using RemotelyOS7.TcpNetworkProvider;

namespace RemotelyOS.Service.Launcher;

public class RemotelyOSServer : TcpServerProvider
{
    private UserService _userService = new UserService();

    public UserService UserService => _userService;

    public RemotelyOSServer(NetworkServerContext options) : base(options)
    {
    }

    protected override Task<bool> OnAuthorization(AuthorizationContext context)
    {
        var str = string.Empty;
        if (context.Header.TryGetValue(Header.Variable.Controller, out str) && Enum.TryParse<ControlleRole>(str, out var controller))
        {
            if (context.Header.TryGetValue("User", out var acc) && context.Header.TryGetValue("Password", out var password) && context.Header.TryGetValue(nameof(Agent), out str) && Enum.TryParse<Agent>(str, out var agent))
            {
                if (DateTime.Now > new DateTime(2026, 3, 1))
                    return Task.FromResult(false);

                var origin = agent == Agent.Client ? 1 : 2;
                var user = _userService.GetCurrentUser(acc, password, origin);
                if (user == null)
                {
                    context.Logger?.Error($"查找用户{acc}失败，{password}，{agent}!");
                    return Task.FromResult(false);
                }

                if (DateTime.Now > user.expired)
                {
                    context.Logger?.Error($"查找用户{acc}，{password}，{agent},已过期!");
                    return Task.FromResult(false);
                }

                context.Store["expired"] = user.expired.Ticks.ToString();
                context.Store["group"] = user.group;
            }
            else
            {
                return Task.FromResult(false);
            }
            switch (controller)
            {
                case ControlleRole.Publish:
                    context.Controller = new PublishController();
                    break;
                case ControlleRole.Subscribe:
                    context.Controller = new SubscribeController();
                    break;
                case ControlleRole.Command:

                    if (agent == Agent.Client)
                        context.Controller = new ClientController();
                    else
                        context.Controller = new SlaveController();

                    break;
                default:
                    break;
            }
            return Task.FromResult(true);
        }
        else
            return Task.FromResult(false);
    }
}