using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Text;

namespace aparatura.business.Concrete.Manager
{
    public sealed class ProductManager(
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContext,
        IFileHandler fileHandler,
        IMemoryCache _cache) : IProductManager
    {
        private const string cacheKey = EntityName.HomePage;
        public async Task<bool> Create(CreateProductDto model)
        {

            await unitOfWork.BeginTransactionAsync();
            var newImage = await fileHandler.UploadProductFile(model.UploadFile);


            var product = new Product()
            {
                Name = model.Name,
                CategoryId = model.CategoryId,
                Ceo = model.Ceo,
                Description = model.Description,
                Price = model.Price,
                ImageUrl = newImage,
            };

            try
            {
                await unitOfWork.GetWriteRepository<Product>().AddAsync(product);


                var subCategory =
                    await unitOfWork.GetReadRepository<SubCategory>()
                        .GetWhere(a =>
                            !a.IsDeleted && a.CategoryId == model.CategoryId && model.SubCategoryId.Contains(a.Id))
                        .ToListAsync() ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.SubCategory));
                var brands =
                    await unitOfWork.GetReadRepository<Brands>()
                        .GetWhere(a => !a.IsDeleted && model.SubCategoryId.Contains(a.Id))
                        .ToListAsync() ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Brand));


                var productSubCategory = model.SubCategoryId.Select(a => new ProductSubCategory()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    SubCategoryId = a
                }).ToList();


                await unitOfWork.GetWriteRepository<ProductSubCategory>().AddRangeAsync(productSubCategory);


                var productBrands = model.BrandsId.Select(a => new ProductBrand()
                {
                    Id = Guid.NewGuid(),
                    ProductId = product.Id,
                    BrandId = a
                }).ToList();


                await unitOfWork.GetWriteRepository<ProductBrand>().AddRangeAsync(productBrands);

                await unitOfWork.SaveChangesAsync();
                await unitOfWork.CommitTransactionAsync();
             
            }
            catch

            {
                await unitOfWork.RollbackTransactionAsync();
                fileHandler.DeleteFile(product.ImageUrl);
            }

            return true;
        }

        public async Task<bool> Delete(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);

            var product = await unitOfWork.GetReadRepository<Product>().GetDeleteEntityAsync(id, true)
                          ?? throw new NotFoundException(EntityName.Product);
            unitOfWork.GetWriteRepository<Product>().Delete(product);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<ProductCountStatistik> NewProductAsync()
        {
            // Cari dövr: ayın 1-i -> bu gün
            var now = DateTime.UtcNow;

            var currentStart = new DateTime(now.Year, now.Month, 1);
            var currentEnd = now;

            // Keçən ayın eyni dövrü
            var previousStart = currentStart.AddMonths(-1);
            var previousEnd = previousStart.AddDays(now.Day - 1);

            // Əgər keçən ayda bu qədər gün yoxdursa (məs. Fevral)
            var lastDayOfPreviousMonth = previousStart.AddMonths(1).AddDays(-1);

            if (previousEnd > lastDayOfPreviousMonth)
                previousEnd = lastDayOfPreviousMonth;

            var repository = unitOfWork.GetReadRepository<Product>();

            var currentCount = await repository
                .GetWhere(x =>
                    !x.IsDeleted &&
                    x.CreatedAt >= currentStart &&
                    x.CreatedAt <= currentEnd)
                .CountAsync();

            var previousCount = await repository
                .GetWhere(x =>
                    !x.IsDeleted &&
                    x.CreatedAt >= previousStart &&
                    x.CreatedAt <= previousEnd)
                .CountAsync();

            decimal percentage;

            if (previousCount == 0)
            {
                percentage = currentCount > 0 ? 100 : 0;
            }
            else
            {
                percentage = ((decimal)(currentCount - previousCount) / previousCount) * 100;
            }

            return new ProductCountStatistik(currentCount, percentage, previousCount);
        }

        public async Task<PaginationDto<Product>> GetAdminAll(Pagination model)
            => await unitOfWork.GetReadRepository<Product>().GetPaginationAll(model);

        public async Task<Product> GetById(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            Product? product = null;

            var endpoint = httpContext.HttpContext.GetEndpoint();

            var authorizeData = endpoint?.Metadata.GetMetadata<IAuthorizeData>() != null;
            if (authorizeData)
            {
                product = await unitOfWork.GetReadRepository<Product>().GetByIdAsync(id);
            }

            product = await unitOfWork.GetReadRepository<Product>().GetDeleteEntityAsync(id, false);

            return product ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Product));
        }

        public async Task<List<Product>> GetClientAll()
            => await unitOfWork.GetReadRepository<Product>().GetWhere(a => a.IsDeleted).Select(a => new Product()
            {
                Id = a.Id,
                Name = a.Name,
                Price = a.Price,
                ImageUrl = a.ImageUrl,
                Ceo = a.Ceo,
                CategoryId = a.CategoryId,
                IsDeleted = a.IsDeleted,
                Description = a.Description,
                Days = a.CreatedAt >= DateTime.UtcNow.ToLocalTime() ? ProductDays.New : ProductDays.Old,
                ProductBrands = a.ProductBrands.Where(a => !a.IsDeleted && a.ProductId == a.Id).ToList(),
                ProductSubCategories = a.ProductSubCategories.Where(a => !a.IsDeleted && a.ProductId == a.Id).ToList()
            }).ToListAsync();

        public async Task<bool> RestoreDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var product = await unitOfWork.GetReadRepository<Product>().GetDeleteEntityAsync(id, true)
                          ?? throw new NotFoundException(EntityName.Product);
            unitOfWork.GetWriteRepository<Product>().RestoreDeleteAsync(product);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> SoftDeleted(string id)
        {
            if (!Guid.TryParse(id, out var _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
            var product = await unitOfWork.GetReadRepository<Product>().GetDeleteEntityAsync(id, false)
                          ?? throw new NotFoundException(EntityName.Product);
            unitOfWork.GetWriteRepository<Product>().SoftDeleteAsync(product);
            await unitOfWork.SaveChangesAsync();
         
            return true;
        }

        public async Task<bool> Update(UpdateProductDto model)
        {
            var product = await unitOfWork.GetReadRepository<Product>()
                              .GetByIdAsync(model.Id)
                          ?? throw new NotFoundException(EntityName.Product);

            // Şəkil
            if (model.UploadFile is not null)
            {
                fileHandler.DeleteFile(product.ImageUrl);
                product.ImageUrl = await fileHandler.UploadProductFile(model.UploadFile);
            }

            // Product sahələri
            product.Name = model.Name;
            product.Description = model.Description;
            product.CategoryId = model.CategoryId;

            try
            {

           
            // SubCategory
            if (model.SubCategoryId is not null)
            {
                var subCategories = await unitOfWork.GetReadRepository<SubCategory>()
                    .GetWhere(x => !x.IsDeleted &&
                                   x.CategoryId == model.CategoryId &&
                                   model.SubCategoryId.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToListAsync();

                if (subCategories.Count != model.SubCategoryId.Count)
                    throw new NotFoundException(EntityName.SubCategory);

                var oldSubCategories = await unitOfWork.GetReadRepository<ProductSubCategory>()
                    .GetWhere(x => x.ProductId == product.Id && !x.IsDeleted)
                    .ToListAsync();

                unitOfWork.GetWriteRepository<ProductSubCategory>()
                    .DeleteRange(oldSubCategories); // DeleteRange / SoftDeleteRange - səndə hansıdırsa onu istifadə et

                await unitOfWork.GetWriteRepository<ProductSubCategory>()
                    .AddRangeAsync(model.SubCategoryId.Select(x => new ProductSubCategory
                    {
                        ProductId = product.Id,
                        SubCategoryId = x
                    }).ToList());
            }

            // Brand
            if (model.BrandsId is not null)
            {
                var brands = await unitOfWork.GetReadRepository<Brands>()
                    .GetWhere(x => !x.IsDeleted &&
                                   model.BrandsId.Contains(x.Id))
                    .Select(x => x.Id)
                    .ToListAsync();

                if (brands.Count != model.BrandsId.Count)
                    throw new NotFoundException(EntityName.Brand);

                var oldBrands = await unitOfWork.GetReadRepository<ProductBrand>()
                    .GetWhere(x => x.ProductId == product.Id && !x.IsDeleted)
                    .ToListAsync();

                unitOfWork.GetWriteRepository<ProductBrand>()
                    .DeleteRange(oldBrands); // DeleteRange / SoftDeleteRange

                await unitOfWork.GetWriteRepository<ProductBrand>()
                    .AddRangeAsync(model.BrandsId.Select(x => new ProductBrand
                    {
                        ProductId = product.Id,
                        BrandId = x
                    }).ToList());
            }

            unitOfWork.GetWriteRepository<Product>().Update(product);

            await unitOfWork.SaveChangesAsync();
         
            }
            catch
            {
                fileHandler.DeleteFile(product.ImageUrl);
            }
            return true;
        }
    }
}