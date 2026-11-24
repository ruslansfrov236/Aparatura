using aparatura.entity.Dto.Generic;
using aparatura.entity.Dto.User;
using aparatura.entity.Entity;

namespace aparatura.entity.Dto;

public sealed record DashboardDto(ProductCountStatistik ProductCountStatistik,Info ProductInfo, Info UserInfo, PaginationDto<UserDto> users);
