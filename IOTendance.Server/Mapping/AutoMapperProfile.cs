using AutoMapper;
using DemoApplication.DTO;
using DemoApplication.Models;

namespace DemoApplication.Mapping
{

    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<ShiftRecordDTO, ShiftRecord>();
            CreateMap<ShiftRecord, ShiftRecordDTO>();
        }
    }
}