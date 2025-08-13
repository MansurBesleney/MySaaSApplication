using AutoMapper;
using MySaaSApplication.Entities.Books;
using MySaaSApplication.Entities.Clients;
using MySaaSApplication.Entities.ReminderLogs;
using MySaaSApplication.Services.Dtos.Books;
using MySaaSApplication.Services.Dtos.Clients;
using MySaaSApplication.Services.Dtos.ReminderLogs;

namespace MySaaSApplication.ObjectMapping;

public class MySaaSApplicationAutoMapperProfile : Profile
{
    public MySaaSApplicationAutoMapperProfile()
    {
        CreateMap<Book, BookDto>();
        CreateMap<CreateUpdateBookDto, Book>();
        CreateMap<BookDto, CreateUpdateBookDto>();
        
        // Client mappings
        CreateMap<Client, ClientDto>();
        CreateMap<CreateClientDto, Client>();
        CreateMap<UpdateClientDto, Client>();
        
        // ReminderLog mappings
        CreateMap<ReminderLog, ReminderLogDto>();
        CreateMap<CreateReminderLogDto, ReminderLog>();
        
        /* Create your AutoMapper object mappings here */
    }
}
