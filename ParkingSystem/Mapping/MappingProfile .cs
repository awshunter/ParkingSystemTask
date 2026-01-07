using AutoMapper;
using ParkingSystem.DAL.Models;
using ParkingSystem.DAL.utility;
using ParkingSystem.DTOs;
using ParkingSystem.Models;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Booking ↔ BookingDto
        CreateMap<Booking, BookingDTO>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()));

        CreateMap<BookingDTO, Booking>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Enum.Parse(typeof(BookingStatus), src.Status)));

        // User ↔ UserDTO
        CreateMap<User, UserDTO>()
             .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()));

        // RegisterDTO → User
        CreateMap<RegisterDTO, User>();

        // LoginDTO → User (اختياري)
        CreateMap<LoginDTO, User>();

        // ParkingSlot ↔ ParkingSlotDTO
        CreateMap<ParkingSlot, ParkingSlotsDTO>().ReverseMap();

        // Fine ↔ FineDTO
        CreateMap<Fine, FineDTO>().ReverseMap();

        // Payment ↔ PaymentDTO
        CreateMap<Payment, PaymentDTO>().ReverseMap();
    }
}
