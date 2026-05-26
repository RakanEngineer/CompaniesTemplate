namespace Service.Contracts;

public interface IServiceManager
{
    ITemplateItemService TemplateItemService { get; }
    IAuthService AuthService { get; }
}
