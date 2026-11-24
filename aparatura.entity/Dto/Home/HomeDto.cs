
namespace aparatura.entity.Dto;

public sealed record HomeDto(Header Header, List<Category> Categories, Info CategoryInfo , List<DisplayValue> Values , WhyChoose WhyChoose, List<Services> ServicesList, About About, List<Statistic> Statistics ,
    DisplayValue TopValue, List<DisplayValue> AboutValue , List<HeaderButton> HeaderButton, List<Feature> Features);
