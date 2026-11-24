namespace aparatura.business.Concrete.Manager;

public sealed class ContactManager(IUnitOfWork unitOfWork) : IContactManager
{
   public async Task<PaginationDto<ContactDto>> GetAdminAll(Pagination model)
{
    var query = unitOfWork
        .GetReadRepository<Contact>()
        .GetAll()
        .AsNoTracking();

    var count = await query.CountAsync();

    var items = await query
        .OrderByDescending(x => x.Id)
        .Skip((model.page - 1) * model.size)
        .Take(model.size)
        .Select(result => new ContactDto(
            result.Id.ToString(),

            result.WorkingHours,

            result.Phones
                .Where(x => !x.IsDeleted)
                .ToList(),

            result.Emails
                .Where(x => !x.IsDeleted)
                .ToList(),

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.Address)
                .FirstOrDefault() ?? string.Empty,

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.City)
                .FirstOrDefault() ?? string.Empty,

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.PostalCode)
                .FirstOrDefault() ?? string.Empty,

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.Latitude)
                .FirstOrDefault(),

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.Longitude)
                .FirstOrDefault(),

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.GoogleMapsUrl)
                .FirstOrDefault(),

            result.Locations
                .Where(x => !x.IsDeleted)
                .Select(x => x.Country)
                .FirstOrDefault() ?? string.Empty,

            result.IsDeleted
        ))
        .ToListAsync();

    var totalPages = (int)Math.Ceiling(
        (double)count / model.size
    );

    return new PaginationDto<ContactDto>
    {
        Items = items,
        CurrentPage = model.page,
        PageSize = model.size,
        TotalCount = count,
        TotalPages = totalPages
    };
}
    public async Task<ContactDto> GetClientAll()
        => await unitOfWork.GetReadRepository<Contact>().GetAll().Include(a=>a.Emails)
            .Include(a=>a.Phones).Select(result=> new ContactDto( result.Id.ToString(), result.WorkingHours,
                result.Phones.Where(a => !a.IsDeleted && a.ContactId == result.Id).ToList(),
                result.Emails.Where(a => !a.IsDeleted && a.ContactId == result.Id).ToList(),
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Address,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).City,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).PostalCode,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Latitude,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Longitude,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).GoogleMapsUrl,
                result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Country ,
                result.IsDeleted)).FirstOrDefaultAsync(a => !a.isDeleted);

    public async Task<ContactDto> GetById(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new NotFoundException(ErrorMessages.InvalidIdFormat);

        var result = await unitOfWork.GetReadRepository<Contact>().GetByIdAsync(id)
                     ?? throw new NotFoundException(ErrorMessages.NotFound(EntityName.Contact));
        
        return new ContactDto( result.Id.ToString(), result.WorkingHours,
            result.Phones.Where(a => !a.IsDeleted && a.ContactId == result.Id).ToList(),
            result.Emails.Where(a => !a.IsDeleted && a.ContactId == result.Id).ToList(),
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Address,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).City,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).PostalCode,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Latitude,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Longitude,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).GoogleMapsUrl,
            result.Locations.FirstOrDefault(a => !a.IsDeleted && a.ContactId==result.Id).Country ,
            result.IsDeleted);
    }

    public async Task<bool> Create(CreateContactDto model)
    {
        await unitOfWork.BeginTransactionAsync();
        try
        {
            var contact = new Contact()
            {
                WorkingHours = model.WorkingHours
            };

            await unitOfWork.GetWriteRepository<Contact>().AddAsync(contact);
            var contactPhone = model.phone.Where(a=>!string.IsNullOrWhiteSpace(a)).Select(a => new ContactPhone()
            {
                Id = Guid.NewGuid(),
                PhoneNumber = a,
                ContactId = contact.Id
            }).ToList();

            await unitOfWork.GetWriteRepository<ContactPhone>().AddRangeAsync(contactPhone);


            var contactEmail = model.email.Where(a=>!string.IsNullOrWhiteSpace(a)).Select(a => new ContactEmail()
            {
                Id = Guid.NewGuid(),
                Email = a,
                ContactId = contact.Id
            }).ToList();

            await unitOfWork.GetWriteRepository<ContactEmail>().AddRangeAsync(contactEmail);

            var location = new ContactLocation()
            {
                Country = model.country,
                City = model.City,
                Address = model.Adress,
                ContactId = contact.Id,
                GoogleMapsUrl = model.GoogleMapsUrl,
                Latitude = model.Latitude,
                Longitude = model.Longitude,
                PostalCode = model.PostalCode
            };

            await unitOfWork.GetWriteRepository<ContactLocation>().AddAsync(location);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }

        return true;
    }

  public async Task<bool> Update(UpdateContactDto model)
{
    await unitOfWork.BeginTransactionAsync();

    try
    {
        var contactRepository = unitOfWork.GetReadRepository<Contact>();
        var contactWriteRepository = unitOfWork.GetWriteRepository<Contact>();

        var phoneRepository = unitOfWork.GetReadRepository<ContactPhone>();
        var phoneWriteRepository = unitOfWork.GetWriteRepository<ContactPhone>();

        var emailRepository = unitOfWork.GetReadRepository<ContactEmail>();
        var emailWriteRepository = unitOfWork.GetWriteRepository<ContactEmail>();

        var locationRepository = unitOfWork.GetReadRepository<ContactLocation>();
        var locationWriteRepository = unitOfWork.GetWriteRepository<ContactLocation>();

        // Contact
        var contact = await contactRepository.GetByIdAsync(model.id)
            ?? throw new NotFoundException(
                ErrorMessages.NotFound(EntityName.Contact));

        contact.WorkingHours = model.WorkingHours;

        contactWriteRepository.Update(contact);

        // Phones
        if (model.phone is not null)
        {
            var oldPhones = await phoneRepository
                .GetWhere(x =>
                    x.ContactId == contact.Id &&
                    !x.IsDeleted)
                .ToListAsync();

            if (oldPhones.Count > 0)
                phoneWriteRepository.DeleteRange(oldPhones);

            var phones = model.phone
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => new ContactPhone
                {
                    Id = Guid.NewGuid(),
                    PhoneNumber = x,
                    ContactId = contact.Id
                })
                .ToList();

            if (phones.Count > 0)
                await phoneWriteRepository.AddRangeAsync(phones);
        }

        // Emails
        if (model.email is not null)
        {
            var oldEmails = await emailRepository
                .GetWhere(x =>
                    x.ContactId == contact.Id &&
                    !x.IsDeleted)
                .ToListAsync();

            if (oldEmails.Count > 0)
                emailWriteRepository.DeleteRange(oldEmails);

            var emails = model.email
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Select(x => new ContactEmail
                {
                    Id = Guid.NewGuid(),
                    Email = x,
                    ContactId = contact.Id
                })
                .ToList();

            if (emails.Count > 0)
                await emailWriteRepository.AddRangeAsync(emails);
        }

        // Location
        if (model.Adress is not null ||
            model.City is not null ||
            model.country is not null ||
            model.GoogleMapsUrl is not null ||
            model.PostalCode is not null ||
            model.Latitude is not 0 ||
            model.Longitude is not 0)
        {
            var location = await locationRepository.GetSingleAsync(x =>
                !x.IsDeleted &&
                x.ContactId == contact.Id);

            if (location is null)
            {
                location = new ContactLocation
                {
                    Id = Guid.NewGuid(),
                    ContactId = contact.Id
                };

                await locationWriteRepository.AddAsync(location);
            }

            location.Country = model.country;
            location.City = model.City;
            location.Address = model.Adress;
            location.GoogleMapsUrl = model.GoogleMapsUrl;
            location.Latitude = model.Latitude;
            location.Longitude = model.Longitude;
            location.PostalCode = model.PostalCode;

            locationWriteRepository.Update(location);
        }

        await unitOfWork.SaveChangesAsync();
        await unitOfWork.CommitTransactionAsync();

        return true;
    }
    catch
    {
        await unitOfWork.RollbackTransactionAsync();
        throw;
    }
}

    public async Task<bool> SoftDeleted(string id)
    {
            if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        try
        {
            var contact = await unitOfWork.GetReadRepository<Contact>().GetDeleteEntityAsync(id, false) ??
                          throw new NotFoundException(ErrorMessages.NotFound(EntityName.Contact));

             unitOfWork.GetWriteRepository<Contact>().SoftDeleteAsync(contact);
            
             var contactPhone = await unitOfWork.GetReadRepository<ContactPhone>().GetWhere(a=>!a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                                throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactPhone));
             unitOfWork.GetWriteRepository<ContactPhone>().SoftDeleteRangeAsync(contactPhone);
             
             var contactEmail = await unitOfWork.GetReadRepository<ContactEmail>().GetWhere(a=>!a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                                throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactEmail));
             unitOfWork.GetWriteRepository<ContactEmail>().SoftDeleteRangeAsync(contactEmail);

             var contactLocation = await unitOfWork.GetReadRepository<ContactLocation>().GetWhere(a=>!a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                                throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactLocation));
             unitOfWork.GetWriteRepository<ContactLocation>().SoftDeleteRangeAsync(contactLocation);

             await unitOfWork.SaveChangesAsync();
             await unitOfWork.CommitTransactionAsync();
             return true;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
     
    }

    public async Task<bool> RestoreDeleted(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        try
        {
            var contact = await unitOfWork.GetReadRepository<Contact>().GetDeleteEntityAsync(id, true) ??
                          throw new NotFoundException(ErrorMessages.NotFound(EntityName.Contact));

            unitOfWork.GetWriteRepository<Contact>().RestoreDeleteAsync(contact);
            
            var contactPhone = await unitOfWork.GetReadRepository<ContactPhone>().GetWhere(a=>a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                               throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactPhone));
            unitOfWork.GetWriteRepository<ContactPhone>().RestoreDeleteRangeAsync(contactPhone);
             
            var contactEmail = await unitOfWork.GetReadRepository<ContactEmail>().GetWhere(a=>a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                               throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactEmail));
            unitOfWork.GetWriteRepository<ContactEmail>().RestoreDeleteRangeAsync(contactEmail);

            var contactLocation = await unitOfWork.GetReadRepository<ContactLocation>().GetWhere(a=>a.IsDeleted && a.ContactId==contact.Id).ToListAsync() ??
                                  throw new NotFoundException(ErrorMessages.NotFound(EntityName.ContactLocation));
            unitOfWork.GetWriteRepository<ContactLocation>().RestoreDeleteRangeAsync(contactLocation);

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();
            return true;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<bool> Delete(string id)
    {
        if (!Guid.TryParse(id, out _)) throw new BadRequestException(ErrorMessages.InvalidIdFormat);
        var contact = await unitOfWork.GetReadRepository<Contact>().GetDeleteEntityAsync(id, true) ??
                      throw new NotFoundException(ErrorMessages.NotFound(EntityName.Contact));

        unitOfWork.GetWriteRepository<Contact>().Delete(contact);

        await unitOfWork.SaveChangesAsync();
        return true;
    }
}