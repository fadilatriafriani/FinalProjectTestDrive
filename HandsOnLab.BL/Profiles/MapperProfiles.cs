using System;
using AutoMapper;
using HandsOnLab.BL.DTO;
using HandsOnLab.BO.Models;

namespace HandsOnLab.BL.Profiles;

    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            // Car
            CreateMap<Car,CarDTO>();

            // Dealer
            CreateMap<Dealer,DealerDTO>();

            // DealerCar
            CreateMap<DealerCar, DealerCarDTO>()
                .ForMember(dest => dest.ModelName, opt => opt.MapFrom(src => src.CarModel.ModelName));

            // Visitor
            CreateMap<Visitor, VisitorDTO>();
            CreateMap<VisitorInsertDTO,Visitor>();

            // TestDrive
            CreateMap<TestDriveInsertDTO,TestDrive>();
            CreateMap<TestDrive,TestDriveDTO>();
        }
    }

