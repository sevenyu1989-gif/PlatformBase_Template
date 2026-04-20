using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogService.Common
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<LogConfigModel, LogConfig>().ReverseMap();
            CreateMap<LogConfigGroupModel, LogConfigGroup>().ReverseMap();
        }
    }
}
