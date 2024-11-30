using AutoMapper;
using Domain.Entities;
using Service.Helpers.DTOs.City;
using Service.Helpers.DTOs.Country;
using Service.Helpers.DTOs.Region;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Regions
            CreateMap<Region, RegionDto>()
                .ForMember(x=>x.CountryNames,y=>y.MapFrom(z=>z.Countries.Select(x=>x.Name)));
            CreateMap<RegionCreateDto, Region>();
            CreateMap<RegionEditDto, Region>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Countries
            CreateMap<Country,CountryDto>()
                .ForMember(x=>x.RegionName,y=>y.MapFrom(z=>z.Region.Name))
                .ForMember(x=>x.CityNames,y=>y.MapFrom(x=>x.Cities.Select(x=>x.Name)));
            CreateMap<CountryCreateDto, Country>();
            CreateMap<CountryEditDto, Country>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

            #region Cities
            CreateMap<City,CityDto>()
                .ForMember(x=>x.CountryName,y=>y.MapFrom(z=>z.Country.Name));
            CreateMap<CityCreateDto, City>();
            CreateMap<CountryEditDto, City>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

        }



    }
}
