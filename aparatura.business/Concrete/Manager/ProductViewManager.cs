using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace aparatura.business.Concrete.Manager;

public sealed class ProductViewManager(IUnitOfWork unitOfWork , IHttpContextAccessor contextAccessor):IProductViewManager
{
    public Task<PaginationDto<ProductView>> GetAdminAsync(Pagination model)
    {
        throw new NotImplementedException();
    }

    public async Task<List<ProductMonthStatisticDto>> GetProductMonthStatistika()
    {
        var now = DateTime.UtcNow;

        var start = new DateTime(now.Year, now.Month, 1);
        var end = start.AddMonths(1);

        var query = unitOfWork.GetReadRepository<ProductView>()
            .GetWhere(x => x.ViewedAt >= start && x.ViewedAt < end);

        var totalViews = await query.CountAsync();

        var result = await query
            .GroupBy(x => new
            {
                x.ViewedAt.Month,
                x.ProductId,
                x.Product.Name
            })
            .Select(g => new ProductMonthStatisticDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.Name,
                ViewCount = g.Count(),
                Month = g.Key.Month,
              
                    
                Percentage = totalViews == 0
                    ? 0
                    : (int)g.Count() * 100 / totalViews
            })
            .OrderByDescending(x => x.ViewCount)
            .Take(6)
            .ToListAsync();

        return result;
    }

    public async  Task<ProductView> GetById(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var view = await unitOfWork.GetReadRepository<ProductView>().GetByIdAsync(id) ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.ProductView));

        return view;    
    }

    public async Task<List<ProductView>> GetProductView(string productId)
    {
        var view = await unitOfWork.GetReadRepository<ProductView>().GetWhere(a=>!a.IsDeleted && a.ProductId==Guid.Parse(productId)).ToListAsync()?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.ProductView));
        return view;
    }

    public async Task<bool> AddProductView(string id)
    {
        if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

        var product = await unitOfWork.GetReadRepository<Product>().GetByIdAsync(id)
                      ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Product));

        var sessionId = contextAccessor.HttpContext?.Request.Cookies["session_id"];

        if (string.IsNullOrEmpty(sessionId))
        {
            sessionId = Guid.NewGuid().ToString();

            contextAccessor.HttpContext?.Response.Cookies.Append(
                "session_id",
                sessionId,
                new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true,
                    Expires = DateTimeOffset.UtcNow.AddYears(1)
                });
        }

        var alreadyViewed = await unitOfWork
            .GetReadRepository<ProductView>()
            .AnyAsync(x => x.ProductId == product.Id && x.SessionId == sessionId);

        if (alreadyViewed)
            return false;

        var view = new ProductView
        {
            ProductId = product.Id,
            SessionId = sessionId,
            ViewedAt = DateTime.UtcNow
        };

        await unitOfWork.GetWriteRepository<ProductView>().AddAsync(view);
        await unitOfWork.SaveChangesAsync();

        return true;
    }
}