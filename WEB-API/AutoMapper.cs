using AutoMapper;
using DTOs;
using Entities;

namespace WEB_API
{
    public class AutoMapper: Profile
    {
        public AutoMapper() 
        {
            CreateMap<Category, DtoCategoryPresentation>();
            CreateMap<Order, DtoOrderPresentation>();
            CreateMap<DtoOrderForCreate, Order>();
            CreateMap<OrderItem, DtoOrderItemForOrder>();
            CreateMap<DtoOrderItemForOrder, OrderItem>();
            CreateMap<OrderItem, DtoOrderItemPresentation>();
            CreateMap<Product, DtoProductPresentation>();
            CreateMap<User, DtoUserPresentation>();
            CreateMap<DtoUserForCreate, User>();
            CreateMap<DtoUserForUpdate, User>();
            CreateMap<DtoUserLogin, User>();
        }

    }
}
