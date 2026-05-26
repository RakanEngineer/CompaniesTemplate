using Service.Contracts;

namespace Template.Services;

public class ServiceManager : IServiceManager
{
    private readonly Lazy<ITemplateItemService> templateItemService;
    private readonly Lazy<IAuthService> authService;

    public ServiceManager(Lazy<ITemplateItemService> templateItemService, Lazy<IAuthService> authService)
    {
        this.templateItemService = templateItemService;
        this.authService = authService;
    }

    public ITemplateItemService TemplateItemService => templateItemService.Value;
    public IAuthService AuthService => authService.Value;
}
