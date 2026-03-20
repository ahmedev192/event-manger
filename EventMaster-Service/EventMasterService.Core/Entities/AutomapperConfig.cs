using AutoMapper;
using EventMasterService.Core.DTOS;
using EventMasterService.Core.Entities;

namespace EventMasterService.core.Entities
{
    public class AutomapperConfig : Profile
    {
        public AutomapperConfig()
        {
            CreateMap<rights, rightsDTO>().ReverseMap();
            CreateMap<usermaster, usermasterDTO>().ReverseMap();
            CreateMap<usergroupmaster, usergroupmasterDTO>().ReverseMap();
            CreateMap<citymaster, citymasterDTO>().ReverseMap();
            CreateMap<countrymaster, countrymasterDTO>().ReverseMap();
            CreateMap<statemaster, statemasterDTO>().ReverseMap();
            CreateMap<usergrouprights, usergrouprightsDTO>().ReverseMap();
            CreateMap<userinfo, userinfoDTO>().ReverseMap();
            CreateMap<eventmaster, eventmasterDTO>().ReverseMap();
            CreateMap<eventtype, eventtypeDTO>().ReverseMap();
            CreateMap<eventcategory, eventcategoryDTO>().ReverseMap();
            CreateMap<inventorymaster, inventorymasterDTO>().ReverseMap();
            CreateMap<clientmaster, clientmasterDTO>().ReverseMap();
            CreateMap<hallmaster, hallmasterDTO>().ReverseMap();
            CreateMap<agencymaster, agencymasterDTO>().ReverseMap();
            CreateMap<zonemanagermaster, zonemanagermasterDTO>().ReverseMap();
            CreateMap<eventhalldtl, eventhalldtlDTO>().ReverseMap();
            CreateMap<eventinvdtl, eventinvdtlDTO>().ReverseMap();
            CreateMap<sectionmaster, sectionmasterDTO>().ReverseMap();
            CreateMap<stallarea, stallareaDTO>().ReverseMap();
            CreateMap<spacetype, spacetypeDTO>().ReverseMap();
            CreateMap<stallmaster, stallmasterDTO>().ReverseMap();
            CreateMap<stallbooking, stallbookingDTO>().ReverseMap();
            CreateMap<receiptentry, receiptentryDTO>().ReverseMap();
            CreateMap<clientcategory, clientcategoryDTO>().ReverseMap();
            CreateMap<mstcategory, mstcategoryDTO>().ReverseMap();
            CreateMap<mstbusinesscategory, mstbusinesscategoryDTO>().ReverseMap();
            CreateMap<mstbusinesstype, mstbusinesstypeDTO>().ReverseMap();
            CreateMap<mstservicetype, mstservicetypeDTO>().ReverseMap();
          
        }
    }
}
