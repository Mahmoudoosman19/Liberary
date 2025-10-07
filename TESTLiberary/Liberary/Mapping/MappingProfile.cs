using AutoMapper;
using Liberary.Domain.Entites;
using Liberary.Api.Liberary.DTOs;

namespace Liberary.Api.Liberary.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Book, BookDto>();
            CreateMap<CreateBookDto, Book>();
        }
    }
}
