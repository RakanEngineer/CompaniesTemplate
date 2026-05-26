namespace Domain.Contracts.Repositories;

public interface IUnitOfWork
{
    ITemplateItemRepository TemplateItemRepository { get; }

    Task CompleteAsync();
}
