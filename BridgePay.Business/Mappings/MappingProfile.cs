using AutoMapper;
using BridgePay.Entities.Concrete;
using BridgePay.Entities.DTOs.Auth;
using BridgePay.Entities.DTOs.Bridge;
using BridgePay.Entities.DTOs.Crossing;
using BridgePay.Entities.DTOs.Payment;
using BridgePay.Entities.DTOs.Tag;
using BridgePay.Entities.DTOs.User;
using BridgePay.Entities.DTOs.Vehicle;
using BridgePay.Entities.Concrete;
using BridgePay.Entities.DTOs.Auth;
using BridgePay.Entities.DTOs.Bridge;
using BridgePay.Entities.DTOs.Crossing;
using BridgePay.Entities.DTOs.Payment;
using BridgePay.Entities.DTOs.Tag;
using BridgePay.Entities.DTOs.User;
using BridgePay.Entities.DTOs.Vehicle;

namespace BridgePayment.Business.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User Mappings
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.FullName,
                          opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            CreateMap<User, UserListDto>()
                .ForMember(dest => dest.FullName,
                          opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

            CreateMap<RegisterDto, User>()
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => 0))
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            CreateMap<UserUpdateDto, User>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

            // Vehicle Mappings
            CreateMap<Vehicle, VehicleDto>()
                .ForMember(dest => dest.VehicleTypeName,
                          opt => opt.MapFrom(src => GetVehicleTypeName(src.VehicleType)));

            CreateMap<VehicleCreateDto, Vehicle>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true));

            // Tag Mappings
            CreateMap<Tag, TagDto>()
                .ForMember(dest => dest.TagTypeName,
                          opt => opt.MapFrom(src => GetTagTypeName(src.TagType)))
                .ForMember(dest => dest.VehiclePlate,
                          opt => opt.MapFrom(src => src.Vehicle != null ? src.Vehicle.PlateNumber : null));

            CreateMap<TagCreateDto, Tag>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
                .ForMember(dest => dest.Balance, opt => opt.MapFrom(src => 0));

            // Bridge Mappings
            CreateMap<Bridge, BridgeDto>();

            CreateMap<BridgePrice, BridgePriceDto>()
                .ForMember(dest => dest.VehicleTypeName,
                          opt => opt.MapFrom(src => GetVehicleTypeName(src.VehicleType)));

            // Crossing Mappings
            CreateMap<Crossing, CrossingDto>()
                .ForMember(dest => dest.StatusName,
                          opt => opt.MapFrom(src => GetCrossingStatusName(src.Status)))
                .ForMember(dest => dest.BridgeName,
                          opt => opt.MapFrom(src => src.Bridge.Name))
                .ForMember(dest => dest.BridgeLocation,
                          opt => opt.MapFrom(src => src.Bridge.Location))
                .ForMember(dest => dest.VehiclePlate,
                          opt => opt.MapFrom(src => src.Vehicle.PlateNumber))
                .ForMember(dest => dest.VehicleBrand,
                          opt => opt.MapFrom(src => src.Vehicle.Brand))
                .ForMember(dest => dest.VehicleModel,
                          opt => opt.MapFrom(src => src.Vehicle.Model))
                .ForMember(dest => dest.TagNumber,
                          opt => opt.MapFrom(src => src.Tag.TagNumber))
                .ForMember(dest => dest.TagTypeName,
                          opt => opt.MapFrom(src => GetTagTypeName(src.Tag.TagType)));

            CreateMap<CrossingCreateDto, Crossing>();

            // Payment Mappings
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.PaymentTypeName,
                          opt => opt.MapFrom(src => GetPaymentTypeName(src.PaymentType)))
                .ForMember(dest => dest.StatusName,
                          opt => opt.MapFrom(src => GetPaymentStatusName(src.Status)));

            CreateMap<PaymentCreateDto, Payment>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => PaymentStatus.Pending))
                .ForMember(dest => dest.PaymentDate, opt => opt.MapFrom(src => DateTime.Now));
        }

        // Enum Çevirme
        private static string GetVehicleTypeName(VehicleType vehicleType)
        {
            return vehicleType switch
            {
                VehicleType.Car => "Otomobil",
                VehicleType.Minibus => "Minibüs",
                VehicleType.Bus => "Otobüs",
                VehicleType.Truck => "Kamyon",
                VehicleType.Motorcycle => "Motosiklet",
                _ => vehicleType.ToString()
            };
        }

        private static string GetTagTypeName(TagType tagType)
        {
            return tagType switch
            {
                TagType.HGS => "HGS",
                TagType.OGS => "OGS",
                _ => tagType.ToString()
            };
        }

        private static string GetCrossingStatusName(CrossingStatus status)
        {
            return status switch
            {
                CrossingStatus.Success => "Başarılı",
                CrossingStatus.Failed => "Başarısız",
                CrossingStatus.InsufficientBalance => "Yetersiz Bakiye",
                CrossingStatus.Pending => "Beklemede",
                _ => status.ToString()
            };
        }

        private static string GetPaymentTypeName(PaymentType paymentType)
        {
            return paymentType switch
            {
                PaymentType.CreditCard => "Kredi Kartı",
                PaymentType.DebitCard => "Banka Kartı",
                PaymentType.BankTransfer => "Havale/EFT",
                PaymentType.Cash => "Nakit",
                _ => paymentType.ToString()
            };
        }

        private static string GetPaymentStatusName(PaymentStatus status)
        {
            return status switch
            {
                PaymentStatus.Pending => "Beklemede",
                PaymentStatus.Success => "Başarılı",
                PaymentStatus.Failed => "Başarısız",
                PaymentStatus.Cancelled => "İptal Edildi",
                _ => status.ToString()
            };
        }
    }
}