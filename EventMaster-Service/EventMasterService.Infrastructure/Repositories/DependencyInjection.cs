using AutoMapper;
using EventMasterService.Application.Interfaces;
using EventMasterService.Service.Interface;
using EventMasterService.Service.Service;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EventMasterService.Infrastructure.Repositories
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services.AddTransient<ILoginService, LoginService>();
            services.AddTransient<ILoginRepository, LoginRepository>();
            
            services.AddTransient<ICityService, CityService>();
            services.AddTransient<ICityRepository, CityRepository>();

            services.AddTransient<ICommonService, CommonService>();
            services.AddTransient<ICommonRepository, CommonRepository>();

            services.AddTransient<IStateService, StateService>();
            services.AddTransient<IStateRepository, StateRepository>();
            
            services.AddTransient<ICountryService, CountryService>();
            services.AddTransient<ICountryRepository, CountryRepository>();

            services.AddTransient<IUserGroupService, UserGroupService>();
            services.AddTransient<IUserGroupRepository, UserGroupRepository>();
            
            services.AddTransient<IUserEventMasterService, UserEventMasterService>();
            services.AddTransient<IUserMasterRepository, UserMasterRepository>();
            
            services.AddTransient<IUserInfoService, UserInfoService>();
            services.AddTransient<IUserInfoRepository, UserInfoRepository>();
            
            services.AddTransient<IUserGroupRightsService, UserGroupRightsService>();
            services.AddTransient<IUserGroupRightsRepository, UserGroupRightsRepository>();
            
            services.AddTransient<IeventmasterService, eventmasterService>();
            services.AddTransient<IeventmasterRepository, eventmasterRepository>();
            
            services.AddTransient<IeventcategoryService, eventcategoryService>();
            services.AddTransient<IeventcategoryRepository, eventcategoryRepository>();
            
            services.AddTransient<IeventtypeService, eventtypeService>();
            services.AddTransient<IeventtypeRepository, eventtypeRepository>();
            
            services.AddTransient<IinventorymasterService, inventorymasterService>();
            services.AddTransient<IinventorymasterRepository, inventorymasterRepository>();
            
            services.AddTransient<IclientmasterService, clientmasterService>();
            services.AddTransient<IclientmasterRepository, clientmasterRepository>();
            
            services.AddTransient<IhallmasterService, hallmasterService>();
            services.AddTransient<IhallmasterRepository, hallmasterRepository>();
            
            services.AddTransient<IagencymasterService, agencymasterService>();
            services.AddTransient<IagencymasterRepository, agencymasterRepository>();
            
            services.AddTransient<IzonemanagermasterService, zonemanagermasterService>();
            services.AddTransient<IzonemanagermasterRepository, zonemanagermasterRepository>();
            
            services.AddTransient<IsectionmasterService, sectionmasterService>();
            services.AddTransient<IsectionmasterRepository, sectionmasterRepository>();
            
            services.AddTransient<IstallareaService, stallareaService>();
            services.AddTransient<IstallareaRepository, stallareaRepository>();
            
            services.AddTransient<IspacetypeService, spacetypeService>();
            services.AddTransient<IspacetypeRepository, spacetypeRepository>();
            
            services.AddTransient<IstallmasterService, stallmasterService>();
            services.AddTransient<IstallmasterRepository, stallmasterRepository>();
            
            services.AddTransient<IstallbookingService, stallbookingService>();
            services.AddTransient<IstallbookingRepository, stallbookingRepository>();
            
            services.AddTransient<IreceiptentryService, receiptentryService>();
            services.AddTransient<IreceiptentryRepository, receiptentryRepository>();
            
            services.AddTransient<ImstcategoryService, mstcategoryService>();
            services.AddTransient<ImstcategoryRepository, mstcategoryRepository>();
            
            services.AddTransient<ImstbusinesscategoryService, mstbusinesscategoryService>();
            services.AddTransient<ImstbusinesscategoryRepository, mstbusinesscategoryRepository>();
            
            services.AddTransient<ImstbusinesstypeService, mstbusinesstypeService>();
            services.AddTransient<ImstbusinesstypeRepository, mstbusinesstypeRepository>();
            
            services.AddTransient<ImstservicetypeService, mstservicetypeService>();
            services.AddTransient<ImstservicetypeRepository, mstservicetypeRepository>();
            
            return services;
        }
    }
}
