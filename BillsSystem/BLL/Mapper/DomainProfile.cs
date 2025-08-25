using AutoMapper;
using BillsSystem.DAL.Entities;
using BillsSystem.Models;

namespace BillsSystem.BLL.Mapper
{
    public class DomainProfile : Profile
    {
        public DomainProfile()
        {

            CreateMap<Company, CompanyVM>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Client, ClientVM>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Item, ItemVM>()
                .ForMember(dest => dest.Companies, opt => opt.MapFrom(src => src.Company.Name))
                .ForMember(dest => dest.Typee, opt => opt.MapFrom(src => src.TypeName.TypeName))
                .ReverseMap();


            CreateMap<Typee, TypeeVM>()
                .ForMember(dest => dest.Companies, opt => opt.Ignore()) 
                .ReverseMap()
                .ForMember(dest => dest.Companies, opt => opt.Ignore()) 
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<SalesInvoice, SalesInvoiceVM>()
                .ForMember(dest => dest.ClientsList, opt => opt.MapFrom(src => src.ClientName.Name))
                .ForMember(dest => dest.ItemsList, opt => opt.MapFrom(src => src.Item.Name))
                .ReverseMap()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            CreateMap<Unit, UnitVM>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));





        }

    }
}
