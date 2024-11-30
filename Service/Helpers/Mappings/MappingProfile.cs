using AutoMapper;
using Domain.Entities;
using Service.Helpers.DTOs.Region;

namespace Service.Helpers.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            #region Regions
            CreateMap<Region, RegionDto>();
            CreateMap<RegionCreateDto, Region>();
            CreateMap<RegionEditDto, Region>()
                .ForAllMembers(opts =>
                {
                    opts.AllowNull();
                    opts.Condition((src, dest, srcMember) => srcMember != null);
                });
            #endregion

        }



    }
}
