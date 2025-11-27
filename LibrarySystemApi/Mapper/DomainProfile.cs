using AutoMapper;
using LibrarySystemApi.DAL.DTOs;
using LibrarySystemApi.DAL.Entity;

namespace LibrarySystemApi.Mapper
{
    public class DomainProfile : Profile
    {

        public DomainProfile()
        {

            CreateMap<Book , BookDto>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


            CreateMap<Author, AuthorDto>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


            CreateMap<LoanDto, Loan>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


            CreateMap<RegisterDto, AppUser>().ReverseMap()
        .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));


        }


    }
}
