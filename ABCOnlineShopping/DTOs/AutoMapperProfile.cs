using AutoMapper;
using ABCOnlineShopping.Models;
using ABCOnlineShopping.DTOs.UserDTO;
using ABCOnlineShopping.DTOs.CartDTO;

namespace ABCOnlineShopping.DTOs
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile() 
        {

            // User Mappings
            CreateMap<UserRegisterDTO, User>()
                .ForMember(dest => dest.UserId, opt => opt.Ignore())
                .ForMember(dest => dest.CartItems, opt => opt.Ignore())
                .ForMember(dest => dest.Orders, opt => opt.Ignore());

            // Cart mappings
            CreateMap<CartItem, CartItemResponseDTO>()
                    .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName))
                    .ForMember(dest => dest.ProductURL, opt => opt.MapFrom(src => src.Product.ProductURL))
                    .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                    .ForMember(dest => dest.SubTotal, opt => opt.MapFrom(src => src.Quantity * src.Product.Price));

        }

    }
}
