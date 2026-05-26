using Template.Infrastructure.Data;
using Domain.Contracts.Repositories;

namespace Template.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly Lazy<ITemplateItemRepository> templateItemRepository;
    private readonly ApplicationDbContext context;

    public UnitOfWork(ApplicationDbContext context, Lazy<ITemplateItemRepository> templateItemRepository)
    {
        this.context = context ?? throw new ArgumentNullException(nameof(context));
        this.templateItemRepository = templateItemRepository ?? throw new ArgumentNullException(nameof(templateItemRepository));
    }

    public ITemplateItemRepository TemplateItemRepository => templateItemRepository.Value;

    public async Task CompleteAsync() => await context.SaveChangesAsync();
}
